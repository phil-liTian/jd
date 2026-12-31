package com.jd.mallcoo.crm.common.utils;

import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.Date;

/**
 * @author zzc
 */
public class DateUtil {

    private static final Logger logger = LoggerFactory.getLogger(DateUtil.class);

    private static final int DATE_LENGTH = 10;

    public static Date localDateTime2Date(LocalDateTime localDateTime) {
        return Date.from(localDateTime.atZone(ZoneId.systemDefault()).toInstant());
    }

    public static LocalDate str2LocalDate(String str) {
        if (StringUtils.isBlank(str)) {
            return null;
        }
        try {
            LocalDate d;
            if (str.length() == DATE_LENGTH) {
                d = LocalDate.parse(str, DateTimeFormatter.ofPattern("yyyy-MM-dd"));
            } else {
                d = LocalDateTime.parse(StringUtils.replace(str,"T"," "), DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")).toLocalDate();
            }
            return d;
        } catch (Exception ex) {
            logger.warn("str2LocalDateErr", ex);
            return null;
        }
    }

}
