package com.jd.mallcoo.cardvoucher.mp.website.config;

import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jd.mallcoo.multimedia.upload.client.filter.UploadInterceptorV3;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Configuration;
import org.springframework.format.FormatterRegistry;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;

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
    private UploadInterceptorV3 uploadInterceptor;

    @Override
    public void addInterceptors(InterceptorRegistry registry) {
        //swagger相关路径不做登录验证和权限验证
        String[] excludes = new String[]{"/doc.html", "/swagger-ui.html", "/swagger-resources/**", "/webjars/**", "/favicon.ico", "/actuator/**", "/test/**", "/v2/api-docs","/v3/api-docs/*"};

        registry.addInterceptor(loginInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
//        registry.addInterceptor(permissionInterceptor).addPathPatterns("/**").excludePathPatterns(excludes);
        registry.addInterceptor(uploadInterceptor);
    }

    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        AntPathMatcher matcher = new AntPathMatcher();
        matcher.setCaseSensitive(false);
        configurer.setPathMatcher(matcher);
        configurer.setUseTrailingSlashMatch(true);
    }

    @Override
    public void addFormatters(FormatterRegistry registry) {
        registry.addConverter(String.class, LocalDateTime.class, source -> {
            if (source == null || source.trim().isEmpty()) {
                return null;
            }
            String s = source.trim();
            // 尝试带时间的格式
            for (DateTimeFormatter fmt : new DateTimeFormatter[]{
                    DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"),
                    DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss"),
                    DateTimeFormatter.ISO_LOCAL_DATE_TIME
            }) {
                try {
                    return LocalDateTime.parse(s, fmt);
                } catch (DateTimeParseException ignored) {
                }
            }
            // 尝试纯日期格式，补 00:00:00
            try {
                return LocalDate.parse(s, DateTimeFormatter.ISO_LOCAL_DATE).atStartOfDay();
            } catch (DateTimeParseException ignored) {
            }
            try {
                return LocalDate.parse(s, DateTimeFormatter.ofPattern("yyyy/MM/dd")).atStartOfDay();
            } catch (DateTimeParseException ignored) {
            }
            throw new IllegalArgumentException("无法将 '" + s + "' 转换为 LocalDateTime");
        });
    }
}
