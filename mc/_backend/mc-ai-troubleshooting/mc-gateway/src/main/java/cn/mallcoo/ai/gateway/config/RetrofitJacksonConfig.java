package cn.mallcoo.ai.gateway.config;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import retrofit2.converter.jackson.JacksonConverterFactory;

/**
 * 覆盖 retrofit-spring-boot-starter 默认的 JacksonConverterFactory。
 *
 * <p>starter 的 retrofitJacksonConverterFactory() 硬编码 new ObjectMapper()，仅设了
 * FAIL_ON_UNKNOWN_PROPERTIES=false 与 NON_NULL，未注册 JavaTimeModule，导致 mpuser
 * CMSUserDTO 的 LocalDateTime 字段（Createtime/LastLoginTime 等）反序列化报错：
 * "Java 8 date/time type java.time.LocalDateTime not supported by default"。
 *
 * <p>该方法带 @ConditionalOnMissingBean，本 bean 优先注册后 starter 自动跳过默认实现，
 * 无需开启 spring.main.allow-bean-definition-overriding。
 */
@Configuration
public class RetrofitJacksonConfig {

    @Bean
    public JacksonConverterFactory retrofitJacksonConverterFactory() {
        ObjectMapper mapper = new ObjectMapper();
        mapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
        mapper.setSerializationInclusion(JsonInclude.Include.NON_NULL);
        mapper.registerModule(new JavaTimeModule());
        return JacksonConverterFactory.create(mapper);
    }
}
