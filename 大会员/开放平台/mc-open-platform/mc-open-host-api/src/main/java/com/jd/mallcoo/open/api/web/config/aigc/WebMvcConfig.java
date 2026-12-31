package com.jd.mallcoo.open.api.web.config.aigc;

import com.jd.mallcoo.open.api.web.filter.aigc.ApiLogFilter;
import com.jd.mallcoo.open.api.web.filter.aigc.ExceptionHandlerFilter;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.web.cors.CorsConfiguration;
import org.springframework.web.cors.UrlBasedCorsConfigurationSource;
import org.springframework.web.filter.CorsFilter;

/**
 * Web配置类
 */
public class WebMvcConfig {

    /**
     * 配置CORS跨域支持
     */
    @Bean
    public FilterRegistrationBean<CorsFilter> corsFilter() {
        UrlBasedCorsConfigurationSource source = new UrlBasedCorsConfigurationSource();
        CorsConfiguration config = new CorsConfiguration();
        config.setAllowCredentials(true);
        config.addAllowedOriginPattern("*");
        config.addAllowedHeader("*");
        config.addAllowedMethod("*");
        source.registerCorsConfiguration("/**", config);

        FilterRegistrationBean<CorsFilter> bean = new FilterRegistrationBean<>(new CorsFilter(source));
        bean.setOrder(0);
        return bean;
    }

//    /**
//     * 注册API日志过滤器
//     */
//    @Bean
//    public FilterRegistrationBean<ApiLogFilter> apiLogFilter(ApiLogFilter apiLogFilter) {
//        FilterRegistrationBean<ApiLogFilter> registrationBean = new FilterRegistrationBean<>();
//        registrationBean.setFilter(apiLogFilter);
//        registrationBean.addUrlPatterns("/*");
//        registrationBean.setOrder(1);
//        return registrationBean;
//    }

    /**
     * 注册异常处理过滤器
     */
    public FilterRegistrationBean<ExceptionHandlerFilter> exceptionHandlerFilter(
            ExceptionHandlerFilter exceptionHandlerFilter) {
        FilterRegistrationBean<ExceptionHandlerFilter> registrationBean = new FilterRegistrationBean<>();
        registrationBean.setFilter(exceptionHandlerFilter);
        registrationBean.addUrlPatterns("/*");
        registrationBean.setOrder(2);
        return registrationBean;
    }
}
