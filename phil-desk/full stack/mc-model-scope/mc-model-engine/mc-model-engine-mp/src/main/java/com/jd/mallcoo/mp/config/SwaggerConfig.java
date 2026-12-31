package com.jd.mallcoo.mp.config;

import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Info;
import org.springdoc.core.models.GroupedOpenApi;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Profile;

/**
 * Swagger / OpenAPI 文档配置（基于 springdoc-openapi + knife4j）。
 * <p>
 * 仅在 dev profile 下生效，访问入口：
 * <ul>
 *   <li>knife4j UI：{@code http://host:port/doc.html}</li>
 *   <li>原生 swagger-ui：{@code http://host:port/swagger-ui/index.html}</li>
 *   <li>OpenAPI JSON：{@code http://host:port/v3/api-docs}</li>
 * </ul>
 *
 * @author mallcoo
 */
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
                .packagesToScan("com.jd.mallcoo.mp.controller")
                .build();
    }
}
