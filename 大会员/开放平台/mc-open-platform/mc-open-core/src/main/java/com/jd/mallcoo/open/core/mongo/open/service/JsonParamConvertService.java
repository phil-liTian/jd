package com.jd.mallcoo.open.core.mongo.open.service;

import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.node.ArrayNode;
import com.fasterxml.jackson.databind.node.JsonNodeType;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.common.utils.ImgUtil;
import com.jd.mallcoo.open.common.utils.JsonConvert;
import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.core.mongo.open.annotation.PrintJsonAspect;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.Map;

/**
 * 根据接口配置表的参数将开放平台接口的参数进行转换
 */
@Service
public class JsonParamConvertService {

    private static final String CommonPrefix = "Common_";
    private static final String BasicInfoPrefix = "BasicInfo_";
    private static final Logger logger = LoggerFactory.getLogger(JsonParamConvertService.class);

    @Autowired
    private BasicInfoService basicInfoService;

    @Autowired
    private CommonParamService commonParamService;

    @Value("${dynamic.image.path}")
    private String prefix;

    @Autowired
    private SensitiveHandelService sensitiveHandelService;

    /**
     * 将开发平台参数转成内部参数
     *
     * @param data      请求数据
     * @param reqParams 接口配置请求参数
     * @return json
     */
    @PrintJsonAspect
    public Map transferToInnerParam(Map data, List<ApiParamSim> reqParams, BasicInfo basicInfo) {

        var jsonData = JsonConvert.toJson(data);

        if (jsonData == null) {
            return null;
        }

        if (CollectionUtils.isEmpty(reqParams)) {
            return data;
        }

        var jsonNode = JsonConvert.convertJsonNode(jsonData);
        var objectNode = changeRequestJsonKey(jsonNode, reqParams, basicInfo);
        return JsonConvert.convertObjectNodeToMap(objectNode);
    }

    /**
     * 请求参数转换
     */
    private ObjectNode changeRequestJsonKey(JsonNode jsonNode, List<ApiParamSim> apiParamSimList, BasicInfo basicInfo) {

        ObjectMapper objectMapper = JsonConvert.getObjectMapper();
        ObjectNode objectNode = objectMapper.createObjectNode();

        apiParamSimList.forEach(apiParamSim -> {

            var paramNode = jsonNode.get(apiParamSim.getName());

            // 校验非法参数
            if (paramNode != null && checkIllegalParams(apiParamSim.getName())) {
                throw new BizException(BizCodeEnum.ILLEGAL_REQUEST_PARAM_ERROR);
            }

            if (paramNode == null) {
                if (basicInfoService.checkIsBasicInfo(apiParamSim)) {
                    Object obj = basicInfoService.convertPublicBasicInfo(basicInfo, apiParamSim);
                    if (obj != null) {
                        objectNode.putPOJO(apiParamSim.getInnerName(), obj);
                    }
                    return;
                } else if (commonParamService.checkIsCommonParam(apiParamSim)) {
                    var obj = commonParamService.convertCommonParam(apiParamSim, jsonNode, basicInfo);
                    if (obj != null) {
                        objectNode.putPOJO(apiParamSim.getInnerName(), obj);
                    }
                    return;
                } else if (!StringUtils.isEmpty(apiParamSim.getDefaultVal())) {
                    // 如果在接口配置时配置了参数的默认值，且第三方没有传参，则上送默认值
                    objectNode.putPOJO(apiParamSim.getInnerName(), setDefaultVal(apiParamSim));
                }
                else if (apiParamSim.getIsRequire()){
                    throw new BizException(BizCodeEnum.REQUEIRD_PARAM_ERROR.getCode(),apiParamSim.getName()+"参数类型不正确");
                }
                return;
            }

            if (JsonNodeType.OBJECT.equals(paramNode.getNodeType()) && !CollectionUtils.isEmpty(apiParamSim.getChildren())) {
                // 如果paramNode是对象（嵌套json）
                var childNode = changeRequestJsonKey(paramNode, apiParamSim.getChildren(), basicInfo);
                objectNode.set(apiParamSim.getInnerName(), childNode);
            } else if (JsonNodeType.ARRAY.equals(paramNode.getNodeType())) {
                // 如果paramNode是集合
                var arrayNode = (ArrayNode) paramNode;

                if (!CollectionUtils.isEmpty(apiParamSim.getChildren())) {
                    // 集合中是对象，例如："list": [{"status": "Active","id": 1,"nameEN": "Kgh2","name": "原46商场-正式数据","type": "Single"}]
                    var newArrayNode = objectMapper.createArrayNode();
                    arrayNode.forEach(array -> {
                        var childNode = changeRequestJsonKey(array, apiParamSim.getChildren(), basicInfo);
                        newArrayNode.add(childNode);
                    });
                    objectNode.set(apiParamSim.getInnerName(), newArrayNode);
                } else {
                    // 集合中是基础数据类型，例如 "array": [1, 2, 3, 4]
                    if (apiParamSim.getNeedUrlDecoder()) {
                        var newArrayNode = objectMapper.createArrayNode();
                        arrayNode.forEach(array -> {
                            if (JsonNodeType.STRING.equals(array.getNodeType())) {
                                var text = urlDecoder(array.textValue());
                                newArrayNode.add(text);
                            } else {
                                newArrayNode.add(array);
                            }
                        });
                        objectNode.set(apiParamSim.getInnerName(), newArrayNode);
                    } else {
                        objectNode.set(apiParamSim.getInnerName(), paramNode);
                    }
                }
            } else {
                // 如果paramNode是基础数据类型
                if (JsonNodeType.STRING.equals(paramNode.getNodeType()) && apiParamSim.getNeedUrlDecoder()) {
                    objectNode.putPOJO(apiParamSim.getInnerName(), urlDecoder(paramNode.textValue()));
                } else {
                    objectNode.set(apiParamSim.getInnerName(), paramNode);
                }
            }
        });

        return objectNode;
    }

    /**
     * 将后台接口返回参数转成开发平台参数
     *
     * @param data       后台接口返回数据
     * @param respParams 接口配置返回参数
     * @return json
     */
    @PrintJsonAspect
    public Map transferToOpenParam(Map data, List<ApiParamSim> respParams, BasicInfo basicInfo) {

        var jsonData = JsonConvert.toJson(data);

        if (jsonData == null) {
            return null;
        }

        if (CollectionUtils.isEmpty(respParams)) {
            return data;
        }

        var jsonNode = JsonConvert.convertJsonNode(jsonData);
        var objectNode = changeResponseJsonKey(jsonNode, respParams, basicInfo);
        return JsonConvert.convertObjectNodeToMap(objectNode);
    }

    /**
     * 返回参数转换
     */
    private ObjectNode changeResponseJsonKey(JsonNode jsonNode, List<ApiParamSim> apiParamSimList, BasicInfo basicInfo) {

        ObjectMapper objectMapper = JsonConvert.getObjectMapper();
        ObjectNode objectNode = objectMapper.createObjectNode();

        apiParamSimList.forEach(apiParamSim -> {

            var paramNode = jsonNode.get(apiParamSim.getInnerName());

            if (paramNode == null) {
                return;
            }

            if (JsonNodeType.OBJECT.equals(paramNode.getNodeType()) && !CollectionUtils.isEmpty(apiParamSim.getChildren())) {
                // 如果paramNode是对象（嵌套json）
                var childNode = changeResponseJsonKey(paramNode, apiParamSim.getChildren(), basicInfo);
                objectNode.set(apiParamSim.getName(), childNode);
            } else if (JsonNodeType.ARRAY.equals(paramNode.getNodeType())) {
                // 如果paramNode是集合
                var arrayNode = (ArrayNode) paramNode;

                if (!CollectionUtils.isEmpty(apiParamSim.getChildren())) {
                    // 集合中是对象，例如："list": [{"status": "Active","id": 1,"nameEN": "Kgh2","name": "原46商场-正式数据","type": "Single"}]
                    var newArrayNode = objectMapper.createArrayNode();
                    arrayNode.forEach(array -> {
                        var childNode = changeResponseJsonKey(array, apiParamSim.getChildren(), basicInfo);
                        newArrayNode.add(childNode);
                    });
                    objectNode.set(apiParamSim.getName(), newArrayNode);
                } else {
                    // 集合中是基础数据类型，例如 "array": [1, 2, 3, 4]
                    objectNode.set(apiParamSim.getName(), paramNode);
                }
            } else {
                if (CollectionUtils.isEmpty(apiParamSim.getChildren())) {
                    if (apiParamSim.getNeedConvertImgPath()) {
                        // 返回数据中的图片路径转换
                        var imgPath = paramNode.textValue();
                        if (imgPath != null) {
                            objectNode.put(apiParamSim.getName(), ImgUtil.convertPhotoUrl(imgPath, prefix));
                        } else {
                            objectNode.set(apiParamSim.getName(), paramNode);
                        }
                    } else if (commonParamService.checkIsCommonParam(apiParamSim)) {
                        // 公共参数返回值处理
                        var obj = commonParamService.changeCommonParam(apiParamSim, paramNode, basicInfo);
                        if (obj != null) {
                            objectNode.putPOJO(apiParamSim.getName().replaceFirst(CommonPrefix, ""), obj);
                        }
                    } else if (apiParamSim.getIsSensitive()) {
                        // 敏感数据处理
                        var obj = sensitiveHandelService.handle(apiParamSim.getName(), paramNode.asText(), basicInfo);
                        objectNode.putPOJO(apiParamSim.getName(), obj);
                    } else {
                        objectNode.set(apiParamSim.getName(), paramNode);
                    }
                } else {
                    // 如果paramNode是基础数据类型
                    objectNode.set(apiParamSim.getName(), paramNode);
                }
            }
        });

        return objectNode;
    }

    /**
     * 设置参数默认值
     */
    private Object setDefaultVal(ApiParamSim apiParamSim) {

        var defaultVal = apiParamSim.getDefaultVal();
        var dataType = apiParamSim.getDataType();

        if ("Long".equals(dataType)) {
            return Long.parseLong(defaultVal);
        }

        if ("Integer".equals(dataType)) {
            return Integer.parseInt(defaultVal);
        }

        if ("Double".equals(dataType)) {
            return Double.parseDouble(defaultVal);
        }

        if ("Boolean".equals(dataType)) {
            return Boolean.parseBoolean(defaultVal);
        }

        return defaultVal;
    }

    /**
     * 对参数进行url解码
     */
    private String urlDecoder(String text) {

        try {
            text = URLDecoder.decode(text, StandardCharsets.UTF_8);
        } catch (Exception e) {
            logger.error("URLDecoder", e);
        }
        return text;
    }

    /**
     * 校验非法的请求参数
     * 包含Common_和Basic_开头的参数，不允许由第三方传入
     *
     * @return
     */
    private boolean checkIllegalParams(String paramName) {

        if (paramName.startsWith(BasicInfoPrefix) || paramName.startsWith(CommonPrefix)) {
            return true;
        }

        return false;
    }

}
