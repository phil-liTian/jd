package com.jd.mallcoo.tuan.host.mp.config;

import com.jd.mallcoo.mp.user.auth.filters.CheckStatusInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jd.mallcoo.tuan.common.upload.UploadInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

/**
 * Web 路由配置类
 *
 * @author mallcoo
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private LoginInterceptor loginInterceptor;
    @Autowired
    private UserPermissionInterceptor permissionInterceptor;
    @Autowired
    private CheckStatusInterceptor checkStatusInterceptor;
    @Autowired
    private UploadInterceptor uploadInterceptor;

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
                "/doc.html", "/actuator/prometheus", "/test/**"};
        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
        registry.addInterceptor(permissionInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
        registry.addInterceptor(checkStatusInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
        registry.addInterceptor(uploadInterceptor);
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }
}
