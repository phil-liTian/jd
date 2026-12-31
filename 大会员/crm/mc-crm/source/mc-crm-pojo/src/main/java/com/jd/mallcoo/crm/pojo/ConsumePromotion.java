package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 消费优惠表
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + project_id + biz_status + trade_id
 */
@TableName("consume_promotion")
public class ConsumePromotion implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 会员ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 积分ID
     */
    @TableField("bonus_id")
    private Long bonusId;

    /**
     * 内部交易编号
     */
    @TableField("trade_id")
    private String tradeId;

    /**
     * 业务关联ID
     */
    @TableField("ref_id")
    private String refId;

    /**
     * 交易流水号
     */
    @TableField("trade_serial_no")
    private String tradeSerialNo;

    /**
     * 交易单号
     */
    @TableField("trade_no")
    private String tradeNo;

    /**
     * 消费单ID
     */
    @TableField("consume_id")
    private Long consumeId;

    /**
     * 优惠类型 0:未配置
     */
    @TableField("promotion_type")
    private Integer promotionType;

    /**
     * 优惠规则编码
     */
    @TableField("rule_no")
    private String ruleNo;

    /**
     * 优惠码
     */
    @TableField("no")
    private String no;

    /**
     * 优惠说明
     */
    @TableField("cp_desc")
    private String cpDesc;

    /**
     * 优惠金额
     */
    @TableField("amount")
    private BigDecimal amount;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
    }
    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }
    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }
    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }
    public Long getConsumeId() {
        return consumeId;
    }

    public void setConsumeId(Long consumeId) {
        this.consumeId = consumeId;
    }
    public Integer getPromotionType() {
        return promotionType;
    }

    public void setPromotionType(Integer promotionType) {
        this.promotionType = promotionType;
    }
    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }
    public String getNo() {
        return no;
    }

    public void setNo(String no) {
        this.no = no;
    }
    public String getCpDesc() {
        return cpDesc;
    }

    public void setCpDesc(String cpDesc) {
        this.cpDesc = cpDesc;
    }
    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }
    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }
    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }
    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    @Override
    public String toString() {
        return "ConsumePromotion{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", projectId=" + projectId +
            ", userId=" + userId +
            ", memberId=" + memberId +
            ", bonusId=" + bonusId +
            ", tradeId=" + tradeId +
            ", refId=" + refId +
            ", tradeSerialNo=" + tradeSerialNo +
            ", tradeNo=" + tradeNo +
            ", consumeId=" + consumeId +
            ", promotionType=" + promotionType +
            ", ruleNo=" + ruleNo +
            ", no=" + no +
            ", cpDesc=" + cpDesc +
            ", amount=" + amount +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
        "}";
    }
}
