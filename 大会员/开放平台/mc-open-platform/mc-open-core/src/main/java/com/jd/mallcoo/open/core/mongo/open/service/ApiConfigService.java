package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.MallCubeApiRequest;
import com.jd.mallcoo.open.contract.openapi.OpenApiDebugRequest;
import com.jd.mallcoo.open.contract.openapi.OpenApiRequest;
import com.jd.mallcoo.open.contract.openapi.res.entity.MallCubeApiResponse;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.contract.utils.OpenApiResponseBuilder;
import com.jd.mallcoo.open.core.mongo.open.annotation.ExecuteTimeAspect;
import com.jd.mallcoo.open.core.mongo.open.entity.ApiConfigWrapper;
import com.jd.mallcoo.open.core.mongo.open.mapper.ApiCodeMapper;
import com.jd.mallcoo.open.core.mongo.open.mapper.ApiParamMapper;
import com.jd.mallcoo.open.repository.open.ApiConfigRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.aop.framework.AopContext;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.LinkedHashMap;
import java.util.Map;

/**
 * 接口配置服务
 */
@Service
public class ApiConfigService {
    private final Logger logger = LoggerFactory.getLogger(ApiConfigService.class);

    // 超时时间，单位为秒
    private static final String READ_TIMEOUT = "ReadTimeout";
    private static final String CALLBACK_URL = "CallbackUrl";

    /**
     * uniqueId
     */
    private static final String UNIQUE_ID = "UniqueId";

    /**
     * AppId
     */
    private static final String APP_ID = "AppId";

    @Autowired
    private ApiConfigRepository apiConfigRepository;

    @Autowired
    private HttpTransportService httpTransportService;

    @Autowired
    private ApiCodeService apiCodeService;

    @Autowired
    private ApiParamService apiParamService;

    @Autowired
    private ApiResponseService apiResponseService;

    @Autowired
    private JsonParamConvertService jsonParamConvertService;

    @Autowired
    private CallbackService callbackService;

    @Autowired
    private BasicInfoService basicInfoService;

    /**
     * 通用接口
     */
    public OpenApiResponse invoke(OpenApiRequest request) {


        // 获取当前应用基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return OpenApiResponseBuilder.fail(BizCodeEnum.PARAMS_ERROR);
        }


        var url = request.getUrl();
        var obj = request.getData();

        Map data;

        if (obj instanceof Map) {
            data = (Map) obj;
        } else {
            // 当开放平台送过来的data是空或者不是json数据时，默认给空值
            data = new LinkedHashMap<>();
        }

        // 根据开放平台的 ApiUrl 查询已发布的接口配置
        var proxy = (ApiConfigService) AopContext.currentProxy();
        var apiConfigWrapper = proxy.getApiConfigWrapper(url, null);

        var apiConfig = apiConfigWrapper.getApiConfig();

        if (apiConfig.getIsNeedCallback()) {
            String callbackUrl = data.get(CALLBACK_URL) == null ? "" : data.get(CALLBACK_URL).toString();
            var uniqueId = callbackService.recordCallbackInfo(basicInfo, apiConfig, callbackUrl);
            MyThreadLocalHelper.set(UNIQUE_ID, uniqueId);
            MyThreadLocalHelper.set(APP_ID, basicInfo.getAppID());
        }

        // 请求参数转换
        var innerData = jsonParamConvertService.transferToInnerParam(data, apiConfigWrapper.getReqApiParamList(), basicInfo);

        // 调用内部接口
        var httpResponse = httpTransportService.submit(apiConfig.getInnerApiUrl(), innerData);

        // 返回数据/返回码转换
        var apiResponse = apiResponseService.convert(httpResponse, apiConfigWrapper, basicInfo);
        return apiResponse;
    }

    /**
     * 组装接口配置相关参数
     */
    @ExecuteTimeAspect
    public ApiConfigWrapper getApiConfigWrapper(String url, String method) {

        var apiConfigWrapper = new ApiConfigWrapper();
        var apiConfigList = !StringUtils.hasText(method) ? apiConfigRepository.findListByApiUrl(url)
                : apiConfigRepository.findListByMethod(method);
        if (CollectionUtils.isEmpty(apiConfigList)) {
            throw new BizException(BizCodeEnum.SERVICE_NOT_EXITS);
        }

        ApiConfig apiConfig = null;

        if (apiConfigList.size() > 1) {
            int count = 0;
            for (ApiConfig tempApiConfig : apiConfigList) {
                if (tempApiConfig.getStatus() == 3 || tempApiConfig.getStatus() == 1) {
                    count++;
                    apiConfig = tempApiConfig;
                }
            }

            if (count > 1) {
                throw new BizException(BizCodeEnum.SERVICE_DUPLICATE);
            } else if (apiConfig == null) {
                throw new BizException(BizCodeEnum.SERVICE_NOT_EXITS);
            }
        } else {
            apiConfig = apiConfigList.get(0);
            // 只有预发布或已上线的接口才能提供服务 0：待启用；1：预发布；2：已下架；3：已上线
            if (apiConfig.getStatus() == 0) {
                throw new BizException(BizCodeEnum.SERVICE_STATUS_NOT_PUBLISH);
            } else if (apiConfig.getStatus() == 2) {
                throw new BizException(BizCodeEnum.SERVICE_STATUS_IS_DOWN);
            }
        }

        apiConfigWrapper.setApiConfig(apiConfig);
        apiConfigWrapper.setReturnCodeList(apiCodeService.getApiCodeList(apiConfig.getId()));

        var paramSimMap = apiParamService.getApiParamSimList(apiConfig.getId());
        apiConfigWrapper.setReqApiParamList(paramSimMap.get("Req"));
        apiConfigWrapper.setRespApiParamList(paramSimMap.get("Resp"));

        // 根据不同的接口设置不同的超时时间
        Integer readTimeout = apiConfig.getReadTimeout();
        if (readTimeout != null) {
            MyThreadLocalHelper.set(READ_TIMEOUT, readTimeout);
        }

        return apiConfigWrapper;
    }

    public Map mallCubeInvoke(MallCubeApiRequest request) {
        var method = request.getMethod();
        var data = request.getData();
        var basicInfo = request.getBasicInfo();
        var proxy = (ApiConfigService) AopContext.currentProxy();
        var apiConfigWrapper = proxy.getApiConfigWrapper(null, method);
        var apiConfig = apiConfigWrapper.getApiConfig();
        // 请求参数转换
        var innerData = jsonParamConvertService.transferToInnerParam(data, apiConfigWrapper.getReqApiParamList(), basicInfo);
        // 调用内部接口
        var httpResponse = httpTransportService.submit(apiConfig.getInnerApiUrl(), innerData);
        var apiResponse = apiResponseService.mallCubeConvert(httpResponse, apiConfigWrapper, basicInfo);
        return apiResponse;

    }

    /**
     * 接口调试功能
     */
    public OpenApiResponse debugInvoke(OpenApiDebugRequest request) {

        var data = request.getRequestData();
        var basicInfo = request.getBasicInfo();

        var apiConfigWrapper = getApiConfigWrapper(request);

        var apiConfig = apiConfigWrapper.getApiConfig();

        // 请求参数转换
        var innerData = jsonParamConvertService.transferToInnerParam(data, apiConfigWrapper.getReqApiParamList(), basicInfo);

        // 调用内部接口
        var httpResponse = httpTransportService.submit(apiConfig.getInnerApiUrl(), innerData);

        // 返回数据/返回码转换
        var apiResponse = apiResponseService.convert(httpResponse, apiConfigWrapper, basicInfo);
        return apiResponse;
    }
    public Map mallCubeDebug(OpenApiDebugRequest request) {
        var data = request.getRequestData();
        var basicInfo = request.getBasicInfo();

        var apiConfigWrapper = getApiConfigWrapper(request);

        var apiConfig = apiConfigWrapper.getApiConfig();
        var innerData = jsonParamConvertService.transferToInnerParam(data, apiConfigWrapper.getReqApiParamList(), basicInfo);
        var httpResponse = httpTransportService.submit(apiConfig.getInnerApiUrl(), innerData);
        var apiResponse = apiResponseService.mallCubeConvert(httpResponse, apiConfigWrapper, basicInfo);
        return apiResponse;
    }
    /**
     * 组装接口配置相关参数
     */
    public ApiConfigWrapper getApiConfigWrapper(OpenApiDebugRequest request) {

        var apiConfigWrapper = new ApiConfigWrapper();

        var apiConfig = new ApiConfig();
        apiConfig.setInnerApiUrl(request.getInnerApiUrl());

        apiConfigWrapper.setApiConfig(apiConfig);
        apiConfigWrapper.setReturnCodeList(ApiCodeMapper.INSTANCE.toApiCodeList(request.getReturnCodeList()));
        apiConfigWrapper.setReqApiParamList(ApiParamMapper.INSTANCE.toApiParamSimList(request.getRequestParamsList()));
        apiConfigWrapper.setRespApiParamList(ApiParamMapper.INSTANCE.toApiParamSimList(request.getResponseParamsList()));

        // 根据不同的接口设置不同的超时时间
        Integer readTimeout = request.getReadTimeout();
        if (readTimeout != null) {
            MyThreadLocalHelper.set(READ_TIMEOUT, readTimeout);
        }

        return apiConfigWrapper;
    }


}
