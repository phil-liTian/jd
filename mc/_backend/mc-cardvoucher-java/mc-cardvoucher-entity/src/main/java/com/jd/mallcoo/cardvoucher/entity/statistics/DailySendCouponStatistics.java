package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 发券统计（每日）
 */
@Data
@TableName("DailySendCouponStatistics")
public class DailySendCouponStatistics {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 商户ID
     */
    @TableField("ShopID")
    private long shopID;

    /**
     * 券模板ID（CardVoucherRule.ID）
     */
    @TableField("CVRID")
    private long cvrID;

    /**
     * 发券数量
     */
    @TableField("`Count`")
    private long count;

    /**
     * 日期的天数
     */
    @TableField("CreateTimeCount")
    private long createTimeCount;

    /**
     * 创建日期
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 统计类别
     */
    @TableField("StatisticsType")
    private int statisticsType;

    /**
     * 唯一值
     */
    @TableField("Only")
    private String only;
}