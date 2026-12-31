package cn.mallcoo.ai.tools.util;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;

/**
 * 业务时区（北京时间）下的时间解析与格式化，供插件及标准日志工具统一使用。
 */
public final class BeijingTimeFormat {

    /** 业务时区：外部接口与运营描述均按北京时间理解 */
    public static final ZoneId ZONE = ZoneId.of("Asia/Shanghai");

    private static final DateTimeFormatter DISPLAY =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss").withZone(ZONE);

    private static final DateTimeFormatter LOCAL_DATE_TIME =
            DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** 请求体中常见的时间字段名（大小写不敏感） */
    private static final Set<String> TIME_FIELD_KEYS = Set.of(
            "starttime", "endtime", "timestart", "timeend",
            "createtimestart", "createtimeend"
    );

    private BeijingTimeFormat() {
    }

    /** Instant → yyyy-MM-dd HH:mm:ss（北京时间） */
    public static String format(Instant instant) {
        return instant == null ? "" : DISPLAY.format(instant);
    }

    /**
     * 递归规范化 Map 中已知时间字段为北京时间字符串。
     * LLM 经 sourceParams 传入完整请求体时，StartTime/EndTime 可能为 ISO 串或 LocalDateTime。
     */
    public static Map<String, Object> normalizeMap(Map<String, Object> source) {
        Map<String, Object> result = new LinkedHashMap<>();
        if (source == null) return result;
        for (Map.Entry<String, Object> e : source.entrySet()) {
            String key = e.getKey();
            Object val = e.getValue();
            if (isTimeField(key)) {
                result.put(key, formatParamValue(val));
            } else if (val instanceof Map<?, ?> nested) {
                @SuppressWarnings("unchecked")
                Map<String, Object> nestedMap = (Map<String, Object>) nested;
                result.put(key, normalizeMap(nestedMap));
            } else {
                result.put(key, val);
            }
        }
        return result;
    }

    /**
     * 插件 JSON 请求体字段：时间类型/时间串格式化为北京时间，其余类型原样保留。
     */
    public static Object formatParamObject(Object value) {
        if (value == null) return "";
        if (value instanceof Map<?, ?> map) {
            @SuppressWarnings("unchecked")
            Map<String, Object> nested = (Map<String, Object>) map;
            return normalizeMap(nested);
        }
        return formatParamValue(value);
    }

    /**
     * 模板 / 表单插值：Instant、LocalDateTime 或可识别时间串统一格式化为北京时间；
     * 非时间值原样 {@link String#valueOf(Object)} 返回。
     */
    public static String formatParamValue(Object value) {
        if (value == null) return "";
        Instant instant = toInstant(value);
        if (instant != null) return format(instant);
        String text = String.valueOf(value).trim();
        if (text.isEmpty()) return "";
        Instant parsed = tryParse(text);
        return parsed != null ? format(parsed) : text;
    }

    static boolean isTimeField(String key) {
        return key != null && TIME_FIELD_KEYS.contains(key.toLowerCase());
    }

    /** 将常见时间类型转为 Instant；无法识别时返回 null */
    private static Instant toInstant(Object value) {
        if (value instanceof Instant instant) return instant;
        if (value instanceof LocalDateTime ldt) return ldt.atZone(ZONE).toInstant();
        if (value instanceof ZonedDateTime zdt) return zdt.toInstant();
        if (value instanceof OffsetDateTime odt) return odt.toInstant();
        if (value instanceof java.util.Date date) return date.toInstant();
        return null;
    }

    /**
     * 解析时间串为 Instant；失败返回 null。
     * 支持：ISO-8601 Instant、yyyy-MM-dd HH:mm:ss（按北京时间）、ISO_LOCAL_DATE_TIME（按北京时间）。
     */
    public static Instant tryParse(String value) {
        if (value == null || value.isBlank()) return null;
        String v = value.trim();
        try {
            return Instant.parse(v);
        } catch (DateTimeParseException ignored) {
            // fall through
        }
        try {
            return OffsetDateTime.parse(v).toInstant();
        } catch (DateTimeParseException ignored) {
            // fall through
        }
        try {
            return LocalDateTime.parse(v, LOCAL_DATE_TIME).atZone(ZONE).toInstant();
        } catch (DateTimeParseException ignored) {
            // fall through
        }
        try {
            return LocalDateTime.parse(v, DateTimeFormatter.ISO_LOCAL_DATE_TIME).atZone(ZONE).toInstant();
        } catch (DateTimeParseException e) {
            return null;
        }
    }
}
