package com.jd.mallcoo.invitelease.common.utils;

import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;
import com.fasterxml.jackson.databind.exc.InvalidFormatException;

import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.Arrays;
import java.util.List;

/**
 * 多格式LocalDateTime反序列化器
 * 支持多种日期时间格式，包括ISO 8601格式和传统格式
 *
 * @author mallcoo
 */
public class MultiFormatLocalDateTimeDeserializer extends JsonDeserializer<LocalDateTime> {
    
    private static final List<DateTimeFormatter> FORMATTERS = Arrays.asList(
            // ISO 8601格式（带T和时区偏移）
            DateTimeFormatter.ISO_OFFSET_DATE_TIME,
            DateTimeFormatter.ISO_LOCAL_DATE_TIME,
            // 传统格式
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"),
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm"),
            DateTimeFormatter.ofPattern("yyyy-MM-dd")
    );

    @Override
    public LocalDateTime deserialize(JsonParser p, DeserializationContext ctxt) throws IOException {
        String dateStr = p.getValueAsString();
        if (dateStr == null || dateStr.trim().isEmpty()) {
            return null;
        }

        // 尝试使用多种格式解析日期时间
        for (DateTimeFormatter formatter : FORMATTERS) {
            try {
                // 对于ISO_OFFSET_DATE_TIME，需要先解析为OffsetDateTime再转换为LocalDateTime
                if (formatter == DateTimeFormatter.ISO_OFFSET_DATE_TIME) {
                    return LocalDateTime.from(java.time.OffsetDateTime.parse(dateStr, formatter));
                } else {
                    return LocalDateTime.parse(dateStr, formatter);
                }
            } catch (DateTimeParseException e) {
                // 继续尝试下一种格式
                continue;
            }
        }

        // 如果所有格式都无法解析，抛出异常
        throw new InvalidFormatException(p, "无法解析日期时间字符串: " + dateStr + 
                "。支持的格式包括: ISO 8601格式(如2026-01-16T18:13:37+08:00)和传统格式(如2026-01-16 18:13:37)", dateStr, LocalDateTime.class);
    }
}