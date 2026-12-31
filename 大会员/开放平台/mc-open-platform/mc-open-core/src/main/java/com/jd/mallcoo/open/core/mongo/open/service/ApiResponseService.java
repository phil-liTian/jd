package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.contract.openapi.res.entity.HttpResponse;
import com.jd.mallcoo.open.contract.openapi.res.entity.MallCubeApiResponse;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.core.mongo.open.entity.ApiConfigWrapper;
import com.jd.mallcoo.open.core.mongo.open.interceptor.JsonParamConvertInterceptor;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCode;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 返回数据解析
 */
@Service
public class ApiResponseService {

    @Autowired
    private ApiParamService apiParamService;

    @Autowired
    private ApiCodeService apiCodeService;

    @Autowired
    private JsonParamConvertService jsonParamConvertService;
    private static final Logger logger = LoggerFactory.getLogger(ApiResponseService.class);
    /**
     * 对返回码和返回数据做解析
     */
    public OpenApiResponse convert(HttpResponse httpResponse, ApiConfigWrapper apiConfigWrapper, BasicInfo basicInfo) {

        if (httpResponse == null) {
            return null;
        } else if (httpResponse.getCode() != 1) {
            // 失败
            var openApiResponse = new OpenApiResponse();
            openApiResponse.setCode(httpResponse.getCode());
            openApiResponse.setMessage(httpResponse.getMessage());
            return openApiResponse;
        }

        OpenApiResponse openApiResponse = new OpenApiResponse();

        var dataMap = analyseResult(httpResponse.getData());
        var convertDataMap = jsonParamConvertService.transferToOpenParam(dataMap, apiConfigWrapper.getRespApiParamList(), basicInfo);

        if (convertDataMap != null) {
            if (convertDataMap.get("Code") != null) {
                var innerCode = Integer.valueOf(convertDataMap.get("Code").toString());
                // 返回码转换
                openApiResponse.setCode(convertReturnCode(apiConfigWrapper.getReturnCodeList(), innerCode));
            }
            if (convertDataMap.get("Message") != null) {
                openApiResponse.setMessage((String) convertDataMap.get("Message"));
            }
            if (convertDataMap.get("Data") != null) {
                openApiResponse.setData(convertDataMap.get("Data"));
            }
        }

        return openApiResponse;
    }

    public Map mallCubeConvert(HttpResponse httpResponse, ApiConfigWrapper apiConfigWrapper, BasicInfo basicInfo) {
        var mallCubeApiResponse = new HashMap();
        if (httpResponse == null) {
            return null;
        } else if (httpResponse.getCode() != 1) {
            mallCubeApiResponse.put("code", -1);
            mallCubeApiResponse.put("msg", "内部请求异常");
            logger.error(httpResponse.getCode()+"|"+httpResponse.getMessage());
            return mallCubeApiResponse;
        }
        var dataMap = analyseResult(httpResponse.getData());
        var convertDataMap = jsonParamConvertService.transferToOpenParam(dataMap, apiConfigWrapper.getRespApiParamList(), basicInfo);
        if (convertDataMap != null) {
            mallCubeApiResponse.putAll(convertDataMap);
            if (convertDataMap.get("result_code") != null) {
                var innerCode = Integer.valueOf(convertDataMap.get("result_code").toString());
                mallCubeApiResponse.put("result_code", convertReturnCode(apiConfigWrapper.getReturnCodeList(), innerCode));
            }
        }
        return mallCubeApiResponse;
    }

    /**
     * 解析数据返回格式，主要是区分第四种
     * 返回数据有多种格式，最终都应该转成 Code、Message、Data
     * 1：code、message、data
     * 2：Code、Message、Data
     * 3：m、e、d:{}
     * 4：m、e、d:{bizCode、msg、data} 这种格式在MP后台接口配置中只需要配内层的bizCode、msg、data即可
     */
    private Map analyseResult(Map map) {

        if (CollectionUtils.isEmpty(map)) {
            return null;
        }

        if (map.get("m") != null) {
            // 如果后台返回的是失败，这时bizCode、msg、data可能会没有
            if (!"1".equals(map.get("m").toString())) {
                map.put("bizCode", map.get("m"));
                map.put("msg", map.get("e"));
                map.put("data", map.get("d"));
                return map;
            } else {
                Object data = map.get("d");
                if (data instanceof Map) {
                    Map dataMap = (Map) data;
                    if (dataMap.containsKey("bizCode")) {
                        return dataMap;
                    }
                }
            }
        }

        return map;
    }

    /**
     * 返回码转换
     */
    private int convertReturnCode(List<ApiCode> apiCodeList, int innerCode) {

        for (ApiCode apiCode : apiCodeList) {
            if (apiCode.getInnerCode().equals(String.valueOf(innerCode))) {
                return Integer.parseInt(apiCode.getCode());
            }
        }
        return innerCode;
    }

}
