package com.jd.mallcoo.cardvoucher.entity.auditrule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券模板审核更正记录表
 */
@Data
@TableName(value = "RuleAuditModifyRecord", autoResultMap = true)
public class RuleAuditModifyRecord {

    /**
     * 自动增长列
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 审核记录ID【AuditRuleRecord.ID】
     */
    @TableField("AuditRecordID")
    private String auditRecordID;

    /**
     * 券模板ID【CardVoucherRule.ID】
     */
    @TableField("RuleID")
    private long ruleID;

    /**
     * 券模板信息
     */
    @TableField(value = "RuleInfo", typeHandler = JsonTypeHandler.class)
    private CardVoucherRule ruleInfo;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;
}