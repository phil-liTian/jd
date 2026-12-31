package com.jd.mallcoo.common.utils;

import java.time.Instant;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.ZoneId;

public class TimeHelper {
    /**
     * 获取当前时间的毫秒数
     *
     * @return 当前时间的毫秒数
     */
    public static long getMillisecond() {
        return Instant.now().toEpochMilli();
    }

    /**
     * 获取当前时间的天数（从1970-01-01起的本地天数）
     *
     * @return 当前时间的天数
     */
    public static long getDaysNumber() {
        // 原始实现（基于UTC秒数整除，时区原因会比C#少1天）:
        // return Instant.now().getEpochSecond() / (24 * 60 * 60);
        return LocalDate.now().toEpochDay();
    }

    /**
     * 获取指定日期的天数（从1970-01-01起的本地天数）
     *
     * @param appointDay 指定日期
     * @return 指定日期的天数
     */
    public static long getAppointDaysNumber(LocalDateTime appointDay) {
        // 原始实现（基于UTC秒数整除，时区原因会比C#少1天）:
        // return appointDay.atZone(ZoneId.systemDefault()).toInstant().getEpochSecond() / (24 * 60 * 60);
        return appointDay.toLocalDate().toEpochDay();
    }
}
