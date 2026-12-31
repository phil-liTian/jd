package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.config;

import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Info;
import org.springdoc.core.models.GroupedOpenApi;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Profile;


@Configuration
@Profile({"dev"})
public class SwaggerConfig {
    /**
     * 自定义API文档信息
     */
    @Bean
    public OpenAPI customOpenAPI() {
        return new OpenAPI()
                .info(new Info()
                        .title("后台API")
                        .version("1.0")
                        .description("后台API"));
    }

    /**
     * 配置API分组
     */
    @Bean
    public GroupedOpenApi defaultGroupedOpenApi() {
        return GroupedOpenApi.builder()
                .group("default")
                .pathsToMatch("/**")
                .packagesToScan("com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.controller")
                .build();
    }
}
