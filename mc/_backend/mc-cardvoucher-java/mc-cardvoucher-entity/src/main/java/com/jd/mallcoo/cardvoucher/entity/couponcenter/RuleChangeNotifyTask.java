package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 各渠道券模板变更通知任务表
 */
@Data
@TableName("RuleChangeNotifyTask")
public class RuleChangeNotifyTask {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID（废弃，使用nodeID）
     */
    @Deprecated
    @TableField("GroupID")
    private long groupID;

    /**
     * 商场ID（废弃，使用nodeID）
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 组织架构节点ID
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 券平台类别（PlatformType枚举）
     */
    @TableField("PlatformType")
    private int platformType;

    /**
     * 卡券券模板ID（各券模块自己的ID）
     */
    @TableField("PlatformID")
    private long platformID;

    /**
     * 卡券模板编号（各券模块自己的编号）
     */
    @TableField("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 1：待执行，2：执行成功，3：执行失败
     */
    @TableField("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @TableField("`Count`")
    private int count;

    /**
     * 备注
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;
}