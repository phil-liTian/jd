package com.jd.mallcoo.cardvoucher.common.config;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.core.JsonToken;
import com.fasterxml.jackson.databind.*;
import com.fasterxml.jackson.databind.deser.BeanDeserializerModifier;
import com.fasterxml.jackson.databind.deser.std.DelegatingDeserializer;
import com.fasterxml.jackson.databind.module.SimpleModule;
import com.fasterxml.jackson.databind.type.CollectionType;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.datatype.jsr310.ser.LocalDateTimeSerializer;
import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.autoconfigure.jackson.Jackson2ObjectMapperBuilderCustomizer;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import retrofit2.converter.jackson.JacksonConverterFactory;

import java.io.IOException;
import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.TimeZone;

/**
 * LocalDateTime统一格式转换
 *
 * @author mallcoo
 */
@Configuration
public class DateTimeSerializerConfig {


    private static final String datePattern = "yyyy-MM-dd HH:mm:ss";
    private static final String datePattern1 = "yyyy-MM-dd'T'HH:mm:ss";
    private static final String slashDatePattern = "yyyy/MM/dd HH:mm:ss";

    // 支持的日期格式列表
    private static final DateTimeFormatter[] DATE_FORMATTERS = {
            DateTimeFormatter.ofPattern(datePattern),
            DateTimeFormatter.ofPattern(datePattern1),
            DateTimeFormatter.ofPattern(slashDatePattern),
    };

    // 支持的时间格式列表
    private static final DateTimeFormatter[] TIME_FORMATTERS = {
            DateTimeFormatter.ofPattern("H:mm:ss"),
            DateTimeFormatter.ofPattern("HH:mm:ss"),
            DateTimeFormatter.ofPattern("H:mm"),
            DateTimeFormatter.ofPattern("HH:mm")
    };

//    @Autowired
//    private CustomPropertyNamingStrategy customPropertyNamingStrategy;

    /**
     * 自定义LocalTime反序列化器，支持HH:mm:ss和HH:mm格式的时间字符串
     * 前端传"10:00"或"23:59:59"等时间格式，转为LocalTime
     */
    public static class MultiFormatLocalTimeDeserializer extends JsonDeserializer<LocalTime> {
        @Override
        public LocalTime deserialize(com.fasterxml.jackson.core.JsonParser p, DeserializationContext ctxt) throws IOException {
            String text = p.getValueAsString();
            if (text == null || text.trim().isEmpty()) {
                return null;
            }
            text = text.trim();

            // 尝试使用所有支持的格式进行解析
            for (DateTimeFormatter formatter : TIME_FORMATTERS) {
                try {
                    return LocalTime.parse(text, formatter);
                } catch (DateTimeParseException ignored) {
                }
            }

            throw new IllegalArgumentException("Cannot parse LocalTime: " + text +
                    ". Supported formats: HH:mm:ss, HH:mm");
        }
    }

    /**
     * 自定义LocalDateTime反序列化器，支持多种日期格式
     */
    public static class MultiFormatLocalDateTimeDeserializer extends JsonDeserializer<LocalDateTime> {
        @Override
        public LocalDateTime deserialize(com.fasterxml.jackson.core.JsonParser p, DeserializationContext ctxt) throws IOException {
            String dateStr = p.getValueAsString();

            // 空字符串返回null，避免前端传""导致解析失败
            if (dateStr == null || dateStr.trim().isEmpty()) {
                return null;
            }
            dateStr=dateStr.trim();
            // 纯日期格式(yyyy-MM-dd)自动补零时分秒
            if (dateStr.matches("^\\d{4}-\\d{2}-\\d{2}$")) {
                dateStr = dateStr + "T00:00:00";
            }
            if (dateStr.matches("^\\d{2}:\\d{2}:\\d{2}$")) {
                return TimeUtil.getLocalDateTimeMin();
            }

            // 尝试使用所有支持的格式进行解析
            for (DateTimeFormatter formatter : DATE_FORMATTERS) {
                try {
                    return LocalDateTime.parse(dateStr, formatter);
                } catch (DateTimeParseException e) {
                    // 继续尝试下一个格式
                }
            }

            throw new IllegalArgumentException("Cannot parse date: " + dateStr + ". Supported formats: " +
                    Arrays.toString(DATE_FORMATTERS));
        }
    }

    @Bean
    public JacksonConverterFactory jsonConverterFactory(ObjectMapper retrofitObjectMapper) {
        return JacksonConverterFactory.create(retrofitObjectMapper);
    }

    @Bean
    @Primary
    public ObjectMapper retrofitObjectMapper(MultiFormatLocalDateTimeDeserializer multiFormatDeserializer,
                                             MultiFormatLocalTimeDeserializer localTimeDeserializer) {
        ObjectMapper mapper = new ObjectMapper();

        // 创建并注册自定义的 JavaTimeModule
        com.fasterxml.jackson.datatype.jsr310.JavaTimeModule javaTimeModule =
                new com.fasterxml.jackson.datatype.jsr310.JavaTimeModule();

        // 注册自定义的反序列化器和序列化器
        javaTimeModule.addDeserializer(LocalDateTime.class, multiFormatDeserializer);
        javaTimeModule.addSerializer(LocalDateTime.class, localDateTimeSerializer());
        javaTimeModule.addDeserializer(LocalTime.class, localTimeDeserializer);

        mapper.registerModule(javaTimeModule);
        mapper.registerModule(emptyStringToListModule());
        mapper.setDateFormat(new SimpleDateFormat(datePattern));
        mapper.setTimeZone(TimeZone.getTimeZone("GMT+8"));
        mapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
        mapper.configure(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS, false);
        mapper.configure(MapperFeature.ACCEPT_CASE_INSENSITIVE_PROPERTIES, true);
//        mapper.configure(MapperFeature.USE_ANNOTATIONS, true);
//        mapper.configure(MapperFeature.USE_GETTERS_AS_SETTERS, false);
//        mapper.configure(MapperFeature.USE_STD_BEAN_NAMING, false);
        // 忽略大小写匹配
        mapper.setPropertyNamingStrategy(PropertyNamingStrategies.LOWER_CAMEL_CASE);

        // 忽略未知属性
        mapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);


//        mapper.setPropertyNamingStrategy(customPropertyNamingStrategy);
//
//        JsonUtils.setPropertyNamingStrategy(customPropertyNamingStrategy);

        return mapper;
    }

    @Bean
    public LocalDateTimeSerializer localDateTimeSerializer() {
        return new LocalDateTimeSerializer(DateTimeFormatter.ofPattern(datePattern));
    }

    @Bean
    public MultiFormatLocalDateTimeDeserializer multiFormatLocalDateTimeDeserializer() {
        return new MultiFormatLocalDateTimeDeserializer();
    }

    @Bean
    public MultiFormatLocalTimeDeserializer multiFormatLocalTimeDeserializer() {
        return new MultiFormatLocalTimeDeserializer();
    }

    @Bean
    public Jackson2ObjectMapperBuilderCustomizer jacksonObjectMapperCustomization(MultiFormatLocalDateTimeDeserializer multiFormatDeserializer,
                                                                                  MultiFormatLocalTimeDeserializer localTimeDeserializer) {
        return jacksonObjectMapperBuilder -> {
            jacksonObjectMapperBuilder.timeZone(TimeZone.getTimeZone("GMT+8"))
                    .serializerByType(LocalDateTime.class, localDateTimeSerializer())
                    .deserializerByType(LocalDateTime.class, multiFormatDeserializer)
                    .deserializerByType(LocalTime.class, localTimeDeserializer)
                    .failOnEmptyBeans(false)
                    .featuresToEnable(DeserializationFeature.ACCEPT_SINGLE_VALUE_AS_ARRAY, MapperFeature.ACCEPT_CASE_INSENSITIVE_PROPERTIES)
                    .featuresToDisable(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES,
                            SerializationFeature.WRITE_DATES_AS_TIMESTAMPS)
                    .dateFormat(new SimpleDateFormat(datePattern));
        };
    }

    private SimpleModule emptyStringToListModule() {
        SimpleModule module = new SimpleModule("EmptyStringToListModule");
        module.setDeserializerModifier(new BeanDeserializerModifier() {
            @Override
            public JsonDeserializer<?> modifyCollectionDeserializer(
                    DeserializationConfig config,
                    CollectionType type,
                    BeanDescription beanDesc,
                    JsonDeserializer<?> deserializer) {
                if (List.class.isAssignableFrom(type.getRawClass())) {
                    return new EmptyStringToListDeserializer(deserializer);
                }
                return deserializer;
            }
        });
        return module;
    }

    static class EmptyStringToListDeserializer extends DelegatingDeserializer {
        public EmptyStringToListDeserializer(JsonDeserializer<?> delegate) {
            super(delegate);
        }
        @Override
        protected JsonDeserializer<?> newDelegatingInstance(JsonDeserializer<?> newDelegate) {
            return new EmptyStringToListDeserializer(newDelegate);
        }
        @Override
        public Object deserialize(JsonParser p, DeserializationContext ctxt) throws IOException {
            if (p.currentToken() == JsonToken.VALUE_STRING && p.getText().trim().isEmpty()) {
                return Collections.emptyList();
            }
            return super.deserialize(p, ctxt);
        }
    }
}
