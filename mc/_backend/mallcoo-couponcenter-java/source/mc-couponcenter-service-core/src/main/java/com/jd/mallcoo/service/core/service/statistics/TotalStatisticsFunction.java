package com.jd.mallcoo.service.core.service.statistics;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.statistics.TotalVerifyStatisticsV2;

/**
 * 定义另一个函数式接口，用于替代C#的Func
 *
 * @author gelian
 * @date 2025/2/18
 */
@FunctionalInterface
interface TotalStatisticsFunction {
    TotalVerifyStatisticsV2 apply(long param1, long param2, long param3, long param4, String param5, StatisticsType param6, PlatformType param7, int param8);
}
