package com.jd.mallcoo.cardvoucher.common.deserializer;

import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;
import com.fasterxml.jackson.databind.JsonMappingException;

import java.io.IOException;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.Arrays;
import java.util.List;

/**
 * 多格式LocalDateTime反序列化器
 * 支持多种时间格式，包括ISO 8601格式
 *
 * <p>支持的日期格式：</p>
 * <ul>
 *   <li>ISO 8601 with timezone: 2026-02-26T17:30:08.1127788+08:00</li>
 *   <li>ISO 8601 without timezone: 2026-02-26T17:30:08.1127788</li>
 *   <li>标准格式: 2026-02-26 17:30:08</li>
 *   <li>其他格式: yyyy/MM/dd HH:mm:ss, yyyy-MM-dd'T'HH:mm:ss 等</li>
 * </ul>
 *
 * <p>使用方式：</p>
 * <pre>
 * &#064;JsonProperty("CreateTime")
 * &#064;Schema(description = "创建时间")
 * &#064;JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
 * private LocalDateTime createTime;
 * </pre>
 *
 * <p>注意事项：</p>
 * <ul>
 *   <li>所有 DTO 中的 LocalDateTime 类型字段都必须添加此注解</li>
 *   <li>此反序列化器会自动处理多种日期格式，无需手动配置</li>
 *   <li>支持带时区和不带时区的 ISO 8601 格式</li>
 * </ul>
 *
 * @author mallcoo
 * @since 2026-02-28
 */
public class MultiFormatLocalDateTimeDeserializer extends JsonDeserializer<LocalDateTime> {

    /**
     * 支持的日期时间格式列表
     */
    private static final List<DateTimeFormatter> FORMATTERS = Arrays.asList(
        DateTimeFormatter.ISO_OFFSET_DATE_TIME,  // ISO 8601 with timezone: 2026-02-26T17:30:08.1127788+08:00
        DateTimeFormatter.ISO_LOCAL_DATE_TIME,    // ISO 8601 without timezone: 2026-02-26T17:30:08.1127788
        DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss"),  // 标准格式: 2026/02/26 17:30:08
        DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"),  // 标准格式: 2026-02-26 17:30:08
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss"),  // ISO without milliseconds: 2026-02-26T17:30:08
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.S"),  // ISO with 1 digit ms: 2026-02-26T17:30:08.1
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SS"),  // ISO with 2 digits ms: 2026-02-26T17:30:08.11
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSS"),  // ISO with 3 digits ms: 2026-02-26T17:30:08.111
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSS"),  // ISO with 4 digits ms
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSSS"),  // ISO with 5 digits ms
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSSSS"),  // ISO with 6 digits ms
        DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSSSSS")  // ISO with 7 digits ms
    );

    @Override
    public LocalDateTime deserialize(JsonParser parser, DeserializationContext context) throws IOException {
        String dateStr = parser.getText().trim();

        if (dateStr == null || dateStr.isEmpty()) {
            return null;
        }

        // 纯日期格式(yyyy-MM-dd)自动补零时分秒
        if (dateStr.matches("^\\d{4}-\\d{2}-\\d{2}$")) {
            dateStr = dateStr + "T00:00:00";
        }

        // 首先尝试用各种DateTimeFormatter解析
        for (DateTimeFormatter formatter : FORMATTERS) {
            try {
                return LocalDateTime.parse(dateStr, formatter);
            } catch (DateTimeParseException e) {
                // 继续尝试下一个格式
            }
        }

        // 尝试处理带时区的ISO 8601格式（ZonedDateTime）
        try {
            ZonedDateTime zonedDateTime = ZonedDateTime.parse(dateStr);
            return zonedDateTime.withZoneSameInstant(ZoneId.systemDefault()).toLocalDateTime();
        } catch (DateTimeParseException e) {
            // 忽略，继续其他尝试
        }

        // 如果所有格式都失败，抛出异常
        throw JsonMappingException.from(parser,
            "无法解析日期时间字符串: '" + dateStr + "'。支持的格式包括: ISO 8601、yyyy-MM-dd HH:mm:ss等");
    }
}
