package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 每日核销统计
 */
@Data
@TableName("DailyVerifyStatisticsV2")
public class DailyVerifyStatisticsV2 {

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
    private long cvrid;

    /**
     * 核销数量
     */
    @TableField("`Count`")
    private long count;

    /**
     * 撤销核销数量
     * 核销的券中，又被当前商户或商场撤销核销的数量
     */
    @TableField("CancelCount")
    private long cancelCount;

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
     * 统计类别 StatisticsType
     */
    @TableField("StatisticsType")
    private int statisticsType;

    /**
     * 唯一值
     */
    @TableField("Only")
    private String only;

    /**
     * 构造函数
     */
    public DailyVerifyStatisticsV2() {
        this.cancelCount = 0;
    }
}