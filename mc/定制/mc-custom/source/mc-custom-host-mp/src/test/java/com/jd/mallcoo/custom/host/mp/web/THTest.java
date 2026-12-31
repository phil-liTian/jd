package com.jd.mallcoo.custom.host.mp.web;

import org.junit.Test;

import java.time.LocalDate;
import java.time.Period;
import java.time.format.DateTimeFormatter;

import static org.junit.Assert.*;

/**
 * @author liuxiaoqing45
 * @date 2026-01-15
 */
public class THTest {

    /**
     * 配置类，用于存储开始时间和N月间隔
     */
    public static class TimePeriodConfig {
        private LocalDate startDate;
        private int monthInterval;

        public TimePeriodConfig(LocalDate startDate, int monthInterval) {
            this.startDate = startDate;
            this.monthInterval = monthInterval;
        }

        public LocalDate getStartDate() {
            return startDate;
        }

        public void setStartDate(LocalDate startDate) {
            this.startDate = startDate;
        }

        public int getMonthInterval() {
            return monthInterval;
        }

        public void setMonthInterval(int monthInterval) {
            this.monthInterval = monthInterval;
        }
    }

    /**
     * 判断当前时间是否在有效的时间段内
     * @param config 时间周期配置
     * @param currentDate 当前时间，用于测试
     * @return 是否在有效时间段内
     */
    public boolean isCurrentTimeInPeriod(TimePeriodConfig config, LocalDate currentDate) {
        if (config == null || config.getStartDate() == null || config.getMonthInterval() <= 0) {
            return false;
        }

        // 如果当前日期在开始日期之前，则不在有效时间段内
        if (currentDate.isBefore(config.getStartDate())) {
            return false;
        }

        // 计算从开始日期到当前日期的月数
        Period period = Period.between(config.getStartDate(), currentDate);
        int totalMonths = period.getYears() * 12 + period.getMonths();
        
        // 计算当前周期序号（从0开始）
        int currentPeriodIndex = totalMonths / config.getMonthInterval();
        
        // 计算当前周期的开始日期
        LocalDate currentPeriodStart = config.getStartDate().plusMonths(currentPeriodIndex * config.getMonthInterval());
        
        // 计算当前周期的结束日期（不包含）
        LocalDate currentPeriodEnd = currentPeriodStart.plusMonths(config.getMonthInterval());
        
        // 判断当前日期是否在周期内（包含开始日期，不包含结束日期）
        return !currentDate.isBefore(currentPeriodStart) && currentDate.isBefore(currentPeriodEnd);
    }

    /**
     * 获取当前周期的开始日期
     * @param config 时间周期配置
     * @param currentDate 当前时间
     * @return 当前周期的开始日期
     */
    public LocalDate getCurrentPeriodStartDate(TimePeriodConfig config, LocalDate currentDate) {
        if (config == null || config.getStartDate() == null || config.getMonthInterval() <= 0) {
            return null;
        }

        // 如果当前日期在开始日期之前，则返回开始日期
        if (currentDate.isBefore(config.getStartDate())) {
            return config.getStartDate();
        }

        // 计算从开始日期到当前日期的月数
        Period period = Period.between(config.getStartDate(), currentDate);
        int totalMonths = period.getYears() * 12 + period.getMonths();
        
        // 计算当前周期序号（从0开始）
        int currentPeriodIndex = totalMonths / config.getMonthInterval();
        
        // 计算当前周期的开始日期
        return config.getStartDate().plusMonths(currentPeriodIndex * config.getMonthInterval());
    }

    /**
     * 获取当前周期的结束日期（不包含）
     * @param config 时间周期配置
     * @param currentDate 当前时间
     * @return 当前周期的结束日期
     */
    public LocalDate getCurrentPeriodEndDate(TimePeriodConfig config, LocalDate currentDate) {
        LocalDate currentPeriodStart = getCurrentPeriodStartDate(config, currentDate);
        if (currentPeriodStart == null) {
            return null;
        }
        return currentPeriodStart.plusMonths(config.getMonthInterval());
    }

    @Test
    public void testTimePeriodCalculation() {
        // 测试用例1：从2025年1月1日开始，每3个月一个周期
        TimePeriodConfig config1 = new TimePeriodConfig(LocalDate.of(2025,   10, 15), 3);
        //
        //// 测试当前日期在第一个周期内（2025年1月1日 - 2025年4月1日）
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 1, 1)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 2, 15)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 3, 31)));
        //assertFalse(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 4, 1))); // 不包含结束日期
        //
        //// 测试当前日期在第二个周期内（2025年4月1日 - 2025年7月1日）
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 4, 1)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 5, 15)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 6, 30)));
        //assertFalse(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 7, 1))); // 不包含结束日期
        //
        //// 测试当前日期在第三个周期内（2025年7月1日 - 2025年10月1日）
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 7, 1)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 8, 15)));
        //assertTrue(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 9, 30)));
        //assertFalse(isCurrentTimeInPeriod(config1, LocalDate.of(2025, 10, 1))); // 不包含结束日期
        //
        //// 测试用例2：从2025年1月1日开始，每1个月一个周期
        //TimePeriodConfig config2 = new TimePeriodConfig(LocalDate.of(2025, 1, 1), 1);
        //
        //// 测试每个月的周期
        //assertTrue(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 1, 1)));
        //assertTrue(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 1, 31)));
        //assertFalse(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 2, 1))); // 不包含结束日期
        //
        //assertTrue(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 2, 1)));
        //assertTrue(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 2, 28)));
        //assertFalse(isCurrentTimeInPeriod(config2, LocalDate.of(2025, 3, 1))); // 不包含结束日期
        //
        //// 测试用例3：从2025年1月15日开始，每2个月一个周期
        //TimePeriodConfig config3 = new TimePeriodConfig(LocalDate.of(2025, 1, 15), 2);
        //
        //// 测试第一个周期（2025年1月15日 - 2025年3月15日）
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 1, 15)));
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 2, 15)));
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 3, 14)));
        //assertFalse(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 3, 15))); // 不包含结束日期
        //
        //// 测试第二个周期（2025年3月15日 - 2025年5月15日）
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 3, 15)));
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 4, 15)));
        //assertTrue(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 5, 14)));
        //assertFalse(isCurrentTimeInPeriod(config3, LocalDate.of(2025, 5, 15))); // 不包含结束日期
        //
        //// 测试用例4：边界条件
        //// 当前日期在开始日期之前
        //assertFalse(isCurrentTimeInPeriod(config1, LocalDate.of(2024, 12, 31)));
        //
        //// 测试用例5：获取周期开始和结束日期
        //LocalDate currentDate = LocalDate.of(2025, 5, 15);
        //LocalDate periodStart = getCurrentPeriodStartDate(config1, currentDate);
        //LocalDate periodEnd = getCurrentPeriodEndDate(config1, currentDate);
        //
        //assertEquals(LocalDate.of(2025, 4, 1), periodStart);
        //assertEquals(LocalDate.of(2025, 7, 1), periodEnd);
        //
        //// 测试用例6：跨年周期
        //TimePeriodConfig config4 = new TimePeriodConfig(LocalDate.of(2025, 11, 1), 3);
        //
        //// 测试跨年周期（2025年11月1日 - 2026年2月1日）
        //assertTrue(isCurrentTimeInPeriod(config4, LocalDate.of(2025, 11, 1)));
        //assertTrue(isCurrentTimeInPeriod(config4, LocalDate.of(2025, 12, 15)));
        //assertTrue(isCurrentTimeInPeriod(config4, LocalDate.of(2026, 1, 31)));
        //assertFalse(isCurrentTimeInPeriod(config4, LocalDate.of(2026, 2, 1))); // 不包含结束日期
        
        // 测试用例7：测试当前日期
        LocalDate today = LocalDate.now();
        System.out.println("当前日期: " + today.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
        System.out.println("是否在周期内: " + isCurrentTimeInPeriod(config1, today));
        System.out.println("当前周期开始日期: " + getCurrentPeriodStartDate(config1, today));
        System.out.println("当前周期结束日期: " + getCurrentPeriodEndDate(config1, today));
    }
    
    @Test
    public void testEdgeCases() {
        // 测试空配置
        assertFalse(isCurrentTimeInPeriod(null, LocalDate.now()));
        
        // 测试空开始日期
        TimePeriodConfig config = new TimePeriodConfig(null, 3);
        assertFalse(isCurrentTimeInPeriod(config, LocalDate.now()));
        
        // 测试无效的月间隔
        TimePeriodConfig config2 = new TimePeriodConfig(LocalDate.of(2025, 1, 1), 0);
        assertFalse(isCurrentTimeInPeriod(config2, LocalDate.now()));
        
        TimePeriodConfig config3 = new TimePeriodConfig(LocalDate.of(2025, 1, 1), -1);
        assertFalse(isCurrentTimeInPeriod(config3, LocalDate.now()));
    }
    
    /**
     * 实用方法：根据配置和当前日期获取周期信息
     * @param config 时间周期配置
     * @param currentDate 当前日期
     * @return 周期信息字符串
     */
    public String getPeriodInfo(TimePeriodConfig config, LocalDate currentDate) {
        if (!isCurrentTimeInPeriod(config, currentDate)) {
            return "当前日期不在有效时间段内";
        }
        
        LocalDate periodStart = getCurrentPeriodStartDate(config, currentDate);
        LocalDate periodEnd = getCurrentPeriodEndDate(config, currentDate);
        
        return String.format("当前日期 %s 在第 %d 个周期内，周期范围：%s 至 %s（不包含）",
                currentDate.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")),
                getPeriodIndex(config, currentDate) + 1,
                periodStart.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")),
                periodEnd.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
    }
    
    /**
     * 获取当前周期的序号（从0开始）
     * @param config 时间周期配置
     * @param currentDate 当前日期
     * @return 周期序号
     */
    private int getPeriodIndex(TimePeriodConfig config, LocalDate currentDate) {
        if (config == null || config.getStartDate() == null || config.getMonthInterval() <= 0) {
            return -1;
        }

        if (currentDate.isBefore(config.getStartDate())) {
            return -1;
        }

        Period period = Period.between(config.getStartDate(), currentDate);
        int totalMonths = period.getYears() * 12 + period.getMonths();
        return totalMonths / config.getMonthInterval();
    }
    
    @Test
    public void testPeriodInfo() {
        TimePeriodConfig config = new TimePeriodConfig(LocalDate.of(2025, 1, 1), 3);
        
        System.out.println(getPeriodInfo(config, LocalDate.of(2025, 2, 15)));
        System.out.println(getPeriodInfo(config, LocalDate.of(2025, 5, 15)));
        System.out.println(getPeriodInfo(config, LocalDate.of(2025, 8, 15)));
        
        // 测试当前日期
        System.out.println(getPeriodInfo(config, LocalDate.now()));
    }
}
