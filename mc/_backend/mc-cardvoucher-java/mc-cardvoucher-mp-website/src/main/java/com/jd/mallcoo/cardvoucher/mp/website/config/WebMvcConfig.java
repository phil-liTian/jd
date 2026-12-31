package com.jd.mallcoo.cardvoucher.mp.website.config;

import org.springframework.context.annotation.Configuration;
import org.springframework.format.FormatterRegistry;
import org.springframework.web.method.support.HandlerMethodArgumentResolver;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;

import java.time.LocalTime;
import java.util.List;

@Configuration
public class WebMvcConfig implements WebMvcConfigurer {

    @Override
    public void addArgumentResolvers(List<HandlerMethodArgumentResolver> resolvers) {
        resolvers.add(new ModelAttributeResolver(false));
        resolvers.add(new ModelAttributeResolver(true));
    }

    @Override
    public void addFormatters(FormatterRegistry registry) {
        // String -> LocalTime：支持 "HH:mm:ss" 和 "HH:mm" 格式，空串返回 null
        registry.addConverter(String.class, LocalTime.class, source -> {
            if (source == null || source.isBlank()) {
                return null;
            }
            String[] parts = source.split(":");
            try {
                int hours = Integer.parseInt(parts[0]);
                int minutes = parts.length > 1 ? Integer.parseInt(parts[1]) : 0;
                int seconds = parts.length > 2 ? Integer.parseInt(parts[2]) : 0;
                return LocalTime.of(hours, minutes, seconds);
            } catch (NumberFormatException e) {
                throw new IllegalArgumentException("无法将时间字符串转换为 LocalTime: " + source, e);
            }
        });

        // String -> Long：空串返回 0，避免 long 字段绑定空字符串时报错
        registry.addConverter(String.class, Long.class, source -> {
            if (source == null || source.isBlank()) {
                return 0L;
            }
            try {
                return Long.parseLong(source.trim());
            } catch (NumberFormatException e) {
                throw new IllegalArgumentException("无法将字符串转换为 Long: " + source, e);
            }
        });
    }
}
