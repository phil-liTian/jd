package com.phil.learning.day12;

import com.github.pagehelper.PageInterceptor;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import java.util.Properties;

@Configuration
public class PaginationConfiguration {
    /** MyBatis starter 自动把 Interceptor Bean 加入 SqlSessionFactory。 */
    @Bean public PageInterceptor pageInterceptor() {
        PageInterceptor interceptor = new PageInterceptor();
        Properties properties = new Properties();
        properties.setProperty("helperDialect", "h2");
        interceptor.setProperties(properties);
        return interceptor;
    }
}
