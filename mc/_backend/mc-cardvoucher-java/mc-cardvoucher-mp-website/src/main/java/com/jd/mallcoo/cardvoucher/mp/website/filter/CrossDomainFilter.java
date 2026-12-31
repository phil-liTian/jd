//package com.jd.mallcoo.cardvoucher.mp.website.filter;
//
//import com.jd.mallcoo.cardvoucher.mp.website.common.core.WebConfig;
//import jakarta.servlet.FilterChain;
//import jakarta.servlet.ServletException;
//import jakarta.servlet.http.HttpServletRequest;
//import jakarta.servlet.http.HttpServletResponse;
//import org.springframework.core.Ordered;
//import org.springframework.core.annotation.Order;
//import org.springframework.stereotype.Component;
//import org.springframework.web.filter.OncePerRequestFilter;
//
//import java.io.IOException;
//
///**
// * 跨域过滤器
// * 对应 C# CrossDomainAttribute
// * 支持跨域访问
// *
// * @author mallcoo
// */
//@Component
//@Order(Ordered.HIGHEST_PRECEDENCE)
//public class CrossDomainFilter extends OncePerRequestFilter {
//
//    @Override
//    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response,
//            FilterChain filterChain) throws ServletException, IOException {
//        // 使用 WebConfig 中的跨域处理方法
//        WebConfig.crossDomain(request, response);
//        filterChain.doFilter(request, response);
//    }
//}
