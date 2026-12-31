package com.jd.mallcoo.crm.web.config;

import com.jd.mallcoo.common.core.message.runner.config.SaasCondition;
import com.jd.mallcoo.crm.web.filter.ReplaceStreamFilter;
import com.jd.mallcoo.framework.filters.CorsFilter;
import com.jd.mallcoo.framework.filters.TraceFilter;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Conditional;
import org.springframework.context.annotation.Configuration;

@Configuration
public class FilterConfig {
    @Bean
    public FilterRegistrationBean<TraceFilter> traceFilter() {
        FilterRegistrationBean<TraceFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new TraceFilter());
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

    /**
     * 只有Saas版本才需要该Filter。私有化版若注入该Filter，会导致验签失败。
     *
     * @return
     */
    @Bean
    @Conditional(SaasCondition.class)
    public FilterRegistrationBean<ReplaceStreamFilter> replaceStreamFilter() {
        FilterRegistrationBean<ReplaceStreamFilter> registration = new FilterRegistrationBean<>();
        registration.setFilter(new ReplaceStreamFilter());
        registration.addUrlPatterns("/*");
        registration.setName("replaceStreamFilter");
        registration.setOrder(3);
        return registration;
    }
}
