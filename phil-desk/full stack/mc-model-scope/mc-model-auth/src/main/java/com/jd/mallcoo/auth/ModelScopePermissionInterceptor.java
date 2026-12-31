package com.jd.mallcoo.auth;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;
import org.springframework.web.method.HandlerMethod;
import org.springframework.web.servlet.HandlerInterceptor;

/** 所有接入方共用的 ModelScope 权限拦截器。 */
@Component
public class ModelScopePermissionInterceptor implements HandlerInterceptor {
    private static final Logger LOGGER = LoggerFactory.getLogger(ModelScopePermissionInterceptor.class);

    private final ModelScopePermissionService permissionService;
    private final ObjectMapper objectMapper;

    public ModelScopePermissionInterceptor(ModelScopePermissionService permissionService, ObjectMapper objectMapper) {
        this.permissionService = permissionService;
        this.objectMapper = objectMapper;
    }

    @Override
    public boolean preHandle(HttpServletRequest request, HttpServletResponse response, Object handler)
            throws Exception {
        if (!(handler instanceof HandlerMethod handlerMethod)) {
            return true;
        }
        CheckModelScopePermission annotation = handlerMethod
                .getMethodAnnotation(CheckModelScopePermission.class);
        if (annotation == null) {
            return true;
        }
        var user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            writeDenied(response, 1002, "请先登录MP后台");
            return false;
        }
        try {
            if (permissionService.hasPermission(user.getName(), annotation.value())) {
                return true;
            }
        } catch (Exception exception) {
            LOGGER.error("ModelScope permission check failed", exception);
        }
        writeDenied(response, 1009, "没有权限！");
        return false;
    }

    private void writeDenied(HttpServletResponse response, int code, String message) throws Exception {
        response.setContentType("application/json; charset=utf-8");
        response.getWriter().print(objectMapper.writeValueAsString(new ResultVO<>(code, message)));
        response.getWriter().close();
        response.flushBuffer();
    }
}
