package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.service.CheckOpenAuthRequest;
import com.jd.mallcoo.open.repository.open.ext.ApiLogRepository;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.ApiLog;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
@Service
public class ApiLogService {

    @Autowired
    private ApiLogRepository apiLogRepository;

    private static final String CONTEXT = "CallbackUrl=【{0}】;TraceID=【{1}】;";

    /**
     * 新增接口日志
     *
     * @param apiLog
     * @return
     */
    public ApiLog add(ApiLog apiLog) {

        return apiLogRepository.addApiLog(apiLog);
    }

    /**
     * 新增接口日志
     *
     * @param apiName     接口名称
     * @param appId       应用id
     * @param publicKey   公钥
     * @param callbackUrl 回调地址
     */
    public ApiLog addApiLog(String apiName, String appId, String publicKey, String callbackUrl) {

        var traceId = MyThreadLocalHelper.getTraceId();
        String context = MessageFormat.format(CONTEXT, callbackUrl, traceId);
        ApiLog apiLog = new ApiLog();
        apiLog.setApiName(apiName);
        apiLog.setPublicKey(publicKey);
        apiLog.setAppId(appId);
        apiLog.setTraceId(traceId);
        apiLog.setRequestJson(context);
        return this.add(apiLog);
    }

    /**
     * 新增接口日志
     *
     * @param apiName   接口名称
     * @param appId     应用id
     * @param publicKey 公钥
     * @param context   描述
     */
    public ApiLog addApiLogWithContext(String apiName, String appId, String publicKey, String context) {

        var traceId = MyThreadLocalHelper.getTraceId();
        ApiLog apiLog = new ApiLog();
        apiLog.setApiName(apiName);
        apiLog.setPublicKey(publicKey);
        apiLog.setAppId(appId);
        apiLog.setTraceId(traceId);
        apiLog.setRequestJson(context);
        return this.add(apiLog);
    }

    /**
     * 记录开放平台接口日志
     *
     * @param request
     * @param requestJson
     * @param responseJson
     */
    public void addApiLog(CheckOpenAuthRequest request, String requestJson, String responseJson) {

        if (request == null) {
            return;
        }

        var apiLog = new ApiLog();
        apiLog.setApiName(request.getApiName());
        apiLog.setAppId(request.getAppId());
        apiLog.setSign(request.getSign());
        apiLog.setPublicKey(request.getPublicKey());
        apiLog.setTimeStampStr(request.getTimeStamp());
        apiLog.setTraceId(MyThreadLocalHelper.getTraceId());
        apiLog.setRequestJson(requestJson);
        apiLog.setResponseJson(responseJson);
        apiLog.setRequestTime(request.getRequestTime());
        apiLog.setResponseTime(LocalDateTime.now());
        this.add(apiLog);
    }
}
