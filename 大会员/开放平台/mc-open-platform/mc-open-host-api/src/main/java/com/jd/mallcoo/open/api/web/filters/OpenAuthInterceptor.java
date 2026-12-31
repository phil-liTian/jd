package com.jd.mallcoo.open.api.web.filters;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.contract.service.CheckOpenAuthRequest;
import com.jd.mallcoo.open.contract.utils.OpenApiResponseBuilder;
import com.jd.mallcoo.open.core.mongo.open.service.ApiAuthorityService;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.io.IOUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.HandlerInterceptor;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.io.PrintWriter;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;

/**
 * 开放平台接口鉴权认证拦截器
 *
 * @author fanweihua3
 */
@Component
public class OpenAuthInterceptor implements HandlerInterceptor {

    private static Logger logger = LoggerFactory.getLogger(OpenAuthInterceptor.class);
    private static final String BASIC_INFO = "BasicInfo";
    public static final String AUTH_FAILED_RESPONSE = "AuthFailedResponse";
    // 定义常量：认证失败标记属性名
    public static final String AUTH_FAILED_FLAG = "AuthFailed";

    @Autowired
    private ApiAuthorityService apiAuthorityService;

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {

        // 请求的方法是否有注解
        boolean haveAnnotation = handler.getClass().isAssignableFrom(HandlerMethod.class);
        if (!haveAnnotation) {
            return true;
        }

        if (handler instanceof HandlerMethod) {
            HandlerMethod handlerMethod = (HandlerMethod) handler;
            OpenAuthCheck openAuthCheck = handlerMethod.getMethodAnnotation(OpenAuthCheck.class);
            if (openAuthCheck != null) {
                var checkOpenAuthRequest = buildCheckOpenAuthRequest(request);
                try {
                    var bizResult = apiAuthorityService.checkOpenAuth(checkOpenAuthRequest);
                    if (bizResult.bizCode != 1) {
                        OpenApiResponse openApiResponse = new OpenApiResponse(bizResult.bizCode, bizResult.msg);
                        String responseJson = JsonUtil.serialize(openApiResponse);
                        request.setAttribute(AUTH_FAILED_RESPONSE, responseJson);
                        request.setAttribute(AUTH_FAILED_FLAG, true);
                        handleJson(response, openApiResponse);
                        return false;
                    }

                    // 将应用相关信息保存到当前线程请求上下文之中
                    MyThreadLocalHelper.set(BASIC_INFO, JsonUtil.serialize(bizResult.data));
                } catch (Exception ex) {
                    logger.error("checkOpenAuth error", ex);
                    OpenApiResponse openApiResponse = OpenApiResponseBuilder.fail(BizCodeEnum.ERROR);
                    String responseJson = JsonUtil.serialize(openApiResponse);
                    request.setAttribute(AUTH_FAILED_RESPONSE, responseJson);
                    request.setAttribute(AUTH_FAILED_FLAG, true);
                    handleJson(response, openApiResponse);
                    return false;
                }
            }
        }

        return true;
    }

    /**
     * 构造检查请求
     *
     * @param request
     * @return
     * @throws IOException
     */
    private CheckOpenAuthRequest buildCheckOpenAuthRequest(HttpServletRequest request) throws IOException {

        CheckOpenAuthRequest checkOpenAuthRequest = new CheckOpenAuthRequest();
        checkOpenAuthRequest.setAppId(request.getHeader("AppID"));
        checkOpenAuthRequest.setPublicKey(request.getHeader("PublicKey"));
        checkOpenAuthRequest.setTimeStamp(request.getHeader("TimeStamp"));
        checkOpenAuthRequest.setSign(request.getHeader("Sign"));
        checkOpenAuthRequest.setMallId(request.getHeader("MallID"));
        checkOpenAuthRequest.setApiName(request.getRequestURI());
        checkOpenAuthRequest.setJsonData(getRequestBody(request));
        checkOpenAuthRequest.setRequestTime(LocalDateTime.now());

        // 记录请求日志
        MyThreadLocalHelper.set("OpenRequest", checkOpenAuthRequest);
        return checkOpenAuthRequest;
    }

    /**
     * 从http body中读取请求参数
     *
     * @param request
     * @return
     * @throws IOException
     */
    private String getRequestBody(HttpServletRequest request) throws IOException {

        return new String(IOUtils.toByteArray(request.getInputStream()), StandardCharsets.UTF_8);
    }

    private static void handleJson(HttpServletResponse response, OpenApiResponse openApiResponse) throws IOException {

        response.setContentType("application/json; charset=utf-8");
        PrintWriter writer = response.getWriter();
        writer.print(JsonUtil.serialize(openApiResponse));
        writer.close();
        response.flushBuffer();
    }
}
