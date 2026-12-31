package com.example.demo.common.filter;

import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.slf4j.MDC;
import org.springframework.web.filter.OncePerRequestFilter;
import org.springframework.web.util.ContentCachingRequestWrapper;
import org.springframework.web.util.ContentCachingResponseWrapper;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.List;
import java.util.UUID;

public class RequestLoggingFilter extends OncePerRequestFilter {

    private static final Logger log = LoggerFactory.getLogger(RequestLoggingFilter.class);

    private static final int MAX_REQUEST_BODY_LENGTH = 1000;
    private static final int MAX_RESPONSE_BODY_LENGTH = 2000;
    static final String TRACE_ID_KEY = "traceId";

    private static final List<String> SKIP_PREFIXES = List.of(
        "/swagger-ui",
        "/doc.html",
        "/v3/api-docs",
        "/swagger-resources",
        "/webjars"
    );

    @Override
    protected void doFilterInternal(HttpServletRequest request,
                                    HttpServletResponse response,
                                    FilterChain chain) throws ServletException, IOException {
        String uri = request.getRequestURI();
        if (shouldSkip(uri)) {
            chain.doFilter(request, response);
            return;
        }

        String traceId = UUID.randomUUID().toString();
        MDC.put(TRACE_ID_KEY, traceId);

        ContentCachingRequestWrapper wrappedReq = new ContentCachingRequestWrapper(request);
        ContentCachingResponseWrapper wrappedResp = new ContentCachingResponseWrapper(response);

        long startTime = System.currentTimeMillis();
        try {
            chain.doFilter(wrappedReq, wrappedResp);
        } finally {
            long cost = System.currentTimeMillis() - startTime;

            String requestBody = new String(wrappedReq.getContentAsByteArray(), StandardCharsets.UTF_8);
            String responseBody = new String(wrappedResp.getContentAsByteArray(), StandardCharsets.UTF_8);

            log.info("[LOG] traceId={} | {} {} | IP={} | body={} | status={} | resp={} | cost={}ms",
                traceId,
                request.getMethod(),
                uri,
                getClientIp(request),
                truncate(requestBody, MAX_REQUEST_BODY_LENGTH),
                wrappedResp.getStatus(),
                truncate(responseBody, MAX_RESPONSE_BODY_LENGTH),
                cost
            );

            wrappedResp.copyBodyToResponse();
            MDC.remove(TRACE_ID_KEY);
        }
    }

    private boolean shouldSkip(String uri) {
        return SKIP_PREFIXES.stream().anyMatch(uri::startsWith);
    }

    static String truncate(String s, int maxLength) {
        if (s == null || s.length() <= maxLength) return s;
        return s.substring(0, maxLength);
    }

    static String getClientIp(HttpServletRequest request) {
        String forwarded = request.getHeader("X-Forwarded-For");
        if (forwarded != null && !forwarded.isBlank()) {
            return forwarded.split(",")[0].trim();
        }
        return request.getRemoteAddr();
    }
}
