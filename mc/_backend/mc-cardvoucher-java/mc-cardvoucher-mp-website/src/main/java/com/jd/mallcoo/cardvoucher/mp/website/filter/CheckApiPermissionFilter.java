//package com.jd.mallcoo.cardvoucher.mp.website.filter;
//
//import com.fasterxml.jackson.databind.ObjectMapper;
//import com.jd.mallcoo.cardvoucher.mp.website.core.CheckLoginUtil;
//import jakarta.servlet.FilterChain;
//import jakarta.servlet.ServletException;
//import jakarta.servlet.http.HttpServletRequest;
//import jakarta.servlet.http.HttpServletResponse;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.core.Ordered;
//import org.springframework.core.annotation.Order;
//import org.springframework.stereotype.Component;
//import org.springframework.web.filter.OncePerRequestFilter;
//
//import java.io.IOException;
//import java.util.HashMap;
//import java.util.Map;
//
///**
// * API 权限验证过滤器
// * 对应 C# CheckApiPermissionAttribute
// * 用于判断用户是否有权限访问 API
// *
// * @author mallcoo
// */
//@Component
//@Order(Ordered.HIGHEST_PRECEDENCE + 20)
//public class CheckApiPermissionFilter extends OncePerRequestFilter {
//
//    @Autowired
//    private  CheckLoginUtil checkLoginUtil;
//
//    private static final Logger logger = LoggerFactory.getLogger(CheckApiPermissionFilter.class);
//
//    private final String[] permissions;
//
//    public CheckApiPermissionFilter() {
//        this.permissions = null;
//    }
//
//    public CheckApiPermissionFilter(String... permissions) {
//        this.permissions = permissions;
//    }
//
//    @Override
//    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws ServletException, IOException {
//
//        // 如果没有指定权限，直接放行
//        if (permissions == null || permissions.length == 0) {
//            filterChain.doFilter(request, response);
//            return;
//        }
//
//        // 检查权限
//        if (!checkLoginUtil.isHasPermission(permissions)) {
//            response.setContentType("application/json;charset=UTF-8");
//            response.setStatus(HttpServletResponse.SC_FORBIDDEN);
//
//            Map<String, Object> errorResult = new HashMap<>();
//            errorResult.put("Code", -199);
//            errorResult.put("Message", "登录超时或没有此权限！");
//
//            ObjectMapper mapper = new ObjectMapper();
//            response.getWriter().write(mapper.writeValueAsString(errorResult));
//            return;
//        }
//
//        filterChain.doFilter(request, response);
//    }
//
//    public String[] getPermissions() {
//        return permissions;
//    }
//}
