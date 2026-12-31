package com.jd.mallcoo.crm.mp.web.config;

import com.jd.mallcoo.crm.mp.web.interceptor.FileTypeInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jd.mallcoo.pms.contract.filter.CheckMaintInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.ResourceHandlerRegistry;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private LoginInterceptor loginInterceptor;
    @Autowired
    private UserPermissionInterceptor permissionInterceptor;
    @Autowired
    private FileTypeInterceptor fileTypeInterceptor;
    @Autowired
    private CheckMaintInterceptor checkMaintInterceptor;

    @Value("${pms.enable:false}")
    private boolean pmsEnable;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        String[] swaggerExcludes = new String[]{"/swagger-resources/**", "/webjars/**", "/v2/**", "/swagger-ui.html/**", "/doc.html/**"};

        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns(swaggerExcludes);
        registry.addInterceptor(permissionInterceptor).addPathPatterns("/**").excludePathPatterns(swaggerExcludes);
        registry.addInterceptor(fileTypeInterceptor).addPathPatterns("/**").excludePathPatterns(swaggerExcludes);

        //if (pmsEnable) {
        //    registry.addInterceptor(checkMaintInterceptor).addPathPatterns("/**").excludePathPatterns("/");
        //}
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }

    @Override
    public void addResourceHandlers(ResourceHandlerRegistry registry) {
        registry.addResourceHandler("/**").addResourceLocations("classpath:/static/");
        WebMvcConfigurer.super.addResourceHandlers(registry);
    }
}