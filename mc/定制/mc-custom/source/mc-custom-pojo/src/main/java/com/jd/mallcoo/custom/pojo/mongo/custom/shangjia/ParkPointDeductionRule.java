package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 尚嘉中心 车场积分抵扣规则
 */
@Document(collection = "ParkPointDeductionRule")
public class ParkPointDeductionRule extends BaseMallIdEntity {

    /**
     * 规则编号
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    /**
     * 规则状态
     * 1：启用
     * 2：下架
     * 3：删除（）
     */
    @Field(value = "RuleStatus")
    private Integer ruleStatus;

    /**
     * 适用卡等级
     */
    @Field(value = "CardLevel")
    private Integer cardLevel;
    /**
     * 卡名称
     */
    @Field(value = "CardName")
    private String cardName;

    /**
     * 有效期开始时间
     */
    @Field(value = "EffectiveStartTime")
    private LocalDateTime effectiveStartTime;

    /**
     * 有效期结束时间
     */
    @Field(value = "EffectiveEndTime")
    private LocalDateTime effectiveEndTime;

    /**
     * 平日兑换比例(积分)
     */
    @Field(value = "WeekdayIntegral")
    private long weekdayIntegral;
    /**
     * 平日兑换比例(金额)
     */
    @Field(value = "WeekdayAmount")
    private long weekdayAmount;

    /**
     * 平日最小兑换单位
     */
    @Field(value = "WeekdayMinIntegral")
    private Long  weekdayMinIntegral;

    /**
     * 非平日兑换比例(积分)
     */
    @Field(value = "NonWeekdayIntegral")
    private long nonWeekdayIntegral;
    /**
     * 非平日兑换比例(金额)
     */
    @Field(value = "NonWeekdayAmount")
    private long nonWeekdayAmount;

    /**
     * 非平日最小兑换单位
     */
    @Field(value = "NonWeekdayMinIntegral")
    private Long  nonWeekdayMinIntegral;

    /**
     * 每天 最大兑换金额
     */
    @Field(value = "MaxAmount")
    private Long maxAmount;

    /**
     * 单车每天积分消耗次数
     */
    @Field(value = "MaxTimesPerDay")
    private Integer maxTimesPerDay;

    public Integer getRuleStatus() {
        return ruleStatus;
    }

    public void setRuleStatus(Integer ruleStatus) {
        this.ruleStatus = ruleStatus;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public LocalDateTime getEffectiveStartTime() {
        return effectiveStartTime;
    }

    public void setEffectiveStartTime(LocalDateTime effectiveStartTime) {
        this.effectiveStartTime = effectiveStartTime;
    }

    public LocalDateTime getEffectiveEndTime() {
        return effectiveEndTime;
    }

    public void setEffectiveEndTime(LocalDateTime effectiveEndTime) {
        this.effectiveEndTime = effectiveEndTime;
    }

    public long getWeekdayIntegral() {
        return weekdayIntegral;
    }

    public void setWeekdayIntegral(long weekdayIntegral) {
        this.weekdayIntegral = weekdayIntegral;
    }

    public long getWeekdayAmount() {
        return weekdayAmount;
    }

    public void setWeekdayAmount(long weekdayAmount) {
        this.weekdayAmount = weekdayAmount;
    }

    public Long getWeekdayMinIntegral() {
        return weekdayMinIntegral;
    }

    public void setWeekdayMinIntegral(Long weekdayMinIntegral) {
        this.weekdayMinIntegral = weekdayMinIntegral;
    }

    public long getNonWeekdayIntegral() {
        return nonWeekdayIntegral;
    }

    public void setNonWeekdayIntegral(long nonWeekdayIntegral) {
        this.nonWeekdayIntegral = nonWeekdayIntegral;
    }

    public long getNonWeekdayAmount() {
        return nonWeekdayAmount;
    }

    public void setNonWeekdayAmount(long nonWeekdayAmount) {
        this.nonWeekdayAmount = nonWeekdayAmount;
    }

    public Long getNonWeekdayMinIntegral() {
        return nonWeekdayMinIntegral;
    }

    public void setNonWeekdayMinIntegral(Long nonWeekdayMinIntegral) {
        this.nonWeekdayMinIntegral = nonWeekdayMinIntegral;
    }

    public Long getMaxAmount() {
        return maxAmount;
    }

    public void setMaxAmount(Long maxAmount) {
        this.maxAmount = maxAmount;
    }

    public Integer getMaxTimesPerDay() {
        return maxTimesPerDay;
    }

    public void setMaxTimesPerDay(Integer maxTimesPerDay) {
        this.maxTimesPerDay = maxTimesPerDay;
    }
}


