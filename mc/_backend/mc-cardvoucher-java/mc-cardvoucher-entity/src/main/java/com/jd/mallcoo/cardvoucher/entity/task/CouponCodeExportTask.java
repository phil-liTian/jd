package com.jd.mallcoo.cardvoucher.entity.task;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券码导出任务表
 * 券码导出功能：先按券模板批量发券生成券码，再导出至用户表下载券码文件。
 * 数据库: Coupon_Ext.CouponCodeExportTask
 */
@Data
@TableName("CouponCodeExportTask")
public class CouponCodeExportTask {

    /**
     * 主键（发券时作为一批券的 ThirdPartyID）
     */
    @TableId(type = IdType.AUTO)
    private Long id;

    /**
     * 券模板ID
     */
    @TableField("RuleID")
    private long ruleID;

    /**
     * 券模板号（发券时传入）
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 发券节点ID（=模板 CreateNodeID）
     */
    @TableField("NodeID")
    private long nodeID;

    /**
     * 要发券/导出数量
     */
    @TableField("ExportCount")
    private int exportCount;

    /**
     * 发券成功数
     */
    @TableField("SuccessCount")
    private int successCount;

    /**
     * 发送失败数（RetryCount 耗尽）
     */
    @TableField("FailCount")
    private int failCount;

    /**
     * 任务状态（复用 TaskStatusEnum：Wait1/Handling2/Success3）
     */
    @TableField("TaskStatus")
    private int taskStatus;

    /**
     * 发送结果（CouponCodeExportSendResult：未开始0/全部成功1/部分成功2/全部失败3）
     */
    @TableField("SendResult")
    private int sendResult;

    /**
     * 关联 UserExportTask.id
     */
    @TableField("UserExportTaskID")
    private long userExportTaskID;

    /**
     * 发起导出的后台用户ID
     */
    @TableField("MpUserID")
    private long mpUserID;

    /**
     * 发起导出的后台用户名称
     */
    @TableField("MpUserName")
    private String mpUserName;

    /**
     * 券模板名称（创建时快照，发券时作为 ThirdPartyName）
     */
    @TableField("RuleName")
    private String ruleName;

    /**
     * 上次处理时间（判断 Handling 超时重新领取）
     */
    @TableField("LastProcessTime")
    private LocalDateTime lastProcessTime;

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

    /**
     * 默认构造函数
     */
    public CouponCodeExportTask() {
        this.createTime = LocalDateTime.now();
    }
}
