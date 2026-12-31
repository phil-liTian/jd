package com.jdd.mallcoo.risk.control.mp.web.config;

import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jdd.mallcoo.risk.control.mp.web.interceptor.FileTypeInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.HttpHeaders;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private LoginInterceptor loginInterceptor;
    @Autowired
    private UserPermissionInterceptor permissionInterceptor;

    @Autowired
    private FileTypeInterceptor fileTypeInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns("/test/invoke");
        registry.addInterceptor(permissionInterceptor).addPathPatterns("/**").excludePathPatterns("/test/invoke");
        registry.addInterceptor(fileTypeInterceptor).addPathPatterns("/**").excludePathPatterns("/test/invoke");
    }

    //@Override
    //public void addCorsMappings(CorsRegistry registry) {
    //    registry.addMapping("/**")
    //            .allowedOrigins("*")
    //            .allowedMethods("*")
    //            .allowedHeaders("*", "groupid", "projectid")
    //            .exposedHeaders(HttpHeaders.SET_COOKIE, "Access-Control-Allow-Origin", "Access-Control-Allow-Credentials")
    //            .allowCredentials(true).maxAge(3600);
    //}

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }
}