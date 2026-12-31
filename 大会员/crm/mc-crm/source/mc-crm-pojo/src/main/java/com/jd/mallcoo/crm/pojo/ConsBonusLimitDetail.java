package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;

import java.math.BigDecimal;
import java.time.LocalDateTime;
/**
 * <p>
 * 消费积分上限会员卡级限制规则表
 * </p>
 *
 * @author zzc
 * @since 2024-05-09
 */
@TableName("cons_bonus_limit_detail")
public class ConsBonusLimitDetail implements Serializable {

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
     * 积分池ID
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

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
    @TableField("update_time")
    private LocalDateTime updateTime;

    /**
     * 最后更新时间
     */
    @TableField("latest_time")
    private LocalDateTime latestTime;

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
     * 规则ID from cons_bonus_limit_rule id
     */
    @TableField("rule_id")
    private Long ruleId;

    /**
     * 会员卡ID
     */
    @TableField("member_card_config_id")
    private Long memberCardConfigId;

    /**
     * 每自然日金额（元）上限
     */
    @TableField("amount_day_max")
    private BigDecimal amountDayMax;

    /**
     * 每自然日积分上限
     */
    @TableField("bonus_day_max")
    private BigDecimal bonusDayMax;

    /**
     * 每自然日次数上限
     */
    @TableField("frequency_day_max")
    private BigDecimal frequencyDayMax;

    /**
     * 每自然月金额（元）上限
     */
    @TableField("amount_month_max")
    private BigDecimal amountMonthMax;

    /**
     * 每自然月积分上限
     */
    @TableField("bonus_month_max")
    private BigDecimal bonusMonthMax;

    /**
     * 每自然月次数上限
     */
    @TableField("frequency_month_max")
    private BigDecimal frequencyMonthMax;

    /**
     * 每自然年金额（元）上限
     */
    @TableField("amount_year_max")
    private BigDecimal amountYearMax;

    /**
     * 每自然年积分上限
     */
    @TableField("bonus_year_max")
    private BigDecimal bonusYearMax;

    /**
     * 每自然年次数上限
     */
    @TableField("frequency_year_max")
    private BigDecimal frequencyYearMax;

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
    public LocalDateTime getLatestTime() {
        return latestTime;
    }

    public void setLatestTime(LocalDateTime latestTime) {
        this.latestTime = latestTime;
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
    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }
    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }
    public BigDecimal getAmountDayMax() {
        return amountDayMax;
    }

    public void setAmountDayMax(BigDecimal amountDayMax) {
        this.amountDayMax = amountDayMax;
    }
    public BigDecimal getBonusDayMax() {
        return bonusDayMax;
    }

    public void setBonusDayMax(BigDecimal bonusDayMax) {
        this.bonusDayMax = bonusDayMax;
    }
    public BigDecimal getFrequencyDayMax() {
        return frequencyDayMax;
    }

    public void setFrequencyDayMax(BigDecimal frequencyDayMax) {
        this.frequencyDayMax = frequencyDayMax;
    }
    public BigDecimal getAmountMonthMax() {
        return amountMonthMax;
    }

    public void setAmountMonthMax(BigDecimal amountMonthMax) {
        this.amountMonthMax = amountMonthMax;
    }
    public BigDecimal getBonusMonthMax() {
        return bonusMonthMax;
    }

    public void setBonusMonthMax(BigDecimal bonusMonthMax) {
        this.bonusMonthMax = bonusMonthMax;
    }
    public BigDecimal getFrequencyMonthMax() {
        return frequencyMonthMax;
    }

    public void setFrequencyMonthMax(BigDecimal frequencyMonthMax) {
        this.frequencyMonthMax = frequencyMonthMax;
    }
    public BigDecimal getAmountYearMax() {
        return amountYearMax;
    }

    public void setAmountYearMax(BigDecimal amountYearMax) {
        this.amountYearMax = amountYearMax;
    }
    public BigDecimal getBonusYearMax() {
        return bonusYearMax;
    }

    public void setBonusYearMax(BigDecimal bonusYearMax) {
        this.bonusYearMax = bonusYearMax;
    }
    public BigDecimal getFrequencyYearMax() {
        return frequencyYearMax;
    }

    public void setFrequencyYearMax(BigDecimal frequencyYearMax) {
        this.frequencyYearMax = frequencyYearMax;
    }

    @Override
    public String toString() {
        return "ConsBonusLimitDetail{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", bonusPoolId=" + bonusPoolId +
            ", projectId=" + projectId +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", latestTime=" + latestTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
            ", ruleId=" + ruleId +
            ", memberCardConfigId=" + memberCardConfigId +
            ", amountDayMax=" + amountDayMax +
            ", bonusDayMax=" + bonusDayMax +
            ", frequencyDayMax=" + frequencyDayMax +
            ", amountMonthMax=" + amountMonthMax +
            ", bonusMonthMax=" + bonusMonthMax +
            ", frequencyMonthMax=" + frequencyMonthMax +
            ", amountYearMax=" + amountYearMax +
            ", bonusYearMax=" + bonusYearMax +
            ", frequencyYearMax=" + frequencyYearMax +
        "}";
    }
}
