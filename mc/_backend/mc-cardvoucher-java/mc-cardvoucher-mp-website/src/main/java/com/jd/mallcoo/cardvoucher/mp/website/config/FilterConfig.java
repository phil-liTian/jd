package com.jd.mallcoo.cardvoucher.mp.website.config;

import com.jd.mallcoo.framework.filters.CorsFilter;
import com.jd.mallcoo.framework.filters.TraceFilter;
import com.jd.mallcoo.trace.utility.MatchMode;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class FilterConfig {

    @Bean
    public FilterRegistrationBean<CaseInsensitiveParameterFilter> caseInsensitiveParameterFilter() {
        FilterRegistrationBean<CaseInsensitiveParameterFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new CaseInsensitiveParameterFilter());
        registration.addUrlPatterns("/*");
        registration.setName("caseInsensitiveParameterFilter");
        registration.setOrder(0);
        return registration;
    }

    @Bean
    public FilterRegistrationBean<TraceFilter> traceFilter() {
        FilterRegistrationBean<TraceFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new TraceFilter(MatchMode.FUZZY, "downloadfile","downloadfilefromurl","download"));
        registration.addUrlPatterns("/*");
        registration.setName("traceFilter");
        registration.setOrder(1);
        return registration;
    }

    @Bean
    public FilterRegistrationBean<CorsFilter> myCorsFilter() {
        FilterRegistrationBean<CorsFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new CorsFilter());
        registration.addUrlPatterns("/*");
        registration.setName("myCorsFilter");
        registration.setOrder(2);
        return registration;
    }
}
