package com.jd.mallcoo.open.api.web.filter.aigc;

import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;

import javax.servlet.FilterChain;
import javax.servlet.ServletException;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.io.PrintWriter;
import java.util.HashMap;
import java.util.Map;

/**
 * 全局异常处理过滤器
 */
@Slf4j
public class ExceptionHandlerFilter extends OncePerRequestFilter {

    private final ObjectMapper objectMapper = new ObjectMapper();

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
                                   FilterChain filterChain) throws ServletException, IOException {
        try {
            filterChain.doFilter(request, response);
        } catch (Exception e) {
            log.error("请求处理异常: {}", request.getRequestURI(), e);
            handleException(response, e);
        }
    }

    /**
     * 处理异常并返回错误响应
     *
     * @param response HTTP响应
     * @param exception 异常
     */
    private void handleException(HttpServletResponse response, Exception exception) {
        try {
            response.setStatus(HttpStatus.OK.value());
            response.setContentType("application/json;charset=UTF-8");

            Map<String, Object> errorResponse = new HashMap<>();
            errorResponse.put("code", -1);
            errorResponse.put("message", exception.getMessage());
            errorResponse.put("data", null);

            String jsonResponse = objectMapper.writeValueAsString(errorResponse);

            PrintWriter writer = response.getWriter();
            writer.write(jsonResponse);
            writer.flush();

        } catch (IOException e) {
            log.error("写入错误响应失败", e);
        }
    }
}
