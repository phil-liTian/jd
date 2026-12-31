package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 积分订单化表
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
@TableName("bonus_order")
public class BonusOrder implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 清零规则ID from清零规则表ID
     */
    @TableField("bonus_clear_rule_id")
    private Long bonusClearRuleId;

    /**
     * 清零规则版本
     */
    @TableField("bonus_Clear_rule_version")
    private Long bonusClearRuleVersion;

    /**
     * 过期时间
     */
    @TableField("expire_time")
    private LocalDateTime expireTime;

    /**
     * 计算积分的截止时间
     */
    @TableField("clear_end_time")
    private LocalDateTime clearEndTime;

    /**
     * 对应使用活动积分产生时间
     */
    @TableField("active_produce_bonus_time")
    private LocalDateTime activeProduceBonusTime;

    /**
     * 对应扣减产生时间
     */
    @TableField("use_time")
    private LocalDateTime useTime;

    /**
     * 对应使用积分的积分动作
     */
    @TableField("produce_bonus_action")
    private Integer produceBonusAction;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 会员池ID from business id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 积分池ID from businesspool id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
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
     * 卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 手机号
     */
    @TableField("mobile")
    private String mobile;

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

    /**
     * 对应使用积分的ID
     */
    @TableField("product_bonus_history_user_id")
    private Long productBonusHistoryUserId;

    /**
     * 对应使用积分ProjectID
     */
    @TableField("produce_project_id")
    private Long produceProjectId;

    /**
     * 对应使用积分
     */
    @TableField("produce_bonus")
    private BigDecimal produceBonus;

    /**
     * 对应使用积分类型 1代表基础积分，2代表活动积分
     */
    @TableField("produce_bonus_type")
    private Integer produceBonusType;

    /**
     * 描述
     */
    @TableField("biz_desc")
    private String bizDesc;

    /**
     * 对应扣减积分的ProjectID
     */
    @TableField("consume_project_id")
    private Long consumeProjectId;

    /**
     * 对应扣减积分
     */
    @TableField("consume_bonus")
    private BigDecimal consumeBonus;

    /**
     * 扣减积分动作名称
     */
    @TableField("consume_action_name")
    private String consumeActionName;

    /**
     * 扣减积分动作
     */
    @TableField("consume_bonus_action")
    private Integer consumeBonusAction;

    /**
     * 扣减积分对应积分变更记录ID
     */
    @TableField("bonus_history_user_id")
    private Long bonusHistoryUserId;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getBonusClearRuleId() {
        return bonusClearRuleId;
    }

    public void setBonusClearRuleId(Long bonusClearRuleId) {
        this.bonusClearRuleId = bonusClearRuleId;
    }

    public Long getBonusClearRuleVersion() {
        return bonusClearRuleVersion;
    }

    public void setBonusClearRuleVersion(Long bonusClearRuleVersion) {
        this.bonusClearRuleVersion = bonusClearRuleVersion;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public LocalDateTime getClearEndTime() {
        return clearEndTime;
    }

    public void setClearEndTime(LocalDateTime clearEndTime) {
        this.clearEndTime = clearEndTime;
    }

    public LocalDateTime getActiveProduceBonusTime() {
        return activeProduceBonusTime;
    }

    public void setActiveProduceBonusTime(LocalDateTime activeProduceBonusTime) {
        this.activeProduceBonusTime = activeProduceBonusTime;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public Integer getProduceBonusAction() {
        return produceBonusAction;
    }

    public void setProduceBonusAction(Integer produceBonusAction) {
        this.produceBonusAction = produceBonusAction;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public Long getProductBonusHistoryUserId() {
        return productBonusHistoryUserId;
    }

    public void setProductBonusHistoryUserId(Long productBonusHistoryUserId) {
        this.productBonusHistoryUserId = productBonusHistoryUserId;
    }

    public Long getProduceProjectId() {
        return produceProjectId;
    }

    public void setProduceProjectId(Long produceProjectId) {
        this.produceProjectId = produceProjectId;
    }

    public BigDecimal getProduceBonus() {
        return produceBonus;
    }

    public void setProduceBonus(BigDecimal produceBonus) {
        this.produceBonus = produceBonus;
    }

    public Integer getProduceBonusType() {
        return produceBonusType;
    }

    public void setProduceBonusType(Integer produceBonusType) {
        this.produceBonusType = produceBonusType;
    }

    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }

    public Long getConsumeProjectId() {
        return consumeProjectId;
    }

    public void setConsumeProjectId(Long consumeProjectId) {
        this.consumeProjectId = consumeProjectId;
    }

    public BigDecimal getConsumeBonus() {
        return consumeBonus;
    }

    public void setConsumeBonus(BigDecimal consumeBonus) {
        this.consumeBonus = consumeBonus;
    }

    public String getConsumeActionName() {
        return consumeActionName;
    }

    public void setConsumeActionName(String consumeActionName) {
        this.consumeActionName = consumeActionName;
    }

    public Integer getConsumeBonusAction() {
        return consumeBonusAction;
    }

    public void setConsumeBonusAction(Integer consumeBonusAction) {
        this.consumeBonusAction = consumeBonusAction;
    }

    public Long getBonusHistoryUserId() {
        return bonusHistoryUserId;
    }

    public void setBonusHistoryUserId(Long bonusHistoryUserId) {
        this.bonusHistoryUserId = bonusHistoryUserId;
    }

    @Override
    public String toString() {
        return "BonusOrder{" +
                "id=" + id +
                ", bonusClearRuleId=" + bonusClearRuleId +
                ", bonusClearRuleVersion=" + bonusClearRuleVersion +
                ", expireTime=" + expireTime +
                ", clearEndTime=" + clearEndTime +
                ", activeProduceBonusTime=" + activeProduceBonusTime +
                ", useTime=" + useTime +
                ", produceBonusAction=" + produceBonusAction +
                ", groupId=" + groupId +
                ", memberPoolId=" + memberPoolId +
                ", bonusPoolId=" + bonusPoolId +
                ", projectId=" + projectId +
                ", userId=" + userId +
                ", memberId=" + memberId +
                ", cardNo=" + cardNo +
                ", mobile=" + mobile +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", productBonusHistoryUserId=" + productBonusHistoryUserId +
                ", produceProjectId=" + produceProjectId +
                ", produceBonus=" + produceBonus +
                ", produceBonusType=" + produceBonusType +
                ", bizDesc=" + bizDesc +
                ", consumeProjectId=" + consumeProjectId +
                ", consumeBonus=" + consumeBonus +
                ", consumeActionName=" + consumeActionName +
                ", consumeBonusAction=" + consumeBonusAction +
                ", bonusHistoryUserId=" + bonusHistoryUserId +
                "}";
    }
}
