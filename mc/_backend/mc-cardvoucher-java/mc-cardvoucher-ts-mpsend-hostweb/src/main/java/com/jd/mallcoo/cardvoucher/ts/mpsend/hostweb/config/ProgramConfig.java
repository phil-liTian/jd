//package com.jd.mallcoo.cardvoucher.ts.mpsend.hostweb.config;
//
//import com.fasterxml.jackson.annotation.JsonInclude;
//import com.fasterxml.jackson.databind.ObjectMapper;
//import com.fasterxml.jackson.databind.PropertyNamingStrategies;
//import org.springframework.context.annotation.Bean;
//import org.springframework.context.annotation.Configuration;
//import org.springframework.context.annotation.Primary;
//import org.springframework.http.converter.json.Jackson2ObjectMapperBuilder;
//
///**
// * Program.cs 等效Spring Boot配置
// *
// * 对应C# Program.cs中的配置：
// * 1. Newtonsoft.Json配置 → Jackson配置
// * 2. ConfigureApiBehaviorOptions → 通过application.properties配置
// * 3. AddEndpointsApiExplorer → 已默认启用
// * 4. AddSwaggerGen → 通过SwaggerConfig类配置
// * 5. AddStagingService → 通过Staging模块配置
// * 6. AddRepositoryContainer → MongoDB配置
// * 7. GlobalService.Init() → GlobalService类@PostConstruct
// * 8. UseMallcooMvcHandler → 过滤器配置
// */
//@Configuration
//public class ProgramConfig {
//
//    /**
//     * 配置Jackson ObjectMapper
//     * 对应C#代码：
//     * .AddNewtonsoftJson(options => {
//     *     options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
//     *     options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
//     *     options.SerializerSettings.ContractResolver = new DefaultContractResolver();
//     *     options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
//     * });
//     */
//    @Bean
//    @Primary
//    public ObjectMapper objectMapper() {
//        return Jackson2ObjectMapperBuilder.json()
//            // 忽略null值
//            .serializationInclusion(JsonInclude.Include.NON_NULL)
//            // 使用默认属性命名策略（保持原始字段名）
//            .propertyNamingStrategy(PropertyNamingStrategies.UPPER_CAMEL_CASE)
//            .build();
//    }
//}
