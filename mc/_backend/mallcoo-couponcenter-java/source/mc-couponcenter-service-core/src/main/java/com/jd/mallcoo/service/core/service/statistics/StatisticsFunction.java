package com.jd.mallcoo.service.core.service.statistics;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.statistics.DailyVerifyStatisticsV2;

/**
 * 定义函数式接口，用于替代C#的Func
 *
 * @author gelian
 * @date 2025/2/18
 */
@FunctionalInterface
interface StatisticsFunction {
    DailyVerifyStatisticsV2 apply(long param1, long param2, long param3, long param4, long param5, String param6, StatisticsType param7, PlatformType param8, int param9);
}
