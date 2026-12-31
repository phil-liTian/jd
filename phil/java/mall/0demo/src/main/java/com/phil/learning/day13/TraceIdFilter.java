package com.phil.learning.day13;

import jakarta.servlet.*;
import jakarta.servlet.http.*;
import org.slf4j.*;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;
import java.io.IOException;
import java.util.UUID;

@Component
public class TraceIdFilter extends OncePerRequestFilter {
    private static final Logger log = LoggerFactory.getLogger(TraceIdFilter.class);
    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response, FilterChain chain)
            throws ServletException, IOException {
        String incoming = request.getHeader("X-Trace-Id");
        String traceId = incoming != null && incoming.matches("[a-zA-Z0-9_-]{1,64}")
                ? incoming : UUID.randomUUID().toString();
        MDC.put("traceId", traceId);
        response.setHeader("X-Trace-Id", traceId);
        long start = System.nanoTime();
        try {
            chain.doFilter(request, response);
        } finally {
            // 不打印 token、请求体或邮箱；线程会复用，所以 finally 必须清理 MDC。
            log.info("request method={} status={} durationMicros={}", request.getMethod(),
                    response.getStatus(), (System.nanoTime() - start) / 1000);
            MDC.remove("traceId");
        }
    }
}
