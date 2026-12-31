//package com.jd.mallcoo.cardvoucher.mp.website.filter;
//
//import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
//import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
//import com.jd.mallcoo.cardvoucher.mp.website.core.CheckLoginUtil;
//import com.fasterxml.jackson.databind.ObjectMapper;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.core.annotation.Order;
//import org.springframework.stereotype.Component;
//import org.springframework.web.filter.OncePerRequestFilter;
//
//import javax.servlet.FilterChain;
//import javax.servlet.ServletException;
//import javax.servlet.http.HttpServletRequest;
//import javax.servlet.http.HttpServletResponse;
//import java.io.IOException;
//import java.util.HashMap;
//import java.util.Map;
//
///**
// * 权限检查过滤器
// * 用于检查用户是否有访问特定资源的权限
// */
//@Slf4j
//@Component
//@Order(15)
//public class CheckPermissionFilter extends OncePerRequestFilter {
//
//    private final ObjectMapper objectMapper = new ObjectMapper();
//
//    private PermissionList[] permissions;
//    private String permissionMsg;
//    private String redirectUrl;
//    private String redirectType;
//
//    public CheckPermissionFilter() {
//    }
//
//    public CheckPermissionFilter(PermissionList[] permissions) {
//        this.permissions = permissions;
//    }
//
//    public CheckPermissionFilter(PermissionList[] permissions, String redirectType) {
//        this.permissions = permissions;
//        this.redirectType = redirectType;
//    }
//
//    /**
//     * 设置权限列表
//     */
//    public void setPermissions(PermissionList[] permissions) {
//        this.permissions = permissions;
//    }
//
//    /**
//     * 设置权限提示消息
//     */
//    public void setPermissionMsg(String permissionMsg) {
//        this.permissionMsg = permissionMsg;
//    }
//
//    /**
//     * 设置重定向URL
//     */
//    public void setRedirectUrl(String redirectUrl) {
//        this.redirectUrl = redirectUrl;
//    }
//
//    /**
//     * 设置重定向类型
//     */
//    public void setRedirectType(String redirectType) {
//        this.redirectType = redirectType;
//    }
//
//    @Override
//    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
//                                     FilterChain filterChain) throws ServletException, IOException {
//
//        String requestUri = request.getRequestURI();
//        log.debug("CheckPermissionFilter processing request: {}", requestUri);
//
//        // 如果没有配置权限，直接放行
//        if (permissions == null || permissions.length == 0) {
//            filterChain.doFilter(request, response);
//            return;
//        }
//
//        // 检查用户是否有权限
//        boolean hasPermission = CheckLoginUtil.isHasPermission(permissions);
//
//        if (!hasPermission) {
//            String msg = (permissionMsg != null && !permissionMsg.isEmpty()) ?
//                         permissionMsg : "登录超时或没有此权限！";
//
//            if ("json".equalsIgnoreCase(redirectType)) {
//                // 返回JSON格式的错误信息
//                response.setContentType("application/json; charset=utf-8");
//                Map<String, Object> result = new HashMap<>();
//                result.put("code", CodeEnum.PERMISSION_DENIED.getCode());
//                result.put("message", msg);
//                response.getWriter().write(objectMapper.writeValueAsString(result));
//                return;
//            } else {
//                // 重定向到错误页面
//                String redirect = (redirectUrl != null && !redirectUrl.isEmpty()) ?
//                                  redirectUrl : WebConfig.getSitePassport();
//                response.sendRedirect(redirect);
//                return;
//            }
//        }
//
//        filterChain.doFilter(request, response);
//    }
//
//    @Override
//    protected boolean shouldNotFilter(HttpServletRequest request) {
//        // 可以在这里添加不需要过滤的路径
//        String path = request.getRequestURI();
//        return path.startsWith("/error") ||
//               path.startsWith("/swagger") ||
//               path.startsWith("/v3/api-docs");
//    }
//}
