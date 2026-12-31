package com.jd.mallcoo.coupon.api.business.util;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 日期时间工具类
 */
public class DateTimeBusiness {

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd");
    private static final DateTimeFormatter MONTH_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM");
    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /**
     * 获取指定年月日的 开始/结束 时间
     *
     * @param dt     指定时间
     * @param dtType 类型（1：开始时间，否则为结束时间）
     * @return 开始或结束时间
     */
    public static LocalDateTime getDailyTime(LocalDateTime dt, int dtType) {
        if (dtType == 1) {
            return LocalDateTime.of(dt.getYear(), dt.getMonthValue(), dt.getDayOfMonth(), 0, 0, 0);
        } else {
            return LocalDateTime.of(dt.getYear(), dt.getMonthValue(), dt.getDayOfMonth(), 23, 59, 59);
        }
    }

    /**
     * 获取指定年月的 开始/结束 时间
     *
     * @param dt     指定时间
     * @param dtType 类型（1：开始时间，否则为结束时间）
     * @return 开始或结束时间
     */
    public static LocalDateTime getMonthTime(LocalDateTime dt, int dtType) {
        if (dtType == 1) {
            return LocalDateTime.of(dt.getYear(), dt.getMonthValue(), 1, 0, 0, 0);
        } else {
            LocalDateTime monthTime1 = LocalDateTime.of(dt.plusMonths(1).getYear(), dt.plusMonths(1).getMonthValue(), 1, 0, 0, 0);
            return monthTime1.minusSeconds(1);
        }
    }
}
