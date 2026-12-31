package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.node.JsonNodeType;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.common.utils.JsonConvert;
import com.jd.mallcoo.open.contract.mpapi.ImportApiConfigRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiParamDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.proxy.client.SwaggerService;
import com.jd.mallcoo.open.contract.proxy.response.SwaggerResponse;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * 解析swagger数据，组装接口请求参数和返回参数
 */
@Service
public class SwaggerAnalyseService {

    private static final String Mallcoo = "mallcoo.cn";
    private static final String Ref = "$ref";
    private static final String Definitions = "#/definitions/";
    private static final String Definitions_2 = "#/components/schemas/";
    private static final String Schema = "schema";
    private static final String Schemas = "schemas";
    private static final String Header = "Header";
    private static final String Header_2 = "header";

    private static final Logger logger = LoggerFactory.getLogger(SwaggerAnalyseService.class);

    @Autowired
    private SwaggerService swaggerService;

    /**
     * 解析swagger文档，生成请求参数和返回参数
     * Java版：
     * swagger文档url示例：http://mall2.service-t.mallcoo.cn/v2/api-docs
     * <p>
     * .NET版：
     * swagger文档url示例：http://mall.service-t.mallcoo.cn/swagger/docs/v1
     */
    public ApiParamDTO convert(ImportApiConfigRequest request) {

        var innerApiUrl = request.getInnerApiUrl();
        var methodName = request.getMethodName();
        var swaggerUrl = request.getSwaggerUrl();

        SwaggerResponse swaggerResponse = null;

        try {
            // 获取swagger文档数据
            swaggerResponse = swaggerService.getSwaggerApi(swaggerUrl);
        } catch (Exception e) {
            logger.error("swagger exception", e);
            throw new BizException(0, "获取swagger数据失败");
        }

        // paths可以看成Map数据，uri为key，value中包括请求和返回参数引用地址、方法名等信息
        var paths = JsonConvert.convertJsonNode(JsonConvert.toJson(swaggerResponse.getPaths()));

        String apiName = null;
        if (!StringUtils.isEmpty(methodName)) {
            apiName = methodName;
        } else if (!StringUtils.isEmpty(innerApiUrl)) {
            var mallcooIndex = innerApiUrl.indexOf(Mallcoo);
            if (mallcooIndex < 0) {
                throw new BizException(0, "内部请求地址不符合格式");
            }
            apiName = innerApiUrl.substring(mallcooIndex + Mallcoo.length());
        } else {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        var apiInfo = paths.get(apiName);
        if (apiInfo == null || JsonNodeType.MISSING.equals(apiInfo.getNodeType())) {
            throw new BizException(0, "未找到对应接口信息");
        }

        ApiParamDTO apiParamDTO = new ApiParamDTO();

        // 兼容不同版本的swagger
        if (swaggerResponse.getDefinitions() != null) {

            // definitions中包含对象实体类信息，包括类的字段名、字段属性
            var definitions = JsonConvert.convertJsonNode(JsonConvert.toJson(swaggerResponse.getDefinitions()));

            // 请求参数
            if (apiInfo.get("post") != null && apiInfo.get("post").get("parameters") != null) {
                var requestRef = apiInfo.get("post").get("parameters").get(0).get(Schema).get(Ref);
                apiParamDTO.setRequestParamsList(analyseParams(requestRef, definitions));
            }

            // 返回参数
            if (apiInfo.get("post") != null && apiInfo.get("post").get("responses") != null) {
                var responseRef = apiInfo.get("post").get("responses").get("200").get(Schema).get(Ref);
                apiParamDTO.setResponseParamsList(analyseParams(responseRef, definitions));
            }

        } else if (swaggerResponse.getComponents() != null) {

            // components中包含对象实体类信息，包括类的字段名、字段属性
            var components = JsonConvert.convertJsonNode(JsonConvert.toJson(swaggerResponse.getComponents())).get(Schemas);

            if (apiInfo.get("post") != null && apiInfo.get("post").get("requestBody") != null) {
                // 请求参数
                var requestRef = apiInfo.get("post").get("requestBody").get("content").get("application/json").get(Schema).get(Ref);
                apiParamDTO.setRequestParamsList(analyseParamsV2(requestRef, components));
            }
        }

        return apiParamDTO;
    }

    /**
     * 解析请求/返回参数
     */
    private List<Param> analyseParams(JsonNode paramRef, JsonNode definitions) {

        var beanName = paramRef.textValue().replaceFirst(Definitions, "");
        var beanEntity = definitions.get(beanName);
        var params = convertBeanEntity(beanEntity, definitions, 0);
        return params;
    }

    /**
     * 递归组装请求/返回参数
     *
     * @param count 计数器，防止出现死循环
     */
    private List<Param> convertBeanEntity(JsonNode beanEntity, JsonNode definitions, int count) {

        // 防止对象嵌套引用导致死循环
        if (count > 10) {
            throw new BizException(0, "暂不支持循环嵌套的结构体");
        }

        count = count + 1;

        var apiParamList = new ArrayList<Param>();
        var properties = beanEntity.get("properties");
        var fieldsIterator = properties.fields();

        while (fieldsIterator.hasNext()) {

            var next = fieldsIterator.next();
            var name = next.getKey();

            if (Header.equals(name)) {
                continue;
            }

            var property = next.getValue();
            var ref = property.get(Ref);

            // 对象引用
            if (ref != null) {
                Param param = buildParam(name, property, true);
                var beanName = ref.textValue().replaceFirst(Definitions, "");
                var childBeanEntity = definitions.get(beanName);
                var children = convertBeanEntity(childBeanEntity, definitions, count);
                param.setChildren(children);
                apiParamList.add(param);
                continue;
            }

            // 普通类型
            var dataType = property.get("type").textValue();

            if ("array".equals(dataType)) {
                var items = property.get("items");
                var itemRef = items.get(Ref);
                Param param = buildParam(name, property, false);
                if (itemRef != null) {
                    var beanName = itemRef.textValue().replaceFirst(Definitions, "");
                    var childBeanEntity = definitions.get(beanName);
                    var children = convertBeanEntity(childBeanEntity, definitions, count);
                    param.setChildren(children);
                }
                apiParamList.add(param);
            } else {
                Param param = buildParam(name, property, false);
                apiParamList.add(param);
            }
        }

        return apiParamList;
    }

    /**
     * 解析请求/返回参数
     */
    private List<Param> analyseParamsV2(JsonNode paramRef, JsonNode components) {

        var beanName = paramRef.textValue().replaceFirst(Definitions_2, "");
        var beanEntity = components.get(beanName);
        var params = convertBeanEntityV2(beanEntity, components, 0);
        return params;

    }

    /**
     * 递归组装请求/返回参数
     *
     * @param count 计数器，防止出现死循环
     */
    private List<Param> convertBeanEntityV2(JsonNode beanEntity, JsonNode components, int count) {

        // 防止对象嵌套引用导致死循环
        if (count > 10) {
            throw new BizException(0, "暂不支持循环嵌套的结构体");
        }

        count = count + 1;

        var apiParamList = new ArrayList<Param>();
        var properties = beanEntity.get("properties");

        if (properties == null || properties.get("enum") != null) {
            return apiParamList;
        }

        var fieldsIterator = properties.fields();

        while (fieldsIterator.hasNext()) {

            var next = fieldsIterator.next();
            var name = next.getKey();

            if (Header_2.equals(name)) {
                continue;
            }

            var property = next.getValue();
            var ref = property.get(Ref);

            // 对象引用
            if (ref != null) {
                Param param = buildParam(name, property, true);
                var beanName = ref.textValue().replaceFirst(Definitions_2, "");
                var childBeanEntity = components.get(beanName);
                var children = convertBeanEntityV2(childBeanEntity, components, count);
                param.setChildren(children);
                apiParamList.add(param);
                continue;
            }

            // 普通类型
            var dataType = property.get("type").textValue();

            if ("array".equals(dataType)) {
                var items = property.get("items");
                var itemRef = items.get(Ref);
                Param param = buildParam(name, property, false);
                if (itemRef != null) {
                    var beanName = itemRef.textValue().replaceFirst(Definitions_2, "");
                    var childBeanEntity = components.get(beanName);
                    var children = convertBeanEntityV2(childBeanEntity, components, count);
                    param.setChildren(children);
                }
                apiParamList.add(param);
            } else {
                Param param = buildParam(name, property, false);
                apiParamList.add(param);
            }
        }

        return apiParamList;
    }

    /**
     * 构造Param对象
     */
    private Param buildParam(String name, JsonNode property, boolean isObject) {

        Param param = null;
        String dataType = null;

        var description = property.get("description");
        var type = property.get("type");

        if (type != null) {
            dataType = convertDataType(type.textValue());
        } else if (isObject) {
            dataType = "Json";
        }

        if (description == null) {
            param = new Param(firstCharToUpper(name), name, 1, null, dataType);
        } else {
            param = new Param(firstCharToUpper(name), name, 1, description.textValue(), dataType);
        }

        return param;
    }

    /**
     * 数据类型转换
     */
    private String convertDataType(String type) {

        String defaultType = "Json";

        switch (type) {
            case "string":
                defaultType = "String";
                break;
            case "integer":
                defaultType = "Integer";
                break;
            case "boolean":
                defaultType = "Boolean";
                break;
            case "array":
                defaultType = "List";
                break;
            case "number":
                defaultType = "Double";
                break;
            default:
                defaultType = "Json";
        }

        return defaultType;
    }

    /**
     * 将字符串的首字母转大写，进行字母的ascii编码前移，效率要高于截取字符串进行转换的操作
     *
     * @param str 需要转换的字符串
     */
    private static String firstCharToUpper(String str) {

        char[] cs = str.toCharArray();
        if (cs[0] >= 97 && cs[0] <= 122) {
            cs[0] -= 32;
            return String.valueOf(cs);
        } else {
            return str;
        }
    }

}
