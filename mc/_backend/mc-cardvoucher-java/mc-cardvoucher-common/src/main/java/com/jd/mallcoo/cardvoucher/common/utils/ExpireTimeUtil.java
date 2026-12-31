package com.jd.mallcoo.cardvoucher.common.utils;

import com.jd.mallcoo.cardvoucher.common.enums.IntervalType;

import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 过期时间结果
 */
record ExpireTimeResult(LocalDateTime expireTime, double expireMinutes) {}

/**
 * 过期时间工具类
 * 缓存设定间隔及其对应的所有间隔数 例：假设设定间隔为10分钟，则期对应的所有分钟间隔为：0 10 20 30 40 50 key：intervalType_interval
 * value：interval List
 */
public class ExpireTimeUtil {

    /**
     * 缓存设定间隔字段的Key模板
     */
    private static final String INTERVAL_DIC_KEY_FORMAT = "%s_%d";

    /**
     * 缓存设定间隔及其对应的所有间隔数
     */
    private static final ConcurrentHashMap<String, List<Integer>> allIntervalDic = new ConcurrentHashMap<>();

    public static LocalDateTime getNextExpireTime(int interval, IntervalType intervalType) {
        return getNextExpireTime(interval, intervalType, null);
    }

    /**
     *
     * 获取下一次过期时间
     *
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期时间
     */
    public static LocalDateTime getNextExpireTime(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        checkParams(interval, intervalType);
        return switch (intervalType) {
            case Second -> getNextExpireTimeBySecond(interval, settingTime);
            case Minute -> getNextExpireTimeByMinute(interval, settingTime);
            case Hour -> getNextExpireTimeByHour(interval, settingTime);
            default -> getNextExpireTimeByMinute(interval, settingTime);
        };
    }

    /**
     * 获取下一次过期需要多少分钟
     *
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期需要的分钟数
     */
    public static double getNextExpireMinute(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        checkParams(interval, intervalType);
        return switch (intervalType) {
            case Second -> getNextExpireMinuteBySecond(interval, settingTime);
            case Minute -> getNextExpireMinuteByMinute(interval, settingTime);
            case Hour -> getNextExpireMinuteByHour(interval, settingTime);
            default -> getNextExpireMinuteByMinute(interval, settingTime);
        };
    }

    /**
     * 检查参数
     *
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     */
    private static void checkParams(int interval, IntervalType intervalType) {
        if (interval <= 0) {
            throw new IllegalArgumentException("设定的间隔数必须大于0");
        }

        if (intervalType.getValue() <= IntervalType.None.getValue() || intervalType.getValue() > IntervalType.Hour.getValue()) {
            throw new IllegalArgumentException("未找到对应间隔类别");
        }
    }

    /**
     * 获取下一次过期时间（指定秒钟间隔）（适用于需要设置"DateTime"的场景）
     *
     * @param interval     设定的间隔秒钟数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期时间
     */
    private static LocalDateTime getNextExpireTimeBySecond(int interval, LocalDateTime settingTime) {
        LocalDateTime dateTime = Optional.ofNullable(settingTime).orElse(LocalDateTime.now());
        dateTime = dateTime.withNano(0);
        int nextInterval = GetNextInterval(dateTime, interval, IntervalType.Second);
        if (nextInterval > 0) {
            return dateTime.plusSeconds(nextInterval - dateTime.getSecond());
        }

        return dateTime.plusMinutes(1).minusSeconds(dateTime.getSecond());
    }

    /**
     * 获取下一次过期需要多少分钟（指定秒钟间隔）（适用于需要"设置多少分钟后过期"的场景）
     *
     * @param interval     设定的间隔秒钟数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期需要的分钟数
     */
    private static double getNextExpireMinuteBySecond(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeBySecond = getNextExpireTimeBySecond(interval, settingTime);
        return ChronoUnit.MINUTES.between(now, nextExpireTimeBySecond) + (ChronoUnit.SECONDS.between(now, nextExpireTimeBySecond) % 60) / 60.0;
    }

    /**
     * 获取下一次过期时间（指定分钟间隔）（适用于需要设置"DateTime"的场景）
     *
     * @param interval     设定的间隔分钟数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期时间
     */
    private static LocalDateTime getNextExpireTimeByMinute(int interval, LocalDateTime settingTime) {
        LocalDateTime useTime = getUseTime(settingTime);
        int nextInterval = GetNextInterval(useTime, interval, IntervalType.Minute);
        if (nextInterval > 0) {
            return useTime.plusMinutes(nextInterval - useTime.getMinute());
        }

        return useTime.plusHours(1).minusMinutes(useTime.getMinute());
    }

    /**
     * 获取下一次过期需要多少分钟（指定分钟间隔）（适用于需要"设置多少分钟后过期"的场景）
     *
     * @param interval     设定的间隔分钟数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期需要的分钟数
     */
    private static double getNextExpireMinuteByMinute(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeByMinute = getNextExpireTimeByMinute(interval, settingTime);
        return ChronoUnit.MINUTES.between(now, nextExpireTimeByMinute) + (ChronoUnit.SECONDS.between(now, nextExpireTimeByMinute) % 60) / 60.0;
    }

    /**
     * 获取下一次过期时间（指定小时间隔）（适用于需要设置"DateTime"的场景）
     *
     * @param interval     设定的间隔小时数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期时间
     */
    private static LocalDateTime getNextExpireTimeByHour(int interval, LocalDateTime settingTime) {
        LocalDateTime useTime = Optional.ofNullable(settingTime).orElse(LocalDateTime.now());
        useTime = useTime.withMinute(0).withSecond(0).withNano(0);
        int nextInterval = GetNextInterval(useTime, interval, IntervalType.Hour);
        if (nextInterval > 0) {
            return useTime.plusHours(nextInterval - useTime.getHour());
        }

        return useTime.plusDays(1).minusHours(useTime.getHour());
    }

    /**
     * 获取下一次过期需要多少分钟（指定小时间隔）（适用于需要"设置多少分钟后过期"的场景）
     *
     * @param interval     设定的间隔小时数
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return 下一次过期需要的分钟数
     */
    private static double getNextExpireMinuteByHour(int interval, LocalDateTime settingTime) {
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime nextExpireTimeByHour = getNextExpireTimeByHour(interval, settingTime);
        return ChronoUnit.MINUTES.between(now, nextExpireTimeByHour) + (ChronoUnit.SECONDS.between(now, nextExpireTimeByHour) % 60) / 60.0;
    }

    /**
     * 获取设定时间
     *
     * @param settingTime 设定时间
     * @return 处理后的时间
     */
    private static LocalDateTime getUseTime(LocalDateTime settingTime) {
        LocalDateTime dateTime = Optional.ofNullable(settingTime).orElse(LocalDateTime.now());
        return dateTime.withSecond(0).withNano(0);
    }

    /**
     * 获取下一次过期的间隔数
     *
     * @param useTime      设定时间
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     * @return 下一次过期的间隔分钟
     */
    private static int GetNextInterval(LocalDateTime useTime, int interval, IntervalType intervalType) {
        List<Integer> allInterval = getAllInterval(interval, intervalType);
        int result = 0;
        int currentNumber = getNumber(useTime, intervalType);
        for (int item : allInterval) {
            if (item > currentNumber) {
                result = item;
                break;
            }
        }

        return result;
    }

    /**
     * 获取指定间隔类别的数字
     *
     * @param useTime      设定时间
     * @param intervalType 设定类别
     * @return 对应的数字
     */
    private static int getNumber(LocalDateTime useTime, IntervalType intervalType) {
        return switch (intervalType) {
            case Second -> useTime.getSecond();
            case Minute -> useTime.getMinute();
            case Hour -> useTime.getHour();
            default -> useTime.getMinute();
        };
    }

    /**
     * 获取所有可使用的间隔数集合
     *
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     * @return 所有可使用的分钟集合
     */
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

    /**
     * 获取设定类别的最大间隔
     *
     * @param intervalType 设定类别
     * @return 最大间隔数
     */
    private static int getMaxInterval(IntervalType intervalType) {
        return switch (intervalType) {
            case Second -> 60;
            case Minute -> 60;
            case Hour -> 24;
            default -> 60;
        };
    }

    /**
     * 测试：获取下 10 次过期时间（测试用）
     *
     * @param interval     设定的间隔数
     * @param intervalType 设定类别
     * @param settingTime  设定时间（如果不传，则为当前时间，建议不传）
     * @return List中：item1：过期时间，item2：多少分钟后过期
     */
    public static List<ExpireTimeResult> GetNext10ExpireTimeTest(int interval, IntervalType intervalType, LocalDateTime settingTime) {
        List<ExpireTimeResult> list = new ArrayList<>(10);
        LocalDateTime currentTime = settingTime;
        for (int i = 0; i < 10; i++) {
            LocalDateTime nextExpireTime = getNextExpireTime(interval, intervalType, currentTime);
            double nextExpireMinute = getNextExpireMinute(interval, intervalType, currentTime);
            list.add(new ExpireTimeResult(nextExpireTime, nextExpireMinute));
            currentTime = nextExpireTime;
        }

        return list;
    }
}