package com.jd.mallcoo.cardvoucher.common.utils;

import com.fasterxml.jackson.core.JacksonException;
import com.fasterxml.jackson.core.JsonParser;
import com.fasterxml.jackson.databind.DeserializationContext;
import com.fasterxml.jackson.databind.JsonDeserializer;
import io.micrometer.common.util.StringUtils;

import java.io.IOException;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeFormatterBuilder;
import java.time.temporal.ChronoField;
import java.time.temporal.TemporalAccessor;

/**
 * @author gelian
 * @date 2022/7/21
 */
public class EsDateSerializer extends JsonDeserializer<LocalDateTime> {

    /**
     * 创建时间、修改时间等字段
     */
    private final DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSS'Z'");
    /**
     * 启用时间、过期时间等字段
     */
    private final DateTimeFormatter formatter2 = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss'Z'");
    /**
     * 所有时间字段（新的同步方式，非mongo2es）
     */
    private final DateTimeFormatter formatter3 = DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSS");

    // 主格式：兼容带时区偏移（+08:01）和Z标记的混合格式
    private static final DateTimeFormatter HYBRID_FORMATTER = new DateTimeFormatterBuilder()
            .appendPattern("yyyy-MM-dd'T'HH:mm:ss")
            .optionalStart().appendFraction(ChronoField.NANO_OF_SECOND, 0, 9, true).optionalEnd()
            .appendPattern("[XXX][X][Z]") // 同时匹配时区偏移和Z标记
            .toFormatter();

    // 备用格式：无时区的本地时间
    private static final DateTimeFormatter LOCAL_FORMATTER = new DateTimeFormatterBuilder()
            .appendPattern("yyyy-MM-dd'T'HH:mm:ss")
            .optionalStart().appendFraction(ChronoField.NANO_OF_SECOND, 0, 9, true).optionalEnd()
            .toFormatter();

    /**
     * 时间格式分割值：.
     */
    private final String formatterSplit = ".";

    /**
     * 时间格式分隔符：Z
     */
    private final String formatterSplitZ = "Z";

    @Override
    public LocalDateTime deserialize(JsonParser p, DeserializationContext ctxt) throws IOException, JacksonException {
        if (StringUtils.isBlank(p.getText())) {
            return null;
        }

        //兼容mongo2es的时区和kafka connect的时区
        LocalDateTime dateTime = getDateTime(p);
        if(p.getText().contains(formatterSplitZ)){
            return dateTime.toInstant(ZoneOffset.UTC).atZone(ZoneId.of("GMT+8")).toLocalDateTime();
        }

        return dateTime;
    }

    /**
     * 将指定值转换为localDateTime
     *
     * @param p
     * @return
     * @throws IOException
     */
    private LocalDateTime getDateTime(JsonParser p) throws IOException {
        LocalDateTime parse = null;
        String dateTimeStr = p.getText();
        try {
            // 第一步：尝试解析混合格式（含时区或Z）
            TemporalAccessor temporal = tryParseWithHybridFormat(dateTimeStr);

            if (temporal != null) {
                // 将带时区的时间转换为系统默认时区的LocalDateTime
                return convertToLocalDateTime(temporal);
            }


        } catch (DateTimeException e) {
            throw new IOException("Failed to parse date: " + dateTimeStr, e);
        }
        if (dateTimeStr.contains(formatterSplit)) {
            if(!dateTimeStr.contains(formatterSplitZ)){
                dateTimeStr = dateTimeStr + "Z";
            }
            //2023-06-08T00:00:000Z 会报错：Parse String to Object error : Text '2023-06-08T00:00:00Z' could not be parsed at index 19 (through reference chain: com.jd.mallcoo.localize.cardvoucher.pojo.info.CardVoucherInfo["EnableTime"])
            //所以此处防止000Z报错，将毫秒改为大于0
            dateTimeStr = dateTimeStr.replace("0Z","1Z");

            //加 Instant.parse(p.getText()).toString() 是因为 SSS数量不一样，分别有S、SS、SSS，所以此处做格式化
            parse = LocalDateTime.parse(Instant.parse(dateTimeStr).toString(), formatter);
        } else {
            parse = LocalDateTime.parse(dateTimeStr, formatter2);
        }

        return parse;
    }

    private TemporalAccessor tryParseWithHybridFormat(String dateStr) {
        try {
            // 预处理：将 "Z" 转换为 "+00:00" 避免冲突
            String normalized = dateStr.replace("Z", "+00:00");
            return HYBRID_FORMATTER.parseBest(normalized, ZonedDateTime::from, OffsetDateTime::from);
        } catch (DateTimeException e) {
            return null;
        }
    }

    private LocalDateTime convertToLocalDateTime(TemporalAccessor temporal) {
        if (temporal instanceof ZonedDateTime) {
            return ((ZonedDateTime) temporal).withZoneSameInstant(ZoneId.systemDefault()).toLocalDateTime();
        } else if (temporal instanceof OffsetDateTime) {
            return ((OffsetDateTime) temporal).atZoneSameInstant(ZoneId.systemDefault()).toLocalDateTime();
        }
        throw new IllegalArgumentException("Unsupported temporal type: " + temporal.getClass());
    }

}
