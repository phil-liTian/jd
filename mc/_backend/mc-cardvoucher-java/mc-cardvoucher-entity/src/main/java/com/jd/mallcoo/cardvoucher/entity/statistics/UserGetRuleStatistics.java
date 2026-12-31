package com.jd.mallcoo.cardvoucher.entity.statistics;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 用户领取券数量统计（券模板维度）表
 */
@Data
@TableName("UserGetRuleStatistics")
public class UserGetRuleStatistics {

    /**
     * 主键ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 券渠道（PlatformType枚举）
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 商场ID（废弃，改为使用nodeID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点Id
     */
    @TableField(value = "NodeID")
    private long nodeID;

    /**
     * 用户ID
     */
    @TableField("UserID")
    private long userID;

    /**
     * 券模板ID（CouponCenterRuleID）
     */
    @TableField("RuleID")
    private long ruleID;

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
}