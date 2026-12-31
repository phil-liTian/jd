package com.jd.mallcoo.common.utils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

public class ExpireTimeUtil {
    // 缓存设定间隔及其对应的所有间隔数 例：假设设定间隔为10分钟，则期对应的所有分钟间隔为：0 10 20 30 40 50 key：intervalType_interval
    // value：interval List
    private static final Map<String, List<Integer>> allIntervalDic = new ConcurrentHashMap<>();

    // 缓存设定间隔字段的Key模板
    private static final String INTERVAL_DIC_KEY_FORMAT = "%s_%d";

    public static LocalDateTime getNextExpireTime(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        checkParams(interval, intervalType, settingTime);
        switch (intervalType) {
            case SECOND:
                return getNextExpireTimeBySecond(interval, settingTime);
            case MINUTE:
                return getNextExpireTimeByMinute(interval, settingTime);
            case HOUR:
                return getNextExpireTimeByHour(interval, settingTime);
            default:
                return getNextExpireTimeByMinute(interval, settingTime);
        }
    }

    public static double getNextExpireMinute(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        checkParams(interval, intervalType, settingTime);
        switch (intervalType) {
            case SECOND:
                return getNextExpireMinuteBySecond(interval, settingTime);
            case MINUTE:
                return getNextExpireMinuteByMinute(interval, settingTime);
            case HOUR:
                return getNextExpireMinuteByHour(interval, settingTime);
            default:
                return getNextExpireMinuteByMinute(interval, settingTime);
        }
    }

    private static void checkParams(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        if (interval <= 0) {
            throw new IllegalArgumentException("设定的间隔数必须大于0");
        }

        if (intervalType == IntervalType.NONE || intervalType.ordinal() > IntervalType.HOUR.ordinal()) {
            throw new IllegalArgumentException("未找到对应间隔类别");
        }
    }

    private static LocalDateTime getNextExpireTimeBySecond(int interval, LocalDateTime settingTime) {
        LocalDateTime dateTime = settingTime != null ? settingTime : LocalDateTime.now();
        dateTime = dateTime.withNano(0);
        int nextInterval = getNextInterval(dateTime, interval, IntervalType.SECOND);
        if (nextInterval > 0) {
            return dateTime.withSecond(nextInterval);
        }

        return dateTime.plusMinutes(1).withSecond(0);
    }

    private static double getNextExpireMinuteBySecond(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeBySecond = getNextExpireTimeBySecond(interval, settingTime);
        return (nextExpireTimeBySecond.toEpochSecond(java.time.ZoneOffset.UTC) - now.toEpochSecond(java.time.ZoneOffset.UTC)) / 60.0;
    }

    private static LocalDateTime getNextExpireTimeByMinute(int interval, LocalDateTime settingTime) {
        LocalDateTime useTime = getUseTime(settingTime);
        int nextInterval = getNextInterval(useTime, interval, IntervalType.MINUTE);
        if (nextInterval > 0) {
            return useTime.withMinute(nextInterval);
        }

        return useTime.plusHours(1).withMinute(0);
    }

    private static double getNextExpireMinuteByMinute(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeByMinute = getNextExpireTimeByMinute(interval, settingTime);
        return (nextExpireTimeByMinute.toEpochSecond(java.time.ZoneOffset.UTC) - now.toEpochSecond(java.time.ZoneOffset.UTC)) / 60.0;
    }

    private static LocalDateTime getNextExpireTimeByHour(int interval, LocalDateTime settingTime) {
        LocalDateTime useTime = getUseTime(settingTime);
        useTime = useTime.withMinute(0);
        int nextInterval = getNextInterval(useTime, interval, IntervalType.HOUR);
        if (nextInterval > 0) {
            return useTime.withHour(nextInterval);
        }

        return useTime.plusDays(1).withHour(0);
    }

    private static double getNextExpireMinuteByHour(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeByHour = getNextExpireTimeByHour(interval, settingTime);
        return (nextExpireTimeByHour.toEpochSecond(java.time.ZoneOffset.UTC) - now.toEpochSecond(java.time.ZoneOffset.UTC)) / 60.0;
    }

    private static LocalDateTime getUseTime(LocalDateTime settingTime) {
        LocalDateTime dateTime = settingTime != null ? settingTime : LocalDateTime.now();
        return dateTime.withSecond(0).withNano(0);
    }

    private static int getNextInterval(LocalDateTime useTime, int interval, IntervalType intervalType) {
        List<Integer> allInterval = getAllInterval(interval, intervalType);
        int result = 0;
        for (int item : allInterval) {
            if (item > getNumber(useTime, intervalType)) {
                result = item;
                break;
            }
        }

        return result;
    }

    private static int getNumber(LocalDateTime useTime, IntervalType intervalType) {
        switch (intervalType) {
            case SECOND:
                return useTime.getSecond();
            case MINUTE:
                return useTime.getMinute();
            case HOUR:
                return useTime.getHour();
            default:
                return useTime.getMinute();
        }
    }

    private static List<Integer> getAllInterval(int interval, IntervalType intervalType) {
        String key = String.format(INTERVAL_DIC_KEY_FORMAT, intervalType, interval);
        if (allIntervalDic.containsKey(key)) {
            return allIntervalDic.get(key);
        }

        int num = 0;
        List<Integer> list = new ArrayList<>(20);
        list.add(num);
        for (int i = 0; i < 60; i++) {
            num += interval;
            if (num >= getMaxInterval(intervalType)) {
                break;
            }

            list.add(num);
        }

        allIntervalDic.put(key, list);
        return list;
    }

    private static int getMaxInterval(IntervalType intervalType) {
        switch (intervalType) {
            case SECOND:
                return 60;
            case MINUTE:
                return 60;
            case HOUR:
                return 24;
            default:
                return 60;
        }
    }

    public static List<Tuple<LocalDateTime, Double>> getNext10ExpireTimeTest(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        List<Tuple<LocalDateTime, Double>> list = new ArrayList<>(10);
        for (int i = 0; i < 10; i++) {
            LocalDateTime nextExpireTime = getNextExpireTime(interval, intervalType, settingTime);
            double nextExpireMinute = getNextExpireMinute(interval, intervalType, settingTime);
            list.add(new Tuple<>(nextExpireTime, nextExpireMinute));
            settingTime = nextExpireTime;
        }

        return list;
    }

    // 简单的Tuple类实现
    public static class Tuple<T, U> {
        public final T item1;
        public final U item2;

        public Tuple(T item1, U item2) {
            this.item1 = item1;
            this.item2 = item2;
        }
    }

    // IntervalType枚举
    public enum IntervalType {
        NONE,
        SECOND,
        MINUTE,
        HOUR
    }
}
