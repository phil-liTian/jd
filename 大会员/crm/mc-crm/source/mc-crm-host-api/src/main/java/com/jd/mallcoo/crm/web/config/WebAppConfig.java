package com.jd.mallcoo.crm.web.config;

import com.jd.mallcoo.crm.web.interceptors.CheckKeyAuthInterceptor;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

/**
 * @author zzc
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private CheckKeyAuthInterceptor checkKeyAuthInterceptor;

    @Value("${cloud.deploy:false}")
    private boolean cloud;
    
    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        if (!cloud) {
            String[] swaggerExcludes = new String[]{"/swagger-resources/**", "/webjars/**", "/v2/**", "/swagger-ui.html/**", "/doc.html/**"};
            registry.addInterceptor(checkKeyAuthInterceptor).addPathPatterns("/**").excludePathPatterns(swaggerExcludes);
        }
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }
}
