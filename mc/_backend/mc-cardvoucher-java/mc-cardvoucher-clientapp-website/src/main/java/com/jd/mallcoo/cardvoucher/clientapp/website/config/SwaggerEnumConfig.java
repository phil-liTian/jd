package com.jd.mallcoo.cardvoucher.clientapp.website.config;

import io.swagger.v3.oas.models.media.Schema;
import lombok.extern.slf4j.Slf4j;
import org.springdoc.core.customizers.OpenApiCustomizer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.stream.Collectors;

/**
 * Swagger/OpenAPI 枚举描述配置
 * 设置枚举的描述信息，使API文档中显示枚举值的详细说明
 *
 * @author mallcoo
 */
@Slf4j
@Configuration
public class SwaggerEnumConfig {

    /**
     * 自定义 OpenAPI，添加枚举描述
     */
    @Bean
    public OpenApiCustomizer enumOpenApiCustomizer() {
        return openApi -> {
            openApi.getComponents().getSchemas().forEach((name, schema) -> {
                if (schema.getEnum() != null && !schema.getEnum().isEmpty()) {
                    // 为枚举类型添加描述
                    enhanceEnumSchema(schema);
                }
            });
        };
    }

    /**
     * 增强枚举类型的Schema描述
     *
     * @param schema 枚举类型的Schema
     */
    private void enhanceEnumSchema(Schema<?> schema) {
        try {
            // 获取枚举值列表
            var enumValues = schema.getEnum();
            if (enumValues == null || enumValues.isEmpty()) {
                return;
            }

            // 构建枚举描述
            StringBuilder description = new StringBuilder();
            if (schema.getDescription() != null) {
                description.append(schema.getDescription()).append("\n\n");
            }

            description.append("**枚举值说明：**\n");
            
            for (Object enumValue : enumValues) {
                if (enumValue != null) {
                    String valueStr = enumValue.toString();
                    description.append("- `").append(valueStr).append("`");
                    
                    // 尝试获取枚举的描述信息
                    String enumDesc = getEnumDescription(schema.getType(), valueStr);
                    if (enumDesc != null && !enumDesc.isEmpty()) {
                        description.append("：").append(enumDesc);
                    }
                    description.append("\n");
                }
            }

            schema.setDescription(description.toString());
        } catch (Exception e) {
            log.warn("Failed to enhance enum schema: {}", e.getMessage());
        }
    }

    /**
     * 获取枚举值的描述
     * 尝试从枚举类中获取 @Schema 注解的描述信息
     *
     * @param enumClass 枚举类
     * @param enumName 枚举值名称
     * @return 描述信息
     */
    private String getEnumDescription(String enumClass, String enumName) {
        try {
            Class<?> clazz = Class.forName(enumClass);
            if (!clazz.isEnum()) {
                return null;
            }

            // 尝试获取枚举常量的字段
            Field field = clazz.getField(enumName);
            io.swagger.v3.oas.annotations.media.Schema schemaAnnotation = 
                field.getAnnotation(io.swagger.v3.oas.annotations.media.Schema.class);
            
            if (schemaAnnotation != null) {
                return schemaAnnotation.description();
            }
        } catch (Exception e) {
            // 忽略异常，返回null
        }
        return null;
    }

    /**
     * 构建枚举描述字符串
     * 格式：value = name，description
     *
     * @param enumClass 枚举类
     * @return 枚举描述字符串
     */
    public static String buildEnumDescription(Class<?> enumClass) {
        if (!enumClass.isEnum()) {
            return "";
        }

        Object[] enumConstants = enumClass.getEnumConstants();
        if (enumConstants == null || enumConstants.length == 0) {
            return "";
        }

        return Arrays.stream(enumConstants)
            .map(e -> {
                String name = ((Enum<?>) e).name();
                int ordinal = ((Enum<?>) e).ordinal();
                
                // 尝试获取 @Schema 注解
                String desc = "";
                try {
                    Field field = enumClass.getField(name);
                    io.swagger.v3.oas.annotations.media.Schema schemaAnnotation = 
                        field.getAnnotation(io.swagger.v3.oas.annotations.media.Schema.class);
                    if (schemaAnnotation != null) {
                        desc = schemaAnnotation.description();
                    }
                } catch (Exception ignored) {
                }

                if (desc.isEmpty()) {
                    return String.format("%d = %s", ordinal, name);
                } else {
                    return String.format("%d = %s，%s", ordinal, name, desc);
                }
            })
            .collect(Collectors.joining("\n"));
    }
}
