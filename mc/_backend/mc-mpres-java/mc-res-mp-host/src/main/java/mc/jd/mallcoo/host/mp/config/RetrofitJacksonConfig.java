package mc.jd.mallcoo.host.mp.config;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import retrofit2.converter.jackson.JacksonConverterFactory;

@Configuration
public class RetrofitJacksonConfig {

    /**
     * 覆盖 retrofit-spring-boot-starter 默认工厂，避免鉴权接口反序列化 LocalDateTime 失败。
     */
    @Bean
    public JacksonConverterFactory retrofitJacksonConverterFactory(ObjectMapper objectMapper) {
        ObjectMapper retrofitMapper = objectMapper.copy();
        retrofitMapper.registerModule(new JavaTimeModule());
        return JacksonConverterFactory.create(retrofitMapper);
    }
}
