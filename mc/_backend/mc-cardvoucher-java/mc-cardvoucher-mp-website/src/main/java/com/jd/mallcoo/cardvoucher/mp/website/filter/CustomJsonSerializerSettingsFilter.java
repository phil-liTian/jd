package com.jd.mallcoo.cardvoucher.mp.website.filter;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.PropertyNamingStrategies;
import com.fasterxml.jackson.databind.SerializationFeature;
import jakarta.servlet.FilterChain;
import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.core.Ordered;
import org.springframework.core.annotation.Order;
import org.springframework.http.MediaType;
import org.springframework.stereotype.Component;
import org.springframework.web.filter.OncePerRequestFilter;
import org.springframework.web.util.ContentCachingResponseWrapper;

import java.io.IOException;

/**
 * 自定义 JSON 序列化过滤器
 * 对应 C# CustomJsonSerializerSettingsAttribute
 * 用于自定义 JSON 序列化设置
 *
 * @author mallcoo
 */
@Component
@Order(Ordered.LOWEST_PRECEDENCE - 10)
public class CustomJsonSerializerSettingsFilter extends OncePerRequestFilter {

    private final ObjectMapper objectMapper;

    public CustomJsonSerializerSettingsFilter() {
        this.objectMapper = new ObjectMapper();
        // 使用默认的命名策略（保持原字段名）
        this.objectMapper.setPropertyNamingStrategy(PropertyNamingStrategies.LOWER_CAMEL_CASE);
        // 禁用日期时间戳格式
        this.objectMapper.disable(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS);
    }

    @Override
    protected void doFilterInternal(HttpServletRequest request, HttpServletResponse response, 
            FilterChain filterChain) throws ServletException, IOException {
        
        // 包装响应以便捕获输出
        ContentCachingResponseWrapper responseWrapper = new ContentCachingResponseWrapper(response);
        
        filterChain.doFilter(request, responseWrapper);
        
        // 如果响应是 JSON 类型，进行自定义序列化处理
        String contentType = responseWrapper.getContentType();
        if (contentType != null && contentType.contains(MediaType.APPLICATION_JSON_VALUE)) {
            byte[] content = responseWrapper.getContentAsByteArray();
            if (content.length > 0) {
                // 可以在此处添加自定义的 JSON 处理逻辑
                // 目前保持原样输出
            }
        }
        
        responseWrapper.copyBodyToResponse();
    }

    public ObjectMapper getObjectMapper() {
        return objectMapper;
    }
}
