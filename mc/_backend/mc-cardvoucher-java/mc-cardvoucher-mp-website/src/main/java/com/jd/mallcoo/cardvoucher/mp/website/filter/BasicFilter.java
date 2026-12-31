//package com.jd.mallcoo.cardvoucher.mp.website.filter;
//
//import com.jd.mallcoo.cardvoucher.mp.website.core.CheckLoginUtil;
//import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
//import jakarta.servlet.FilterChain;
//import jakarta.servlet.ServletException;
//import jakarta.servlet.http.HttpServletRequest;
//import jakarta.servlet.http.HttpServletResponse;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.core.Ordered;
//import org.springframework.core.annotation.Order;
//import org.springframework.stereotype.Component;
//import org.springframework.web.filter.OncePerRequestFilter;
//
//import java.io.IOException;
//import java.net.URLEncoder;
//import java.nio.charset.StandardCharsets;
//
///**
// * 基本过滤器
// * 对应 C# BasicAttribute
// * 用于处理基础请求信息，如获取登录用户、验证登录状态等
// *
// * @author mallcoo
// */
//@Component
//@Order(Ordered.HIGHEST_PRECEDENCE + 5)
//public class BasicFilter extends OncePerRequestFilter {
//
//    private static final Logger logger = LoggerFactory.getLogger(BasicFilter.class);
//
//    public BasicFilter() {
//    }
//
//    @Override
//    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws ServletException, IOException {
//
//        // 获取当前登录用户
//        var currentUser = AuthContextUtil.getCurrentUser();
//        // 将用户信息设置到请求属性中，供后续使用
//        request.setAttribute("currentUser", currentUser);
//
//        // 登录验证
//        if (currentUser == null) {
//            String requestUri = request.getRequestURI();
//
//            // API 请求返回 401
//            if (requestUri.contains("/api/")) {
//                response.setContentType("application/json;charset=UTF-8");
//                response.setStatus(HttpServletResponse.SC_UNAUTHORIZED);
//                response.getWriter().write("{\"Code\":401,\"Message\":\"未登录\"}");
//                return;
//            }
//
////            // 页面请求重定向到登录页面
////            String encodedUrl = URLEncoder.encode(
////                WebConfig.SiteDomain + request.getRequestURI() +
////                (request.getQueryString() != null ? "?" + request.getQueryString() : ""),
////                StandardCharsets.UTF_8
////            );
////            String redirectUrl = WebConfig.Site_Passport + "?callbackUrl=" + encodedUrl;
////            response.sendRedirect(redirectUrl);
//            return;
//        }
//
//        // 用户已登录，继续处理
//        request.setAttribute("user", currentUser);
//
//        filterChain.doFilter(request, response);
//    }
//
//    @Override
//    protected boolean shouldNotFilter(HttpServletRequest request) {
//        // 排除某些路径不需要过滤
//        String path = request.getRequestURI();
//        return path.contains("/login")
//            || path.contains("/error")
//            || path.contains("/static/")
//            || path.contains("/public/")
//            || path.contains("/test/")
//            || path.contains("/doc.html")
//            || path.contains("/actuator/");
//    }
//}
