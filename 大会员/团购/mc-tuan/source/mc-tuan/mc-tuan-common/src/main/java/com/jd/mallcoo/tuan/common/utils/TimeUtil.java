package com.jd.mallcoo.tuan.common.utils;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.Objects;

public class TimeUtil {

    public final static LocalDateTime MinValue = LocalDateTime.of(1,1,1,0,0);

    public static long convertDateTimeInt(LocalDateTime time) {
        if (time == null || Objects.equals(time, TimeUtil.MinValue)) {
            return 0L;
        }
        ZoneId zone = ZoneId.systemDefault();
        return time.atZone(zone).toEpochSecond();
    }

    public static LocalDateTime stampToDateTime(long timeStamp) {
        ZoneId zone = ZoneId.systemDefault();
        return LocalDateTime.ofInstant(Instant.ofEpochSecond(timeStamp), zone);
    }

    public static long convertDateTimeLong(LocalDateTime time) {
        if (time == null || Objects.equals(time, TimeUtil.MinValue)) {
            return 0L;
        }
        ZoneId zone = ZoneId.systemDefault();
        return time.atZone(zone).toInstant().toEpochMilli();
    }

}
