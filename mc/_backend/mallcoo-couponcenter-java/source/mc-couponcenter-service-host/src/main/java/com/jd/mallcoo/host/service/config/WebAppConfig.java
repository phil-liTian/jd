package com.jd.mallcoo.host.service.config;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.common.config.CustomPropertyNamingStrategy;
import org.springframework.beans.factory.InitializingBean;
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
public class WebAppConfig implements WebMvcConfigurer, InitializingBean {

    @Autowired(required = false)
    private ObjectMapper objectMapper;

    @Autowired
    private CustomPropertyNamingStrategy customPropertyNamingStrategy;

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
    }

    @Override
    public void afterPropertiesSet() {
        if (objectMapper != null) {
            // 保持原有的字段名称
            objectMapper.setPropertyNamingStrategy(customPropertyNamingStrategy);
        }
    }
}

