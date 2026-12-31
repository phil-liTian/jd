package com.jd.mallcoo.mp.host.mp.util;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.DateTimeException;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.time.format.ResolverStyle;

/**
 * 商户 Excel 卡优惠结束时间解析：兼容 .NET 的 OA 日期序列号与常见日期文本。
 */
public final class ShopPromotionDateParser {

    private static final long MILLIS_PER_DAY = 86_400_000L;
    private static final BigDecimal OA_MIN = new BigDecimal("-657435");
    private static final BigDecimal OA_MAX = new BigDecimal("2958466");
    private static final LocalDateTime OA_EPOCH = LocalDateTime.of(1899, 12, 30, 0, 0);
    private static final DateTimeFormatter[] DATE_TIME_FORMATS = {
            strictFormatter("uuuu/M/d H:m:s"),
            strictFormatter("uuuu/M/d H:m"),
            strictFormatter("uuuu-M-d H:m:s"),
            strictFormatter("uuuu-M-d H:m")
    };
    private static final DateTimeFormatter[] DATE_FORMATS = {
            strictFormatter("uuuu/M/d"),
            strictFormatter("uuuu-M-d")
    };

    private ShopPromotionDateParser() {
    }

    public static LocalDateTime parse(String value) {
        if (value == null || value.trim().isEmpty()) {
            return null;
        }
        String text = value.trim();
        try {
            // 与 DateTime.FromOADate 一致：以 1899-12-30 为基准，保留小数部分的时间。
            BigDecimal days = new BigDecimal(text);
            if (days.compareTo(OA_MIN) <= 0 || days.compareTo(OA_MAX) >= 0) {
                throw new IllegalArgumentException("无效的 Excel 日期序列号: " + text);
            }
            long millis = days.multiply(BigDecimal.valueOf(MILLIS_PER_DAY))
                    .setScale(0, RoundingMode.HALF_UP).longValueExact();
            if (millis < 0) {
                millis -= (millis % MILLIS_PER_DAY) * 2;
            }
            return OA_EPOCH.plusDays(millis / MILLIS_PER_DAY)
                    .plusNanos((millis % MILLIS_PER_DAY) * 1_000_000L);
        } catch (NumberFormatException e) {
            // 非数字：尝试解析日期文本。
        } catch (ArithmeticException | DateTimeException e) {
            throw new IllegalArgumentException("无效的 Excel 日期序列号: " + text, e);
        }

        try {
            return LocalDateTime.parse(text, DateTimeFormatter.ISO_LOCAL_DATE_TIME);
        } catch (DateTimeParseException ignored) {
            // 继续尝试使用空格分隔的日期时间。
        }
        for (DateTimeFormatter format : DATE_TIME_FORMATS) {
            try {
                return LocalDateTime.parse(text, format);
            } catch (DateTimeParseException ignored) {
                // 尝试下一种格式。
            }
        }
        for (DateTimeFormatter format : DATE_FORMATS) {
            try {
                return LocalDate.parse(text, format).atStartOfDay();
            } catch (DateTimeParseException ignored) {
                // 尝试下一种格式。
            }
        }
        throw new IllegalArgumentException("卡优惠结束时间格式不正确: " + text);
    }

    private static DateTimeFormatter strictFormatter(String pattern) {
        return DateTimeFormatter.ofPattern(pattern).withResolverStyle(ResolverStyle.STRICT);
    }
}
