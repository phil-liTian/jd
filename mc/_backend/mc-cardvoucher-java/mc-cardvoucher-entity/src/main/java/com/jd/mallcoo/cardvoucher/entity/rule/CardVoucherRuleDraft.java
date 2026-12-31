package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 卡券模板信息实体 V2
 */
@Data
@TableName(value = "CardVoucherRuleDraft", autoResultMap = true)
public class CardVoucherRuleDraft {
    /**
     * 主键ID
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * CardVoucherRuleV2表ID
     */
    @TableField("RuleID")
    private Long ruleID;

    /**
     * CardVoucherRuleV2表Json字符串
     */
    @TableField("RuleJson")
    private String ruleJson;

    /**
     * 是否应用至所有已发出的券
     */
    @TableField("ApplyToAll")
    private Boolean applyToAll;

    /**
     * 可发放方节点集合json
     */
    @TableField("RuleOrgSendJson")
    private String ruleOrgSendJson;

    /**
     * 可核销方节点集合Json
     */
    @TableField("RuleOrgVerifyJson")
    private String ruleOrgVerifyJson;

//    /**
//     * 审核状态
//     */
//    @TableField("AuditStatus")
//    private int auditStatus;

    // region 创建及修改基本信息

    /**
     * 创建人ID
     */
    @TableField("CreateID")
    private Long createID;

    /**
     * 创建人名称
     */
    @TableField("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @TableField("UpdateID")
    private Long updateID;

    /**
     * 最后修改人名称
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 是否删除（true：是，false：否）
     */
    @TableField("Deleted")
    private Boolean deleted;

    // endregion
}
