package com.jd.mallcoo.common.business;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.DayOfWeek;
import java.time.format.DateTimeFormatter;

public class DateTimeBusiness {

    /**
     * 获取今天是星期几的数字
     *
     * @return 星期几的数字表示
     */
    public static int getDayOfWeek() {
        DayOfWeek dayOfWeek = LocalDateTime.now().getDayOfWeek();
        switch (dayOfWeek) {
            case MONDAY:
                return 1;
            case TUESDAY:
                return 2;
            case WEDNESDAY:
                return 3;
            case THURSDAY:
                return 4;
            case FRIDAY:
                return 5;
            case SATURDAY:
                return 6;
            case SUNDAY:
                return 7;
            default:
                return 1;
        }
    }

    /**
     * 获取指定年月日的 开始/结束 时间
     *
     * @param dt     指定时间
     * @param dtType 类型（1：开始时间，否则为结束时间）
     * @return 开始或结束时间
     */
    public static LocalDateTime getDailyTime(LocalDateTime dt, int dtType) {
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        String dateStr = dt.format(formatter);
        if (dtType == 1) {
            return LocalDateTime.parse(dateStr + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        } else {
            return LocalDateTime.parse(dateStr + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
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
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM");
        String monthStr = dt.format(formatter);
        if (dtType == 1) {
            return LocalDateTime.parse(monthStr + "-01 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        } else {
            LocalDateTime monthTime1 = LocalDateTime.parse(dt.plusMonths(1).format(formatter) + "-01 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            return monthTime1.minusSeconds(1);
        }
    }

    /**
     * 格式化LocalTime
     *
     * @param lt LocalTime对象
     * @return 格式化后的字符串
     */
    public static String timeSpanFormat(LocalTime lt) {
        if (lt == null || lt.equals(LocalTime.of(0, 0, 0))) {
            return null;
        }

        String time = lt.toString();
        return time.substring(0, time.length() - 3);
    }
}
