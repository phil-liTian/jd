package com.jd.mallcoo.open.api.web.filter.aigc;

import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

import javax.servlet.FilterChain;
import javax.servlet.ServletException;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.UUID;

/**
 * API日志过滤器
 * 用于记录API请求和响应日志
 */
@Slf4j
public class ApiLogFilter extends OncePerRequestFilter {

    private static final String LOG_TRACE_ID = "Mc_LogTraceID";
    private static final String APP_ID = "AppID";
    private static final String PUBLIC_KEY = "PublicKey";
    private static final String TIME_STAMP = "TimeStamp";
    private static final String SIGN = "Sign";

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
                                   FilterChain filterChain) throws ServletException, IOException {

        long startTime = System.currentTimeMillis();
        String traceId = UUID.randomUUID().toString();

        try {
            // 获取请求头信息
            String appId = request.getHeader(APP_ID);
            String publicKey = request.getHeader(PUBLIC_KEY);
            String timeStamp = request.getHeader(TIME_STAMP);
            String sign = request.getHeader(SIGN);
            String host = request.getHeader("HOST");
            String requestPath = request.getRequestURI();

            // 记录请求日志
            log.info("API请求开始 - TraceID: {}, Path: {}, AppID: {}, Host: {}",
                traceId, requestPath, appId, host);

            // 将TraceID设置到请求属性中，供后续使用
            request.setAttribute(LOG_TRACE_ID, traceId);

            // 继续执行过滤器链
            filterChain.doFilter(request, response);

            // 记录响应日志
            long duration = System.currentTimeMillis() - startTime;
            log.info("API请求完成 - TraceID: {}, Path: {}, Duration: {}ms, Status: {}",
                traceId, requestPath, duration, response.getStatus());

        } catch (Exception e) {
            log.error("API请求异常 - TraceID: {}", traceId, e);
            throw e;
        }
    }

    @Override
    protected boolean shouldNotFilter(HttpServletRequest request) {
        String path = request.getRequestURI();
        // 排除某些不需要记录日志的路径
        return path.startsWith("/swagger") ||
               path.startsWith("/v2/api-docs") ||
               path.startsWith("/webjars") ||
               path.startsWith("/actuator");
    }
}
