package com.jd.mallcoo.invitelease.service.core.config;

import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.MapperFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import okhttp3.OkHttpClient;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import retrofit2.Retrofit;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.TimeZone;

@Configuration
public class RetrofitConfig {

    private static final String datePattern = "yyyy-MM-dd HH:mm:ss";

    @Bean
    public ObjectMapper retrofitObjectMapper() {
        ObjectMapper objectMapper = new ObjectMapper();
        
        // 配置 JSR310 模块
        JavaTimeModule javaTimeModule = new JavaTimeModule();
        
        // 配置 LocalDateTime 序列化器
        LocalDateTimeSerializer localDateTimeSerializer = new LocalDateTimeSerializer(
                DateTimeFormatter.ofPattern(datePattern)
        );
        javaTimeModule.addSerializer(LocalDateTime.class, localDateTimeSerializer);
        
        // 配置 LocalDateTime 反序列化器
        LocalDateTimeDeserializer localDateTimeDeserializer = new LocalDateTimeDeserializer(
                DateTimeFormatter.ofPattern(datePattern)
        );
        javaTimeModule.addDeserializer(LocalDateTime.class, localDateTimeDeserializer);
        
        // 注册模块
        objectMapper.registerModule(javaTimeModule);
        
        // 其他配置
        objectMapper.setTimeZone(TimeZone.getTimeZone("GMT+8"));
        objectMapper.disable(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS);
        objectMapper.disable(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES);
        objectMapper.enable(MapperFeature.ACCEPT_CASE_INSENSITIVE_PROPERTIES);
        
        return objectMapper;
    }
}