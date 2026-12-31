package com.jd.mallcoo.crm.domain;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class ConsBonusLimitRuleEntity {
    /**
     * 规则ID
     */
    private Long id;

    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 积分池ID
     */
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    private Long projectId;
    /**
     * 规则层级,1:代表商场，2:代表业态，3代表商户
     */
    private Integer ruleType;


    /**
     * 业务ID-业态商户ID
     */
    private Long bizId;

    /**
     * 会员卡ID
     */
    private Long memberCardConfigId;

    /**
     * 每自然日金额（元）上限
     */
    private BigDecimal amountDayMax;

    /**
     * 每自然日积分上限
     */
    private BigDecimal bonusDayMax;

    /**
     * 每自然日次数上限
     */
    private BigDecimal frequencyDayMax;

    /**
     * 每自然月金额（元）上限
     */
    private BigDecimal amountMonthMax;

    /**
     * 每自然月积分上限
     */
    private BigDecimal bonusMonthMax;

    /**
     * 每自然月次数上限
     */
    private BigDecimal frequencyMonthMax;

    /**
     * 每自然年金额（元）上限
     */
    private BigDecimal amountYearMax;

    /**
     * 每自然年积分上限
     */
    private BigDecimal bonusYearMax;

    /**
     * 每自然年次数上限
     */
    private BigDecimal frequencyYearMax;

    /**
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    private Integer bonusRiskSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    private Integer consBonusLimitSetting;

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
    }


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

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public Long getBizId() {
        return bizId;
    }

    public void setBizId(Long bizId) {
        this.bizId = bizId;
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

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }
}
