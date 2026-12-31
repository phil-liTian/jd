package com.jd.mallcoo.custom.host.mp.web.config;

import com.alibaba.fastjson.parser.ParserConfig;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.MapperFeature;
import com.fasterxml.jackson.databind.PropertyNamingStrategy;
import org.springframework.boot.autoconfigure.jackson.Jackson2ObjectMapperBuilderCustomizer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 14:42
 * @desc : 文件描述
 */
@Configuration
public class FastjsonConfig {
    @Bean
    public Jackson2ObjectMapperBuilderCustomizer jacksonObjectMapperCustomization() {
        return jacksonObjectMapperBuilder ->
                jacksonObjectMapperBuilder
                        .failOnEmptyBeans(false)
                        .featuresToEnable(DeserializationFeature.ACCEPT_SINGLE_VALUE_AS_ARRAY, MapperFeature.ACCEPT_CASE_INSENSITIVE_PROPERTIES);
    }
}
