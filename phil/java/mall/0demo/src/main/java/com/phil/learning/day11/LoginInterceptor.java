package com.phil.learning.day11;

import com.fasterxml.jackson.databind.ObjectMapper;
import jakarta.servlet.http.*;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.servlet.HandlerInterceptor;

/** 固定 token 仅用于演示拦截器，不是实际登录系统。 */
@Component
public class LoginInterceptor implements HandlerInterceptor {
    private final String token;
    private final ObjectMapper json;
    public LoginInterceptor(@Value("${learning.auth.token}") String token, ObjectMapper json) {
        this.token = token; this.json = json;
    }
    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler) throws Exception {
        // 断点：这里执行在 Controller 之前；Filter 已经创建 traceId。
        if (("Bearer " + token).equals(request.getHeader("Authorization"))) return true;
        response.setStatus(401);
        response.setContentType("application/json;charset=UTF-8");
        json.writeValue(response.getWriter(), ApiResponse.error("UNAUTHORIZED", "请携带学习 token"));
        return false;
    }
}
