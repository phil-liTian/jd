package com.jd.mallcoo.open.api.web.interceptors;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.open.core.mongo.open.service.ApiLogService;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.ApiLog;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.io.IOUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.HandlerInterceptor;
import org.springframework.web.servlet.ModelAndView;
import org.springframework.web.util.ContentCachingResponseWrapper;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * 开放平台API日志拦截器
 * 用于记录所有API请求和响应的详细日志信息
 *
 * @author zhangzhiheng19
 */
@Component
public class ApiLogInterceptor implements HandlerInterceptor {

    private static final Logger logger = LoggerFactory.getLogger(ApiLogInterceptor.class);
    private static final String START_TIME_KEY = "StartTime";
    private static final String NEED_LOG_KEY = "NeedLog";
    public static final String AUTH_FAILED_RESPONSE = "AuthFailedResponse";
    // 定义常量：认证失败标记属性名
    public static final String AUTH_FAILED_FLAG = "AuthFailed";

    private static final String RESPONSE_WRAPPER_KEY = "ResponseWrapper";

    // 请求头常量
    private static final String HEADER_APP_ID = "AppID";
    private static final String HEADER_TIMESTAMP = "TimeStamp";
    private static final String HEADER_PUBLIC_KEY = "PublicKey";
    private static final String HEADER_SIGN = "Sign";

    // JSON内容类型
    private static final String CONTENT_TYPE_JSON = "application/json";

    @Autowired
    private ApiLogService apiLogService;

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {
        // 只处理方法级别的处理器
        if (!(handler instanceof HandlerMethod)) {
            return true;
        }

        HandlerMethod handlerMethod = (HandlerMethod) handler;

        // 检查是否有@AddApiLogAspect注解（方法级别优先，然后类级别）
        AddApiLogAspect logAnnotation = handlerMethod.getMethodAnnotation(AddApiLogAspect.class);
        if (logAnnotation == null) {
            logAnnotation = handlerMethod.getBeanType().getAnnotation(AddApiLogAspect.class);
        }

        // 如果没有日志注解，直接返回
        if (logAnnotation == null) {
            return true;
        }

        // 标记需要记录日志并记录请求开始时间
        request.setAttribute(NEED_LOG_KEY, true);
        request.setAttribute(START_TIME_KEY, LocalDateTime.now());
        ContentCachingResponseWrapper responseWrapper = new ContentCachingResponseWrapper(response);
        request.setAttribute(RESPONSE_WRAPPER_KEY, responseWrapper);

        return true;
    }

    @Override
    public void postHandle(HttpServletRequest request, HttpServletResponse response, Object handler, ModelAndView modelAndView) throws Exception {
        // 后置处理，通常不需要做太多事情
    }

    @Override
    public void afterCompletion(HttpServletRequest request, HttpServletResponse response, Object handler, Exception ex) throws Exception {
        // 只处理方法级别的处理器
        if (!(handler instanceof HandlerMethod)) {
            return;
        }

        // 检查是否需要记录日志
        Boolean needLog = (Boolean) request.getAttribute(NEED_LOG_KEY);
        if (Boolean.TRUE != needLog) {
            return;
        }

        try {
            // 构建并保存API日志
            ApiLog apiLog = buildApiLog(request, response, ex);
            apiLogService.add(apiLog);
        } catch (Exception e) {
            logger.error("记录API响应日志失败", e);
        }
    }

    /**
     * 构建API日志对象
     */
    private ApiLog buildApiLog(HttpServletRequest request, HttpServletResponse response, Exception ex) throws IOException {
        ApiLog apiLog = new ApiLog();

        // 设置基本信息
        apiLog.setApiName(request.getRequestURI());
        apiLog.setTraceId(MyThreadLocalHelper.getTraceId());

        // 设置请求头信息
        apiLog.setAppId(request.getHeader(HEADER_APP_ID));
        apiLog.setPublicKey(request.getHeader(HEADER_PUBLIC_KEY));
        apiLog.setTimeStampStr(request.getHeader(HEADER_TIMESTAMP));
        apiLog.setSign(request.getHeader(HEADER_SIGN));

        // 设置请求体和响应信息
        apiLog.setRequestJson(getRequestBody(request));
        apiLog.setResponseJson(getResponseContent(request, response, ex));

        // 设置时间信息
        LocalDateTime startTime = (LocalDateTime) request.getAttribute(START_TIME_KEY);
        apiLog.setRequestTime(startTime != null ? startTime : LocalDateTime.now());
        apiLog.setResponseTime(LocalDateTime.now());

        return apiLog;
    }

    /**
     * 获取请求体内容
     */
    private String getRequestBody(HttpServletRequest request) throws IOException {
        if (request.getContentType() != null && request.getContentType().contains("application/json")) {
            return IOUtils.toString(request.getInputStream(), StandardCharsets.UTF_8);
        }
        return "";
    }



    /**
     * 获取响应内容
     * 尝试从请求属性中获取已经处理过的响应内容
     */
    private String getResponseContent(HttpServletRequest request, HttpServletResponse response, Exception ex) {
        // 首先检查是否已经记录了响应内容（来自认证拦截器）
        String authFailedResponse =  (String)request.getAttribute(AUTH_FAILED_RESPONSE);
        if (authFailedResponse != null) {
            return authFailedResponse;
        }

        String existingResponse = (String) request.getAttribute("RESPONSE_BODY");
        if (existingResponse != null) {
            return existingResponse;
        }

        // 检查是否有认证失败标记
        Boolean authFailed = (Boolean) request.getAttribute("AuthFailed");
        if (authFailed != null && authFailed) {
            // 认证失败的情况，响应内容已经在上面获取到了
            return existingResponse != null ? existingResponse : "{\"Code\":401,\"Message\":\"认证失败\"}";
        }

        // 如果有异常，返回异常信息
        if (ex != null) {
            return buildErrorResponse(ex);
        }

        // 对于正常响应，可以返回状态码和基本元信息
        return buildSuccessResponse(response);
    }

    /**
     * 构建错误响应信息
     */
    private String buildErrorResponse(Exception ex) {
        // 检查是否是已知的业务异常格式
        String errorMessage = ex.getMessage();
        if (errorMessage != null && (errorMessage.contains("Code") || errorMessage.contains("Message"))) {
            return errorMessage;
        }

        // 构建标准错误响应
        Map<String, Object> errorResponse = new HashMap<>();
        errorResponse.put("Code", 500);
        errorResponse.put("Message", errorMessage != null ? errorMessage : "系统异常");
        errorResponse.put("ExceptionType", ex.getClass().getSimpleName());

        return JsonUtil.serialize(errorResponse);
    }

    /**
     * 构建成功响应的元信息
     */
    private String buildSuccessResponse(HttpServletResponse response) {
        Map<String, Object> metaResponse = new HashMap<>();
        metaResponse.put("status", response.getStatus());
        metaResponse.put("contentType", response.getContentType());
        metaResponse.put("characterEncoding", response.getCharacterEncoding());
        metaResponse.put("contentLength", response.getBufferSize());
        metaResponse.put("success", true);

        return JsonUtil.serialize(metaResponse);
    }

}