package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 每日核销统计
 * @deprecated 即将废弃，改为DailyVerifyStatisticsV2表
 */
@Deprecated
@Data
@TableName("DailyVerifyStatistics")
public class DailyVerifyStatistics {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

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
     * 用户ID 后端用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 核销数量
     */
    @TableField("`Count`")
    private long count;

    /**
     * 撤销核销数量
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
}