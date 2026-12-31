package com.jd.mallcoo.tuan.host.mp.config;

import com.github.xiaoymin.knife4j.spring.annotations.EnableKnife4j;
import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Info;
import org.springdoc.core.models.GroupedOpenApi;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Profile;

@Configuration
@EnableKnife4j
@Profile({"dev", "test", "product"})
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
                .packagesToScan("com.jd.mallcoo.tuan.host.mp.controller")
                .build();
    }
}
