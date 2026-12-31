package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 发券统计（累计）
 */
@Data
@TableName("TotalSendCouponStatistics")
public class TotalSendCouponStatistics {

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
    private long cvriD;

    /**
     * 发券数量
     */
    @TableField("`Count`")
    private long count;

    /**
     * 更新时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 统计类别 StatisticsType
     */
    @TableField("StatisticsType")
    private int statisticsType;

    /**
     * 唯一值
     */
    @TableField("Only")
    private String only;
}