package com.jd.mallcoo.mp.user.pmsn.web.config;

import com.jd.mallcoo.mp.user.auth.filters.CheckStatusInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.HttpHeaders;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private LoginInterceptor loginInterceptor;
    @Autowired
    private CheckStatusInterceptor checkStatusInterceptor;
    @Autowired
    private UserPermissionInterceptor permissionInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        //swagger相关路径不做登录验证和权限验证
        String[] excludes = new String[]{"/doc.html",
                "/swagger-ui.html",
                "/swagger-ui/**",
                "/swagger-resources/**",
                "/webjars/**",
                "/v3/api-docs/**",
                "/v2/api-docs",
                "/favicon.ico",
                "/doc.html", "/actuator/prometheus", "/test/**","/task/**"};
        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
        registry.addInterceptor(checkStatusInterceptor);
        registry.addInterceptor(permissionInterceptor);
    }

    @Override
    public void addCorsMappings(CorsRegistry registry) {
        registry.addMapping("/**")
                .allowedOriginPatterns("*")//允许跨域的域名，可以用*表示允许任何域名使用
                .allowedMethods("*")//允许任何方法（post、get等）
                .allowedHeaders("*") //允许任何请求头
                .exposedHeaders(HttpHeaders.SET_COOKIE, "Authorization", "Access-Control-Allow-Origin", "Access-Control-Allow-Credentials")
                .allowCredentials(true).maxAge(3600);//带上cookie信息
    }


}