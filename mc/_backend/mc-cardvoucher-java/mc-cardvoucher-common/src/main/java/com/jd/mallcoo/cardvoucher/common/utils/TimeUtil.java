package com.jd.mallcoo.cardvoucher.common.utils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;

/**
 * @author gelian
 * @date 2026/4/24
 *
 */
public class TimeUtil {

    private static DateTimeFormatter dateFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    private static DateTimeFormatter timeFormatter = DateTimeFormatter.ofPattern("HH:mm:ss");

    /**
     * 将时分秒转换为字符串，例：20:10:10
     * @param lt
     * @return
     */
    public static String localTime2String(LocalTime lt) {
        return lt.format(timeFormatter);
    }

    /**
     * 获取LocalDateTime的最小值
     * @return
     */
    public static LocalDateTime getLocalDateTimeMin(){
        return LocalDateTime.of(1,1,1,0,0,0);
    }

    /**
     * 获取LocalDate的最小值
     * @return
     */
    public static LocalDate getLocalDateMin(){
        return LocalDate.of(1900,1,1);
    }

    /**
     * 获取LocalTime的最小值
     * @return
     */
    public static LocalTime getLocalTimeMin(){
        return LocalTime.of(0,0,0);
    }

}
