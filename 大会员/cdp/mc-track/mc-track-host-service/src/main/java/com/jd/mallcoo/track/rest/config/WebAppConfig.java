package com.jd.mallcoo.track.rest.config;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.track.common.enumConverter.factory.StringCodeToEnumConverterFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.web.embedded.tomcat.TomcatServletWebServerFactory;
import org.springframework.boot.web.servlet.server.ServletWebServerFactory;
import org.springframework.context.MessageSource;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.support.ResourceBundleMessageSource;
import org.springframework.format.FormatterRegistry;
import org.springframework.http.HttpHeaders;
import org.springframework.http.converter.HttpMessageConverter;
import org.springframework.http.converter.json.MappingJackson2HttpMessageConverter;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.CorsRegistry;
import org.springframework.web.servlet.config.annotation.PathMatchConfigurer;
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer;
import org.springframework.web.util.pattern.PathPatternParser;

import java.nio.charset.Charset;
import java.util.List;

/**
 * Web 应用配置类，配置 MVC 相关参数。
 * <p>包括消息转换器、格式化器、路径匹配、CORS、Tomcat 服务器等配置。</p>
 *
 * @author GONGHAIMIN
 * @date 2020/11/12
 */
@Configuration
public class WebAppConfig implements WebMvcConfigurer {
    @Autowired
    private ObjectMapper objectMapper;

    /**
     * 配置消息源，用于国际化支持
     *
     * @return 消息源对象
     */
    @Bean
    public MessageSource messageSource() {
        ResourceBundleMessageSource messageSource = new ResourceBundleMessageSource();
        messageSource.setDefaultEncoding("UTF-8");
        messageSource.setCacheSeconds(3600);
        messageSource.setBasename("language/messages");
        return messageSource;
    }

    @Override
    public void configureMessageConverters(List<HttpMessageConverter<?>> converters) {
        converters.add(mappingJackson2HttpMessageConverter());
    }

    /**
     * 配置 Jackson JSON 消息转换器
     *
     * @return Jackson 消息转换器
     */
    @Bean
    public MappingJackson2HttpMessageConverter mappingJackson2HttpMessageConverter() {
        MappingJackson2HttpMessageConverter converter = new MappingJackson2HttpMessageConverter();
        converter.setObjectMapper(objectMapper);
        converter.setDefaultCharset(Charset.forName("UTF-8"));
        return converter;
    }

    /**
     * 注册格式化转换器工厂
     *
     * @param registry 格式化注册表
     */
    @Override
    public void addFormatters(FormatterRegistry registry) {
        //registry.addConverterFactory(new StringNameToEnumConverterFactory());
        //registry.addConverterFactory(new IntegerCodeToEnumConverterFactory());
        registry.addConverterFactory(new StringCodeToEnumConverterFactory());
    }

    /**
     * 配置路径匹配规则，忽略 URL 大小写
     *
     * @param configurer 路径匹配配置器
     */
    @Override
    public void configurePathMatch(PathMatchConfigurer configurer) {
        PathPatternParser parser = configurer.getPatternParserOrDefault();
        parser.setCaseSensitive(false);
    }

    /**
     * 配置 Tomcat Web 服务器，使 GET 请求兼容特殊字符
     * <p>允许请求路径和查询参数包含特殊字符："<>[\]^`{|}</p>
     *
     * @return Servlet Web 服务器工厂
     */
    @Bean
    public ServletWebServerFactory webServerFactory() {
        TomcatServletWebServerFactory factory = new TomcatServletWebServerFactory();
        factory.addConnectorCustomizers(connector -> connector.setProperty("relaxedPathChars", "\"<>[\\]^`{|}"));
        factory.addConnectorCustomizers(connector -> connector.setProperty("relaxedQueryChars",  "\"<>[\\]^`{|}"));
        return factory;
    }
}