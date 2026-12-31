package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class BonusActivityRuleInfoDTO {
    /**
     * 倍率
     */
    @ApiModelProperty(value = "倍率")
    public BigDecimal multiple;

    /**
     * 获得积分(倍率计算之后的数值)
     */
    @ApiModelProperty(value = "获得积分(倍率计算之后的数值)")
    public BigDecimal bonus;

    /**
     * 消费活动积分规则ID
     */
    @ApiModelProperty(value = "消费活动积分规则ID")
    public Long mBonusActivityRuleId;

    /**
     * 规则名称
     */
    @ApiModelProperty(value = "规则名称")
    public String ruleName;


    /**
     * 是否叠加
     */
    @ApiModelProperty(value = "是否叠加")
    public Boolean enjoyAlone;

    /**
     * 活动积分清零时间
     */
    @ApiModelProperty(value = "活动积分清零时间")
    public Integer activityClearTimeType;

    /**
     * 清零时间
     */
    @ApiModelProperty(value = "清零时间")
    public LocalDateTime bonusClearTime;


    /**
     * 每人额外赠送积分最大值
     */
    @ApiModelProperty(value = "每人额外赠送积分最大值")
    public BigDecimal additionalGiveBonusMax;


    /**
     * 基础积分
     */
    @ApiModelProperty(value = "基础积分")
    public BigDecimal basicsBonus;


    /**
     * 额外积分
     */
    @ApiModelProperty(value = "额外积分")
    public BigDecimal additionalBonus;

    /**
     * 积分类型 ：1代表基础积分，2代表活动积分
     */
    @ApiModelProperty(value = "积分类型 ：1代表基础积分，2代表活动积分")
    public Integer bonusType;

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
