package com.jd.mallcoo.mp.user.common.filter;

import org.springframework.stereotype.Component;
import org.springframework.util.AntPathMatcher;

import javax.servlet.*;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;

@Component
public class ErrorMethodFilter implements Filter {
    private final AntPathMatcher pathMatcher = new AntPathMatcher();

    @Override
    public void doFilter(ServletRequest request, ServletResponse response, FilterChain chain)
            throws IOException, ServletException {
        HttpServletRequest req = (HttpServletRequest) request;

        String requestUri = req.getRequestURI();

        // 路径规范化：将连续斜杠替换为单斜杠
        String normalizedUri = requestUri.replaceAll("/+", "/");

        // 使用AntPathMatcher匹配路径模式
        boolean isErrorPath = pathMatcher.match("/error", normalizedUri) ||
                pathMatcher.match("/error/*", normalizedUri);

        if (isErrorPath &&
                !(req.getMethod().equals("GET") || req.getMethod().equals("POST"))) {
            ((HttpServletResponse) response).sendError(HttpServletResponse.SC_METHOD_NOT_ALLOWED);
            return;
        }
        chain.doFilter(request, response);
    }
}