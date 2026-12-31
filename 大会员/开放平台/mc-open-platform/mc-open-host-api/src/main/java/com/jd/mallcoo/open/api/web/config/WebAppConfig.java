package com.jd.mallcoo.open.api.web.config;

import com.jd.mallcoo.open.api.web.filter.aigc.ExceptionHandlerFilter;
import com.jd.mallcoo.open.api.web.filters.OpenAuthInterceptor;
import com.jd.mallcoo.open.api.web.interceptors.ApiLogInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.web.servlet.FilterRegistrationBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.cors.CorsConfiguration;
import org.springframework.web.cors.UrlBasedCorsConfigurationSource;
import org.springframework.web.filter.CorsFilter;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;
import org.springframework.web.util.pattern.PathPatternParser;

/**
 * @author fanweihua3
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {

    @Autowired
    private OpenAuthInterceptor openAuthInterceptor;
    @Autowired
    private ApiLogInterceptor apiLogInterceptor;

    /**
     * 配置路径匹配策略为ANT风格，实现路径大小写不敏感
     */
    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        // 下面这行是关闭大小写敏感，删除即可恢复区分大小写
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }

    @Override
    public void addInterceptors(InterceptorRegistry registry) {

        // 日志拦截器 - 优先级最高（先记录日志，再认证）
        registry.addInterceptor(apiLogInterceptor)
                .excludePathPatterns("/test/**")
                .order(1);  // 最高优先级，先执行

        // 认证拦截器 - 优先级第二
        registry.addInterceptor(openAuthInterceptor)
                .excludePathPatterns("/test/**")
                .order(2);  // 在日志拦截器之后执行
    }

    @Override
    public void addCorsMappings(CorsRegistry registry) {
        registry.addMapping("/**")
                .allowedOriginPatterns("*")
                .allowedMethods("GET", "POST", "OPTIONS", "PUT")
                .allowedHeaders("Content-Type", "X-Requested-With", "accept", "Origin", "Access-Control-Request-Method",
                        "Access-Control-Request-Headers")
                .exposedHeaders("Access-Control-Allow-Origin", "Access-Control-Allow-Credentials")
                .allowCredentials(true).maxAge(3600);
    }

    /**
     * 配置CORS跨域支持（Filter方式，与addCorsMappings二选一）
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

    /**
     * 注册异常处理过滤器
     */
    @Bean
    public FilterRegistrationBean<ExceptionHandlerFilter> exceptionHandlerFilter() {
        FilterRegistrationBean<ExceptionHandlerFilter> registrationBean = new FilterRegistrationBean<>();
        registrationBean.setFilter(new ExceptionHandlerFilter());
        registrationBean.addUrlPatterns("/*");
        registrationBean.setOrder(2);
        return registrationBean;
    }

}