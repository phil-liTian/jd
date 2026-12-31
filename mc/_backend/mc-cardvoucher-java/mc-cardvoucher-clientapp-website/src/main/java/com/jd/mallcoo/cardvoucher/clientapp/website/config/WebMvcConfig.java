//package com.jd.mallcoo.cardvoucher.clientapp.website.config;
//
//import com.fasterxml.jackson.databind.DeserializationFeature;
//import com.fasterxml.jackson.databind.ObjectMapper;
//import com.fasterxml.jackson.databind.SerializationFeature;
//import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
//import org.springframework.context.annotation.Bean;
//import org.springframework.context.annotation.Configuration;
//import org.springframework.context.annotation.Primary;
//import org.springframework.http.converter.HttpMessageConverter;
//import org.springframework.http.converter.json.MappingJackson2HttpMessageConverter;
//import org.springframework.web.servlet.config.annotation.CorsRegistry;
//import org.springframework.web.servlet.config.annotation.ResourceHandlerRegistry;
//import org.springframework.web.servlet.config.annotation.ViewControllerRegistry;
//import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;
//
//import java.text.SimpleDateFormat;
//import java.util.List;
//import java.util.TimeZone;
//
///**
// * Web MVC 配置
// * 对应C#: Program.cs 中的 MVC 配置
// *
// * @author mallcoo
// */
//@Configuration
//public class WebMvcConfig implements WebMvcConfigurer {
//
//    /**
//     * 配置JSON序列化
//     * 对应C#: AddNewtonsoftJson 配置
//     */
//    @Bean
//    @Primary
//    public ObjectMapper objectMapper() {
//        ObjectMapper mapper = new ObjectMapper();
//
//        // 注册Java 8日期时间模块
//        mapper.registerModule(new JavaTimeModule());
//
//        // 禁用将日期写入为时间戳
//        mapper.disable(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS);
//
//        // 设置日期格式
//        mapper.setDateFormat(new SimpleDateFormat("yyyy/MM/dd HH:mm:ss"));
//
//        // 设置时区
//        mapper.setTimeZone(TimeZone.getTimeZone("Asia/Shanghai"));
//
//        // 允许空对象序列化
//        mapper.disable(SerializationFeature.FAIL_ON_EMPTY_BEANS);
//
//        // 允许未知字段
//        mapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
//
//        // 包含空值
//        mapper.setSerializationInclusion(com.fasterxml.jackson.annotation.JsonInclude.Include.ALWAYS);
//
//        return mapper;
//    }
//
//    /**
//     * 配置消息转换器
//     */
//    @Override
//    public void configureMessageConverters(List<HttpMessageConverter<?>> converters) {
//        MappingJackson2HttpMessageConverter converter = new MappingJackson2HttpMessageConverter();
//        converter.setObjectMapper(objectMapper());
//        converters.add(0, converter);
//    }
//
//    /**
//     * 配置CORS
//     * 对应C#: options.EnableCors = true
//     */
//    @Override
//    public void addCorsMappings(CorsRegistry registry) {
//        registry.addMapping("/**")
//                .allowedOrigins("*")
//                .allowedMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
//                .allowedHeaders("*")
//                .allowCredentials(false)
//                .maxAge(3600);
//    }
//
//    /**
//     * 配置静态资源处理
//     */
//    @Override
//    public void addResourceHandlers(ResourceHandlerRegistry registry) {
//        registry.addResourceHandler("/static/**")
//                .addResourceLocations("classpath:/static/");
//    }
//
//    /**
//     * 配置视图控制器
//     */
//    @Override
//    public void addViewControllers(ViewControllerRegistry registry) {
//        // 默认路由配置
//        // 对应C#: pattern: "{mid}/{controller}/{action}", defaults: controller = "MyCoupon", action = "Index"
//        registry.addRedirectViewController("/", "/index.html");
//    }
//}
