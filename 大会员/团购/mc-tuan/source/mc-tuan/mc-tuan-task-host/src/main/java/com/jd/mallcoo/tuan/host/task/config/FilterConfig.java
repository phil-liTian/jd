//package com.jd.mallcoo.tuan.host.task.config;
//
//import com.jd.mallcoo.framework.filters.CorsFilter;
//import com.jd.mallcoo.framework.filters.TraceFilter;
//import org.springframework.boot.web.servlet.FilterRegistrationBean;
//import org.springframework.context.annotation.Bean;
//import org.springframework.context.annotation.Configuration;
//
//@Configuration
//public class FilterConfig {
//    @Bean
//    public FilterRegistrationBean<TraceFilter> traceFilter() {
//        FilterRegistrationBean<TraceFilter> registration = new FilterRegistrationBean<>();
//        registration.setFilter(new TraceFilter());
//        registration.addUrlPatterns("/*");
//        registration.setName("traceFilter");
//        registration.setOrder(1);
//        return registration;
//    }
//
//    @Bean
//    public FilterRegistrationBean<CorsFilter> myCorsFilter() {
//        FilterRegistrationBean<CorsFilter> registration = new FilterRegistrationBean<>();
//        registration.setFilter(new CorsFilter());
//        registration.addUrlPatterns("/*");
//        registration.setName("myCorsFilter");
//        registration.setOrder(2);
//        return registration;
//    }
//}
