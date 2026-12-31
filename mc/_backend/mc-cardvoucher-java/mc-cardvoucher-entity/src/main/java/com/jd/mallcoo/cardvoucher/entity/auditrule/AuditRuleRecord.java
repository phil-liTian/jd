package com.jd.mallcoo.cardvoucher.entity.auditrule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券模板审核记录表
 * 对应 C#: AuditRuleRecord (Mc.CardVoucher.Entity.AuditRule)
 */
@TableName("AuditRuleRecord")
@Data
public class AuditRuleRecord {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 券模板ID【CardVoucherRule.ID】
     */
    @TableField("RuleID")
    private long ruleID;

    /**
     * 商场ID
     */
    @Deprecated
    @TableField("MallID")
    private long mallID;

    /**
     * 商户ID
     */
    @Deprecated
    @TableField("ShopID")
    private long shopID;

    /**
     * 审核结果 ActiveStatus
     */
    @TableField("ResultStatus")
    private int resultStatus;

    /**
     * 审核意见
     */
    @TableField("Opinion")
    private String opinion;

    /**
     * 是否已处理（true：已处理，false：未处理）
     */
    @TableField("IsProcessed")
    private boolean isProcessed;

    /**
     * 创建人ID
     */
    @TableField("CreateID")
    private long createID;

    /**
     * 创建人名
     */
    @TableField("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 修改人ID
     */
    @TableField("UpdateID")
    private long updateID;

    /**
     * 修改人名
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    public boolean getIsProcessed() {
        return this.isProcessed;
    }

    public void setIsProcessed(boolean processed) {
        this.isProcessed = processed;
    }
}