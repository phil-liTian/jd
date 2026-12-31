package com.jd.mallcoo.cardvoucher.entity.statistics;

import lombok.Data;

/**
 * 刷新重复数据模型
 * 用于 DailySCStatisticsRepository 和 TotalSCStatisticsRepository 的 flushRepeat 方法
 */
@Data
public class FlushRepeatModel {

    /**
     * 唯一值
     */
    private String only;

    /**
     * 重复数量
     */
    private int count;
}
