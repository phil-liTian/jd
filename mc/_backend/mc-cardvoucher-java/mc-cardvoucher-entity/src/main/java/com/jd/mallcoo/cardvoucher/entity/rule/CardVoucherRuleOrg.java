package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券模板组织架构实体
 */
@Data
@TableName(value = "CardVoucherRuleOrg", autoResultMap = true)
public class CardVoucherRuleOrg {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private long id;

    /**
     * 组织架构方类型（1:可发放方 2:可核销方）
     */
    @TableField("OrgType")
    private Integer orgType;

    /**
     * 节点类型（OrgNodeType枚举）
     */
    @TableField("NodeType")
    private Integer nodeType;

    /**
     * 节点ID
     */
    @TableField("NodeID")
    private Long nodeId;

    /**
     * 父级节点ID
     */
    @TableField("ParentID")
    private Long parentId;

    /**
     * 节点名
     */
    @TableField("NodeName")
    private String nodeName;

    /**
     * CardVoucherRuleV2表ID
     */
    @TableField("RuleID")
    private Long ruleID;

    /**
     * CouponRule表ID（券中心模板表主键，用于多券渠道路由）
     */
    @TableField("CCRuleID")
    private Long ccRuleID;

    /**
     * 核销规则版本ID
     * 仅可核销方（OrgType=2）才有值，是 VerificationRule 表的主键，
     * 关联 CardVoucherRuleV2.VerifiRuleVersionID
     */
    @TableField("VrID")
    private Long vrID;

    /**
     * 已选择（true表示用户真实选择的节点，false表示关联父级节点）
     * 也即是用户选择了一个三级节点，这里会有一级、二级、三级共三条数据，其中一级和二级是false，三级是true（这样设计是为了包含显示）
     */
    @TableField("Selected")
    private Boolean selected;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    public CardVoucherRuleOrg() {
        vrID=0L;
    }
}
