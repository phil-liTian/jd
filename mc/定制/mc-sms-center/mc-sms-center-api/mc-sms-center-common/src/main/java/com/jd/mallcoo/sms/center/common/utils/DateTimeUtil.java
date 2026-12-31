package com.jd.mallcoo.sms.center.common.utils;

import org.apache.commons.lang3.StringUtils;

import java.text.SimpleDateFormat;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.util.Date;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
public class DateTimeUtil {
    /**
     * 格式化时间
     * @param time
     * @param pattern
     * @return
     */
    public  static String  format(LocalDateTime time ,String pattern){
        if(StringUtils.isEmpty(pattern)){
            pattern="yyyy-MM-dd HH:mm:ss";
        }
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(pattern);
        String dateTimeString = time.format(formatter);
        return  dateTimeString;
    }

    /**
     * 格式化时间
     * @param time
     * @param pattern
     * @return
     */
    public  static String  format(Date time , String pattern){
        return new SimpleDateFormat(pattern).format(time);
    }

    //region 时间戳

    /**
     * 秒级别
     *
     * @param time
     * @return
     */
    public static String ToTimestamp(LocalDateTime time) {
        return String.valueOf(time.toEpochSecond(ZoneOffset.ofHours(8)));
    }

    /**
     * 毫秒级别
     *
     * @param time
     * @return
     */
    public static String ToTimestampMs(LocalDateTime time) {
        return String.valueOf(time.toInstant(ZoneOffset.ofHours(8)).toEpochMilli());
    }

    //endregion
}
