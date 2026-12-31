package com.phil.learning.day11;

import org.springframework.context.annotation.Configuration;
import org.springframework.web.servlet.config.annotation.*;
import io.swagger.v3.oas.models.*;
import io.swagger.v3.oas.models.info.Info;
import io.swagger.v3.oas.models.security.*;
import org.springframework.context.annotation.Bean;

@Configuration
public class WebConfiguration implements WebMvcConfigurer {
    private final LoginInterceptor login;
    public WebConfiguration(LoginInterceptor login) { this.login = login; }
    @Override public void addInterceptors(InterceptorRegistry registry) {
        registry.addInterceptor(login).addPathPatterns("/api/**").excludePathPatterns("/api/learning/config");
    }
    @Bean public OpenAPI openApi() {
        return new OpenAPI().info(new Info().title("第二周 Spring 学习 API").version("1.0"))
                .components(new Components().addSecuritySchemes("learningToken",
                        new SecurityScheme().type(SecurityScheme.Type.HTTP).scheme("bearer")))
                .addSecurityItem(new SecurityRequirement().addList("learningToken"));
    }
}
