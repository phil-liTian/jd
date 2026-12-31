package com.jd.mallcoo.track.rest.config;

import com.jd.mallcoo.framework.filters.CorsFilter;
import com.jd.mallcoo.track.rest.filters.CaseInsensitiveRequestParameterNameFilter;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class FilterConfig {
    @Bean
    public FilterRegistrationBean<CorsFilter> myCorsFilter() {
        FilterRegistrationBean<CorsFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new CorsFilter());
        registration.addUrlPatterns("/*");
        registration.setName("myCorsFilter");
        registration.setOrder(2);
        return registration;
    }

    @Bean
    public FilterRegistrationBean<CaseInsensitiveRequestParameterNameFilter> myRequestFilter() {
        //query查询参数忽略大小写
        FilterRegistrationBean<CaseInsensitiveRequestParameterNameFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new CaseInsensitiveRequestParameterNameFilter());
        registration.addUrlPatterns("/*");
        registration.setName("CaseInsensitiveRequestParameterNameFilter");
        registration.setOrder(2);
        return registration;
    }
}

