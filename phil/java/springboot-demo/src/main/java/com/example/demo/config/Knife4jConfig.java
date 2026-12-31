package com.example.demo.config;

import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Info;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class Knife4jConfig {

    @Bean
    public OpenAPI openAPI() {
        return new OpenAPI()
                .info(new Info()
                        .title("SpringBoot Demo API")
                        .version("1.0")
                        .description("Spring Boot 学习示例：User CRUD、MyBatis 动态 SQL、MyBatis-Plus、Redis、事务"));
    }
}
