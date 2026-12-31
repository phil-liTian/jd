//package com.jd.mallcoo.cardvoucher.mp.website.filter;
//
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
// * 登录验证过滤器
// * 对应 C# CheckLoginAttribute (Filters/CheckLoginAttribute.cs)
// *
// * 合并了两个位置的 CheckLoginAttribute 逻辑：
// * 1. Filters/CheckLoginAttribute.cs - 后台管理登录验证
// * 2. Areas/API/Filters/CheckLoginAttribute.cs - API 登录验证
// *
// * @author mallcoo
// */
//@Component
//@Order(Ordered.HIGHEST_PRECEDENCE + 10)
//public class CheckLoginFilter extends OncePerRequestFilter {
//
//    private static final Logger logger = LoggerFactory.getLogger(CheckLoginFilter.class);
//
//    private final String callbackUrl;
//    private final int order;
//    private final boolean isCrossDomain;
//
//    public CheckLoginFilter() {
//        this(null, 10, false);
//    }
//
//    public CheckLoginFilter(String callbackUrl, int order, boolean isCrossDomain) {
//        this.callbackUrl = callbackUrl;
//        this.order = order;
//        this.isCrossDomain = isCrossDomain;
//    }
//
//    @Override
//    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws ServletException, IOException {
//
//        String requestUri = request.getRequestURI();
//
//        // API 路径处理（Areas/API/）
//        if (requestUri.contains("/api/")) {
//            handleApiLogin(request, response, filterChain);
//        } else {
//            // 普通页面路径处理
//            handlePageLogin(request, response, filterChain);
//        }
//    }
//
//    /**
//     * 处理页面登录验证
//     */
//    private void handlePageLogin(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws IOException, ServletException {
//        var currentUser = CheckLoginUtil.getLoginUser();
//
//        if (currentUser == null) {
//            // 未登录，重定向到登录页面
//            String encodedCallbackUrl = URLEncoder.encode(
//                WebConfig.SiteDomain + request.getRequestURI() +
//                (request.getQueryString() != null ? "?" + request.getQueryString() : ""),
//                StandardCharsets.UTF_8
//            );
//            String redirectUrl = WebConfig.Site_Passport + "?callbackUrl=" + encodedCallbackUrl;
//            response.sendRedirect(redirectUrl);
//            return;
//        }
//
//        filterChain.doFilter(request, response);
//    }
//
//    /**
//     * 处理 API 登录验证
//     */
//    private void handleApiLogin(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws IOException, ServletException {
//        var currentUser = CheckLoginUtil.getLoginUser();
//
//        if (currentUser == null) {
//            // API 未登录返回 JSON 错误
//            response.setContentType("application/json;charset=UTF-8");
//            response.setStatus(HttpServletResponse.SC_UNAUTHORIZED);
//            String jsonResponse = String.format(
//                "{\"Code\":%d,\"Message\":\"%s\"}",
//                Code.NotLogin.getValue(),
//                Code.NotLogin.getDescription()
//            );
//            response.getWriter().write(jsonResponse);
//            return;
//        }
//
//        filterChain.doFilter(request, response);
//    }
//
//    public String getCallbackUrl() {
//        return callbackUrl;
//    }
//
//    public int getOrder() {
//        return order;
//    }
//
//    public boolean isCrossDomain() {
//        return isCrossDomain;
//    }
//}
