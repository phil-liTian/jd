package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券渠道投放统计
 */
@Data
@TableName("CouponChannelStatistics")
public class CouponChannelStatistics {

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
     * 卡券模板ID
     */
    @TableField("CVRID")
    private long cardVoucherRuleID;

    /**
     * 渠道编号
     */
    @TableField("PICID")
    private String putInChannelID;

    /**
     * 数量
     */
    @TableField("`Count`")
    private long count;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;
}