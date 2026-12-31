package com.jd.mallcoo.crm.message.model;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class BonusActivityRuleInfoEvent {
    /**
     * 倍率
     */
    private BigDecimal multiple;

    /**
     * 获得积分(倍率计算之后的数值)
     */
    private BigDecimal bonus;

    /**
     * 消费活动积分规则ID
     */
    private Long mBonusActivityRuleId;

    /**
     * 规则名称
     */
    private String ruleName;


    /**
     * 是否叠加
     */
    private Boolean enjoyAlone;

    /**
     * 活动积分清零时间
     */
    private Integer activityClearTimeType;

    /**
     * 清零时间
     */
    private LocalDateTime bonusClearTime;


    /**
     * 每人额外赠送积分最大值
     */
    private BigDecimal additionalGiveBonusMax;


    /**
     * 基础积分
     */
    private BigDecimal basicsBonus;


    /**
     * 额外积分
     */
    private BigDecimal additionalBonus;

    /**
     * 积分类型 ：1代表基础积分，2代表活动积分
     */
    private Integer bonusType;

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Long getmBonusActivityRuleId() {
        return mBonusActivityRuleId;
    }

    public void setmBonusActivityRuleId(Long mBonusActivityRuleId) {
        this.mBonusActivityRuleId = mBonusActivityRuleId;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Boolean getEnjoyAlone() {
        return enjoyAlone;
    }

    public void setEnjoyAlone(Boolean enjoyAlone) {
        this.enjoyAlone = enjoyAlone;
    }

    public Integer getActivityClearTimeType() {
        return activityClearTimeType;
    }

    public void setActivityClearTimeType(Integer activityClearTimeType) {
        this.activityClearTimeType = activityClearTimeType;
    }

    public LocalDateTime getBonusClearTime() {
        return bonusClearTime;
    }

    public void setBonusClearTime(LocalDateTime bonusClearTime) {
        this.bonusClearTime = bonusClearTime;
    }

    public BigDecimal getAdditionalGiveBonusMax() {
        return additionalGiveBonusMax;
    }

    public void setAdditionalGiveBonusMax(BigDecimal additionalGiveBonusMax) {
        this.additionalGiveBonusMax = additionalGiveBonusMax;
    }

    public BigDecimal getBasicsBonus() {
        return basicsBonus;
    }

    public void setBasicsBonus(BigDecimal basicsBonus) {
        this.basicsBonus = basicsBonus;
    }

    public BigDecimal getAdditionalBonus() {
        return additionalBonus;
    }

    public void setAdditionalBonus(BigDecimal additionalBonus) {
        this.additionalBonus = additionalBonus;
    }

    public Integer getBonusType() {
        return bonusType;
    }

    public void setBonusType(Integer bonusType) {
        this.bonusType = bonusType;
    }
}
