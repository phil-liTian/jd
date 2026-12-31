package com.jd.mallcoo.common.config;

import com.fasterxml.jackson.databind.ObjectMapper;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import retrofit2.converter.jackson.JacksonConverterFactory;

/**
 * Retrofit 全局 Jackson 转换器配置。
 *
 * <p>lianjiatech retrofit-spring-boot-starter 默认通过反射 {@code new JacksonConverterFactory()}
 * 创建转换器，其内部 {@code new ObjectMapper()} 未注册 JSR310 模块，
 * 导致 {@code java.time.LocalDateTime} 等Java 8日期时间类型反序列化失败。
 *
 * <p>此处注入一个复用Spring容器 {@link ObjectMapper}（已由 {@link DateTimeSerializerConfig}
 * 注册 JavaTimeModule + 统一日期格式 {@code yyyy-MM-dd HH:mm:ss}）的 {@link JacksonConverterFactory} Bean，
 * starter 的 {@code getBeanOrNew} 会优先从容器获取，避免反射创建。
 *
 * @author mallcoo
 */
@Configuration
public class RetrofitJacksonConfig {

    @Bean
    public JacksonConverterFactory jacksonConverterFactory(ObjectMapper objectMapper) {
        return JacksonConverterFactory.create(objectMapper);
    }
}
