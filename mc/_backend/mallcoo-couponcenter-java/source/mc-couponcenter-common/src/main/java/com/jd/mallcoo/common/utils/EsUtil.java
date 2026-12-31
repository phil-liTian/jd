package com.jd.mallcoo.common.utils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.ZoneOffset;

/**
 * es帮助工具类
 *
 * @author gelian
 * @date 2022/9/1
 */
public class EsUtil {

    public static final String KEYWORD = ".keyword";


    //#region 时间处理
    /**
     * 时间范围-开始时间转换
     *
     * @param startTime
     * @return
     */
    public static String convertStartLocalDate(LocalDate startTime) {
        return localDateTimeToString(startTime.atStartOfDay());
    }

    /**
     * 时间范围-结束时间转换
     *
     * @param endTime
     * @return
     */
    public static String convertEndLocalDate(LocalDate endTime) {
        return localDateTimeToString(endTime.atStartOfDay().plusDays(1).minusSeconds(1));
    }

    /**
     * LocalDateTime 转 String
     *
     * @param time
     * @return
     */
    public static String localDateTimeToString(LocalDateTime time) {
        return time.minusHours(8).toInstant(ZoneOffset.UTC).toString();
    }
    //#endregion
}
