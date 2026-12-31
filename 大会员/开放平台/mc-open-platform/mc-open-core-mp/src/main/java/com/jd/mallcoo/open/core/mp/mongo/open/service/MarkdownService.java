package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.dto.ApiConfigDetailDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.CallbackParam;
import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;
import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.core.mp.mongo.open.constant.PatternConstant;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.LinkedHashMap;
import java.util.Map;

@Service
public class MarkdownService {

    private static final String BasicInfoPrefix = "BasicInfo_";
    private static final String CommonPrefix = "Common_";
    private static final String CommonShopID = "Common_ShopID";
    private static final String YES = "是";
    private static final String NO = "否";

    /**
     * 字符串拼接生成 markdown 文档
     */
    public String generateMarkdownDoc(ApiConfigDetailDTO apiConfigDetailDTO) {

        Integer spanId = Integer.valueOf(1);
        Integer returnCodeSpanId = Integer.valueOf(9999);
        Map requestParamMap = new LinkedHashMap<Integer, Param>();
        Map responseParamMap = new LinkedHashMap<Integer, Param>();
        Map enumMap = new LinkedHashMap<Integer, Param>();

        StringBuilder strBuilder = new StringBuilder();

        // 接口名
        strBuilder.append(String.format(PatternConstant.APINAME, apiConfigDetailDTO.getApiName()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 描述
        strBuilder.append(String.format(PatternConstant.DESC, apiConfigDetailDTO.getDesc()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 基本信息
        strBuilder.append(PatternConstant.BASIC);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.BASIC_HEADER);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.BASIC_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.Version, apiConfigDetailDTO.getVersionPath()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.ApiUrl, apiConfigDetailDTO.getApiUrl()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.RequestType, "POST"));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.ContentType, apiConfigDetailDTO.getContentType()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.ParamType, "JSON"));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 是否有请求入参标识，如果没有，则请求入参标识 “无” 即可
        boolean writedRequestParamFlag = false;

        // 请求入参
        strBuilder.append(PatternConstant.REQUEST);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        var requestParamList = apiConfigDetailDTO.getRequestParamsList();
        if (!CollectionUtils.isEmpty(requestParamList)) {
            for (Param param : requestParamList) {

                // BasicInfo_开头的参数不展示在文档中
                if (param.getIsPublic() && param.getName().startsWith(BasicInfoPrefix)) {
                    continue;
                } else if (param.getIsPublic() && param.getName().startsWith(CommonPrefix)) {

                    if (!writedRequestParamFlag) {
                        strBuilder.append(PatternConstant.PARAM_HEADER);
                        strBuilder.append(PatternConstant.LINE_SEPARATOR);
                        strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                        strBuilder.append(PatternConstant.LINE_SEPARATOR);
                        writedRequestParamFlag = true;
                    }

                    if (CommonShopID.equals(param.getName())) {
                        strBuilder.append(PatternConstant.McShopID);
                        strBuilder.append(PatternConstant.LINE_SEPARATOR);
                        strBuilder.append(PatternConstant.CrmShopID);
                        strBuilder.append(PatternConstant.LINE_SEPARATOR);
                        strBuilder.append(PatternConstant.DevShopID);
                        strBuilder.append(PatternConstant.LINE_SEPARATOR);
                        continue;
                    } else {
                        // Common_开头的参数，在文档中参数名需要去掉 Common_
                        param.setName(param.getName().replaceFirst(CommonPrefix, ""));
                    }
                }

                if (!CollectionUtils.isEmpty(param.getChildren())) {
                    param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), spanId));
                    requestParamMap.put(spanId, param);
                    spanId++;
                    spanId = findRequestChildren(param, requestParamMap, enumMap, spanId);
                } else if (!CollectionUtils.isEmpty(param.getEnumData())) {
                    param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), spanId));
                    enumMap.put(spanId, param);
                    spanId++;
                }

                if (!writedRequestParamFlag) {
                    strBuilder.append(PatternConstant.PARAM_HEADER);
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                    strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                    writedRequestParamFlag = true;
                }

                // 普通入参
                strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, param.getName(), param.getDataType(),
                        param.getIsRequire() ? YES : NO, param.getDesc().replaceAll("\n", "")));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
            }
        }

        // 当请求参数为空时，写 “无”
        if (!writedRequestParamFlag) {
            strBuilder.append(PatternConstant.REQUEST_EMPTY);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
        }

        // 请求参数子结构
        if (!requestParamMap.isEmpty()) {

            strBuilder.append(PatternConstant.LINE_SEPARATOR);

            var entrySetItr = requestParamMap.entrySet().iterator();
            while (entrySetItr.hasNext()) {
                Map.Entry<Integer, Param> entry = (Map.Entry<Integer, Param>) entrySetItr.next();
                Integer id = entry.getKey();
                Param param = entry.getValue();

                strBuilder.append(String.format(PatternConstant.PARAM_REF_HEADER, id, param.getName()));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_HEADER);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);

                param.getChildren().forEach(childParam -> {
                    strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, childParam.getName(), childParam.getDataType(),
                            childParam.getIsRequire() ? YES : NO, childParam.getDesc().replaceAll("\n", "")));
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                });
            }
        }

        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 调用示例
        strBuilder.append(PatternConstant.REQUEST_STR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.JSON_Start);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(apiConfigDetailDTO.getRequestStr());
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.INSERT_CODE);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 返回参数
        strBuilder.append(PatternConstant.RESPONSE);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.PARAM_HEADER);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.PARAM_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        var responseParamList = apiConfigDetailDTO.getResponseParamsList();
        for (Param param : responseParamList) {

            if (param.getIsPublic() && param.getName().startsWith(CommonPrefix)) {
                // Common_开头的参数，在文档中参数名需要去掉Common_
                param.setName(param.getName().replaceFirst(CommonPrefix, ""));
            }

            if ("Code".equals(param.getName()) && !CollectionUtils.isEmpty(apiConfigDetailDTO.getReturnCodeList())) {
                param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), returnCodeSpanId));
            } else if (!CollectionUtils.isEmpty(param.getChildren())) {
                param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), spanId));
                responseParamMap.put(spanId, param);
                spanId++;
                spanId = findResponseChildren(param, responseParamMap, enumMap, spanId);
            } else if (!CollectionUtils.isEmpty(param.getEnumData())) {
                param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), spanId));
                enumMap.put(spanId, param);
                spanId++;
            }

            strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, param.getName(), param.getDataType(),
                    param.getIsRequire() ? YES : NO, param.getDesc().replaceAll("\n", "")));
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
        }

        // 返回参数子结构
        if (!responseParamMap.isEmpty()) {

            strBuilder.append(PatternConstant.LINE_SEPARATOR);

            var entrySetItr = responseParamMap.entrySet().iterator();
            while (entrySetItr.hasNext()) {
                Map.Entry<Integer, Param> entry = (Map.Entry<Integer, Param>) entrySetItr.next();
                Integer id = entry.getKey();
                Param param = entry.getValue();

                strBuilder.append(String.format(PatternConstant.PARAM_REF_HEADER, id, param.getName()));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_HEADER);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);

                param.getChildren().forEach(childParam -> {
                    strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, childParam.getName(), childParam.getDataType(),
                            childParam.getIsRequire() ? YES : NO, childParam.getDesc().replaceAll("\n", "")));
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                });
            }
        }

        // 返回示例
        strBuilder.append(PatternConstant.RESPONSE_STR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.JSON_Start);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(apiConfigDetailDTO.getReturnStr());
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.INSERT_CODE);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 枚举
        if (!enumMap.isEmpty()) {

            strBuilder.append(PatternConstant.ENUM);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);

            var entrySetItr = enumMap.entrySet().iterator();
            while (entrySetItr.hasNext()) {
                Map.Entry<Integer, Param> entry = (Map.Entry<Integer, Param>) entrySetItr.next();
                Integer id = entry.getKey();
                Param param = entry.getValue();

                strBuilder.append(String.format(PatternConstant.ENUM_REF, id, param.getName(),
                        param.getDesc().replaceAll("\n", "")));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.ENUM_TITLE);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.ENUM_SEPARATOR);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);

                param.getEnumData().forEach(enumData -> {
                    strBuilder.append(String.format(PatternConstant.ENUM_COLUMN, enumData.getName(), enumData.getValue(),
                            enumData.getDesc().replaceAll("\n", "")));
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                });
            }
        }

        // 返回码
        if (!CollectionUtils.isEmpty(apiConfigDetailDTO.getReturnCodeList())) {
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(String.format(PatternConstant.RETURNCODE_HEADER, returnCodeSpanId));
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.RETURNCODE);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.RETURNCODE_SEPARATOR);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            apiConfigDetailDTO.getReturnCodeList().forEach(returnCode -> {
                strBuilder.append(String.format(PatternConstant.RETURNCODE_COLUMN, returnCode.getCode(), returnCode.getDesc()));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
            });
        }

        // 注意事项
        if (!StringUtils.isEmpty(apiConfigDetailDTO.getRemark())) {
            strBuilder.append(PatternConstant.REMARK);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(apiConfigDetailDTO.getRemark() == null ? "" : apiConfigDetailDTO.getRemark());
        }

        return strBuilder.toString();
    }

    /**
     * 递归找出请求参数中的所有的子结构
     */
    private Integer findRequestChildren(Param param, Map<Integer, Param> requestMap, Map<Integer, Param> enumMap, Integer spanId) {

        var list = param.getChildren();
        for (Param tempParam : list) {

            // BasicInfo_开头的参数不展示在文档中
            if (tempParam.getIsPublic() && tempParam.getName().startsWith(BasicInfoPrefix)) {
                continue;
            } else if (tempParam.getIsPublic() && tempParam.getName().startsWith(CommonPrefix)) {
                // Common_开头的参数，在文档中参数名需要去掉 Common_
                tempParam.setName(tempParam.getName().replaceFirst(CommonPrefix, ""));
            }

            if (!CollectionUtils.isEmpty(tempParam.getChildren())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                requestMap.put(spanId, tempParam);
                spanId++;
                spanId = findRequestChildren(tempParam, requestMap, enumMap, spanId);
            } else if (!CollectionUtils.isEmpty(tempParam.getEnumData())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                enumMap.put(spanId, tempParam);
                spanId++;
            }
        }

        return spanId;
    }

    /**
     * 递归找出返回参数中的所有的子结构
     */
    private Integer findResponseChildren(Param param, Map<Integer, Param> responseMap, Map<Integer, Param> enumMap, Integer spanId) {

        var list = param.getChildren();
        for (Param tempParam : list) {

            if (tempParam.getIsPublic() && tempParam.getName().startsWith(CommonPrefix)) {
                // Common_开头的参数，在文档中参数名需要去掉 Common_
                tempParam.setName(tempParam.getName().replaceFirst(CommonPrefix, ""));
            }

            if (!CollectionUtils.isEmpty(tempParam.getChildren())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                responseMap.put(spanId, tempParam);
                spanId++;
                spanId = findResponseChildren(tempParam, responseMap, enumMap, spanId);
            } else if (!CollectionUtils.isEmpty(tempParam.getEnumData())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                enumMap.put(spanId, tempParam);
                spanId++;
            }
        }

        return spanId;
    }
    public String generateMarkdownDoc(ApiNotifyDTO apiNotifyDTO) {

        Integer spanId = Integer.valueOf(1);
        Map requestParamMap = new LinkedHashMap<Integer, NotifyParam>();

        StringBuilder strBuilder = new StringBuilder();

        // 接口名
        strBuilder.append(String.format(PatternConstant.APINAME, apiNotifyDTO.getName()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 基本信息
        strBuilder.append(PatternConstant.BASIC);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.BASIC_HEADER);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.BASIC_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.Version, apiNotifyDTO.getVersion()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(String.format(PatternConstant.BASIC_COLUMN, PatternConstant.BIZ_NAME, apiNotifyDTO.getBizName()));
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 通知说明
        strBuilder.append(PatternConstant.NOTIFY_DESC);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.NOTIFY_DESC_1);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(apiNotifyDTO.getDesc());
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        if (apiNotifyDTO.getSource()==0) {
            strBuilder.append(PatternConstant.NOTIFY_RULE);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT1);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.NOTIFY_DATA);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT8);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.NOTIFY_DECRYPT);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT3);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.NOTIFY_SIGN);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT4);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.NOTIFY_PARAM);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT6);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.NOTIFY_DEMO);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
            strBuilder.append(PatternConstant.TEXT7);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
        }
        // 是否有请求入参标识，如果没有，则请求入参标识 “无” 即可
        boolean writedRequestParamFlag = false;

        // 请求入参
        strBuilder.append(PatternConstant.NOTIFY_REQUEST);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        var requestParamList = apiNotifyDTO.getNotifyParamList();
        if (!CollectionUtils.isEmpty(requestParamList)) {
            for (NotifyParam param : requestParamList) {

                if (!CollectionUtils.isEmpty(param.getChildren())) {
                    param.setName(String.format(PatternConstant.PARAM_REF, param.getName(), spanId));
                    requestParamMap.put(spanId, param);
                    spanId++;
                    spanId = findRequestChildren(param, requestParamMap, spanId);
                }

                if (!writedRequestParamFlag) {
                    strBuilder.append(PatternConstant.PARAM_HEADER);
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                    strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                    writedRequestParamFlag = true;
                }

                // 普通入参
                strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, param.getName(), param.getDataType(),
                        param.getIsRequire() ? YES : NO, param.getDesc()==null?"":param.getDesc().replaceAll("\n", "")));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
            }
        }

        // 当请求参数为空时，写 “无”
        if (!writedRequestParamFlag) {
            strBuilder.append(PatternConstant.REQUEST_EMPTY);
            strBuilder.append(PatternConstant.LINE_SEPARATOR);
        }

        // 请求参数子结构
        if (!requestParamMap.isEmpty()) {

            strBuilder.append(PatternConstant.LINE_SEPARATOR);

            var entrySetItr = requestParamMap.entrySet().iterator();
            while (entrySetItr.hasNext()) {
                Map.Entry<Integer, NotifyParam> entry = (Map.Entry<Integer, NotifyParam>) entrySetItr.next();
                Integer id = entry.getKey();
                NotifyParam param = entry.getValue();

                strBuilder.append(String.format(PatternConstant.PARAM_REF_HEADER, id, param.getName()));
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_HEADER);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);
                strBuilder.append(PatternConstant.PARAM_SEPARATOR);
                strBuilder.append(PatternConstant.LINE_SEPARATOR);

                param.getChildren().forEach(childParam -> {
                    strBuilder.append(String.format(PatternConstant.PARAM_COLUMN, childParam.getName(), childParam.getDataType(),
                            childParam.getIsRequire() ? YES : NO, childParam.getDesc()==null?"":childParam.getDesc().replaceAll("\n", "")));
                    strBuilder.append(PatternConstant.LINE_SEPARATOR);
                });
            }
        }

        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);

        // 消息体解密后示例
        strBuilder.append(PatternConstant.DECRYPT_DESC);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.JSON_Start);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(apiNotifyDTO.getDecryptDesc());
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.INSERT_CODE);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(PatternConstant.NOTIYFY_RESPONSE);
        strBuilder.append(PatternConstant.LINE_SEPARATOR);
        strBuilder.append(apiNotifyDTO.getSource()==0?PatternConstant.TEXT5:PatternConstant.TEXT5_MALLCUBE);

        return strBuilder.toString();
    }
    private Integer findRequestChildren(NotifyParam param, Map<Integer, NotifyParam> requestMap, Integer spanId) {

        var list = param.getChildren();
        for (NotifyParam tempParam : list) {
            if (!CollectionUtils.isEmpty(tempParam.getChildren())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                requestMap.put(spanId, tempParam);
                spanId++;
                spanId = findRequestChildren(tempParam, requestMap, spanId);
            }
        }

        return spanId;
    }
    private Integer findRequestChildren(CallbackParam param, Map<Integer, CallbackParam> requestMap, Integer spanId) {

        var list = param.getChildren();
        for (CallbackParam tempParam : list) {
            if (!CollectionUtils.isEmpty(tempParam.getChildren())) {
                tempParam.setName(String.format(PatternConstant.PARAM_REF, tempParam.getName(), spanId));
                requestMap.put(spanId, tempParam);
                spanId++;
                spanId = findRequestChildren(tempParam, requestMap, spanId);
            }
        }

        return spanId;
    }
}
