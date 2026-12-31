package com.jd.mallcoo.tuan.service.contract.deserializer;

import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;

import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeFormatterBuilder;
import java.time.temporal.ChronoField;

/**
 * 灵活的 LocalDateTime 反序列化器
 * <p>
 * 兼容以下多种时间格式：
 * <ul>
 *     <li>{@code yyyy-MM-dd'T'HH:mm:ss}（无小数秒，如 2026-09-22T14:34:49）</li>
 *     <li>{@code yyyy-MM-dd'T'HH:mm:ss.SSS}（毫秒，如 2026-09-22T14:34:49.783）</li>
 *     <li>{@code yyyy-MM-dd'T'HH:mm:ss.SSSSSSSSS}（纳秒，如 2026-09-22T11:05:39.463158999）</li>
 *     <li>{@code yyyy-MM-dd HH:mm:ss}（空格分隔，系统默认格式）</li>
 * </ul>
 * 通过将小数秒设置为可选且长度 0-9 位，自动适配变长精度，避免 DateTimeParseException。
 */
public class FlexibleLocalDateTimeDeserializer extends JsonDeserializer<LocalDateTime> {

    private static final DateTimeFormatter FORMATTER = new DateTimeFormatterBuilder()
            .appendPattern("yyyy-MM-dd")
            // 兼容 'T' 或空格分隔符
            .optionalStart().appendLiteral('T').optionalEnd()
            .optionalStart().appendLiteral(' ').optionalEnd()
            .appendPattern("HH:mm:ss")
            // 兼容 0-9 位小数秒（毫秒 / 微秒 / 纳秒）
            .optionalStart().appendFraction(ChronoField.NANO_OF_SECOND, 0, 9, true).optionalEnd()
            .toFormatter();

    @Override
    public LocalDateTime deserialize(JsonParser p, DeserializationContext ctxt) throws IOException {
        String text = p.getValueAsString();
        if (text == null || text.trim().isEmpty()) {
            return null;
        }
        return LocalDateTime.parse(text.trim(), FORMATTER);
    }
}