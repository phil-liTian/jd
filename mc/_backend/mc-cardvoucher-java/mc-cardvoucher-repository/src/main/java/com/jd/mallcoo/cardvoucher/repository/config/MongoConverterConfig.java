package com.jd.mallcoo.cardvoucher.repository.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.convert.converter.Converter;
import org.springframework.data.mongodb.core.convert.MongoCustomConversions;

import java.time.LocalTime;
import java.util.Arrays;

/**
 * MongoDB 自定义转换器配置
 * 解决 MongoDB 中 C# TimeSpan 格式 (HH:mm:ss) 与 java.time.LocalTime 的转换问题
 */
@Configuration
public class MongoConverterConfig {

    @Bean
    public MongoCustomConversions customConversions() {
        return MongoCustomConversions.create(adapter -> {
            adapter.useSpringDataJavaTimeCodecs();
            adapter.registerConverters(Arrays.asList(
                    new StringToLocalTimeConverter(),
                    new LocalTimeToStringConverter()
            ));
        });
    }

    /**
     * 将 MongoDB 中的 "HH:mm:ss" 或 "d.HH:mm:ss" 格式字符串转换为 java.time.LocalTime
     */
    private static class StringToLocalTimeConverter implements Converter<String, LocalTime> {
        @Override
        public LocalTime convert(String source) {
            if (source == null || source.isEmpty()) {
                return LocalTime.MIDNIGHT;
            }
            // C# TimeSpan 格式: "HH:mm:ss" 或 "d.HH:mm:ss" 或 "HH:mm:ss.fffffff"
            String timePart = source;
            // 检查是否有天数部分 "d.HH:mm:ss"，忽略天数
            int dotIndex = source.indexOf('.');
            if (dotIndex > 0 && dotIndex < source.indexOf(':')) {
                timePart = source.substring(dotIndex + 1);
            }
            // 去掉小数秒部分
            int fracIndex = timePart.lastIndexOf('.');
            if (fracIndex > 0) {
                timePart = timePart.substring(0, fracIndex);
            }
            String[] parts = timePart.split(":");
            int hours = Integer.parseInt(parts[0]);
            int minutes = parts.length > 1 ? Integer.parseInt(parts[1]) : 0;
            int seconds = parts.length > 2 ? Integer.parseInt(parts[2]) : 0;
            return LocalTime.of(hours, minutes, seconds);
        }
    }

    /**
     * 将 java.time.LocalTime 转换为 "HH:mm:ss" 格式字符串写入 MongoDB
     */
    private static class LocalTimeToStringConverter implements Converter<LocalTime, String> {
        @Override
        public String convert(LocalTime source) {
            if (source == null) {
                return "00:00:00";
            }
            return String.format("%02d:%02d:%02d", source.getHour(), source.getMinute(), source.getSecond());
        }
    }
}
