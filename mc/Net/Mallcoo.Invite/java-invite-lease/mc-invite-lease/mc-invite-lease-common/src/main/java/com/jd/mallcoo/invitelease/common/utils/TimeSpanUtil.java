package com.jd.mallcoo.invitelease.common.utils;

import java.time.Duration;

/**
 * TimeSpan 工具类
 * 用于处理 C# TimeSpan 格式字符串与 Java Duration 之间的转换
 * 
 * C# TimeSpan 格式支持：
 * - "d.hh:mm:ss" (如 "6.22:00:00" 表示 6天22小时)
 * - "hh:mm:ss" (如 "22:00:00" 表示 22小时)
 * - "hh:mm" (如 "22:00" 表示 22小时)
 * 
 * @author mallcoo
 */
public class TimeSpanUtil {

    /**
     * 将 C# TimeSpan 格式字符串解析为 Duration
     * 支持格式：
     * - "d.hh:mm:ss" (天.时:分:秒)
     * - "hh:mm:ss" (时:分:秒)
     * - "hh:mm" (时:分)
     * 
     * @param timeSpanStr TimeSpan 格式字符串
     * @return Duration 对象，如果解析失败返回 null
     */
    public static Duration parse(String timeSpanStr) {
        if (timeSpanStr == null || timeSpanStr.trim().isEmpty()) {
            return null;
        }
        
        try {
            timeSpanStr = timeSpanStr.trim();
            
            // 检查是否包含天部分 (格式: d.hh:mm:ss)
            if (timeSpanStr.contains(".")) {
                String[] parts = timeSpanStr.split("\\.");
                int days = Integer.parseInt(parts[0]);
                
                String[] timeParts = parts[1].split(":");
                int hours = timeParts.length > 0 ? Integer.parseInt(timeParts[0]) : 0;
                int minutes = timeParts.length > 1 ? Integer.parseInt(timeParts[1]) : 0;
                int seconds = timeParts.length > 2 ? Integer.parseInt(timeParts[2]) : 0;
                
                return Duration.ofDays(days).plusHours(hours).plusMinutes(minutes).plusSeconds(seconds);
            } else {
                // 格式: hh:mm:ss 或 hh:mm
                String[] timeParts = timeSpanStr.split(":");
                int hours = timeParts.length > 0 ? Integer.parseInt(timeParts[0]) : 0;
                int minutes = timeParts.length > 1 ? Integer.parseInt(timeParts[1]) : 0;
                int seconds = timeParts.length > 2 ? Integer.parseInt(timeParts[2]) : 0;
                
                return Duration.ofHours(hours).plusMinutes(minutes).plusSeconds(seconds);
            }
        } catch (Exception e) {
            return null;
        }
    }
    
    /**
     * 将 Duration 转换为 C# TimeSpan 格式字符串
     * 输出格式：
     * - 如果超过 24 小时，输出 "d.hh:mm:ss"
     * - 否则输出 "hh:mm:ss"
     * 
     * @param duration Duration 对象
     * @return TimeSpan 格式字符串
     */
    public static String format(Duration duration) {
        if (duration == null) {
            return null;
        }
        
        long days = duration.toDays();
        long hours = duration.toHours() % 24;
        long minutes = duration.toMinutes() % 60;
        long seconds = duration.getSeconds() % 60;
        
        if (days > 0) {
            return String.format("%d.%02d:%02d:%02d", days, hours, minutes, seconds);
        } else {
            return String.format("%02d:%02d:%02d", duration.toHours(), minutes, seconds);
        }
    }
    
    /**
     * 将 Duration 转换为总秒数
     * 
     * @param duration Duration 对象
     * @return 总秒数
     */
    public static long toSeconds(Duration duration) {
        return duration != null ? duration.getSeconds() : 0;
    }
    
    /**
     * 将 Duration 转换为总分钟数
     * 
     * @param duration Duration 对象
     * @return 总分钟数
     */
    public static long toMinutes(Duration duration) {
        return duration != null ? duration.toMinutes() : 0;
    }
    
    /**
     * 将 Duration 转换为总小时数
     * 
     * @param duration Duration 对象
     * @return 总小时数
     */
    public static long toHours(Duration duration) {
        return duration != null ? duration.toHours() : 0;
    }
    
    /**
     * 从总秒数创建 Duration
     * 
     * @param seconds 总秒数
     * @return Duration 对象
     */
    public static Duration fromSeconds(long seconds) {
        return Duration.ofSeconds(seconds);
    }
    
    /**
     * 从总分钟数创建 Duration
     * 
     * @param minutes 总分钟数
     * @return Duration 对象
     */
    public static Duration fromMinutes(long minutes) {
        return Duration.ofMinutes(minutes);
    }
    
    /**
     * 从总小时数创建 Duration
     * 
     * @param hours 总小时数
     * @return Duration 对象
     */
    public static Duration fromHours(long hours) {
        return Duration.ofHours(hours);
    }
    
    /**
     * 从天和时分秒创建 Duration
     * 
     * @param days 天
     * @param hours 小时
     * @param minutes 分钟
     * @param seconds 秒
     * @return Duration 对象
     */
    public static Duration of(int days, int hours, int minutes, int seconds) {
        return Duration.ofDays(days).plusHours(hours).plusMinutes(minutes).plusSeconds(seconds);
    }
}
