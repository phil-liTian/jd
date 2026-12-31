package com.jd.mallcoo.custom.mp.contract.response.shangjia;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ParkPointDeductionRuleModelRes extends BaseDto {

    @ApiModelProperty(value = "规则编号")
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
    @ApiModelProperty(value = "规则状态")
    private Integer ruleStatus;

    /**
     * 适用卡等级
     */
    @ApiModelProperty(value = "适用卡等级")
    private Integer cardLevel;
    /**
     * 卡名称
     */
    @ApiModelProperty(value = "卡名称")
    private String cardName;

    /**
     * 有效期开始时间
     */
    @ApiModelProperty(value = "有效期开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveStartTime;

    /**
     * 有效期结束时间
     */
    @ApiModelProperty(value = "有效期结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveEndTime;

    /**
     * 平日兑换比例(积分)
     */
    @ApiModelProperty(value = "平日兑换比例")
    private long weekdayIntegral;
    /**
     * 平日兑换比例(金额)
     */
    @ApiModelProperty(value = "平日兑换比例")
    private long weekdayAmount;

    /**
     * 平日最小兑换单位
     */
    @ApiModelProperty(value = "平日最小兑换单位")
    private Long  weekdayMinIntegral;

    /**
     * 非平日兑换比例(积分)
     */
    @ApiModelProperty(value = "非平日兑换比例")
    private long nonWeekdayIntegral;
    /**
     * 非平日兑换比例(金额)
     */
    @ApiModelProperty(value = "非平日兑换比例")
    private long nonWeekdayAmount;

    /**
     * 非平日最小兑换单位
     */
    @ApiModelProperty(value = "非平日最小兑换单位")
    private Long  nonWeekdayMinIntegral;

    /**
     * 每天 最大兑换金额
     */
    @ApiModelProperty(value = "最大兑换金额")
    private Long maxAmount;

    /**
     * 单车每天积分消耗次数
     */
    @ApiModelProperty(value = "单车每天积分消耗次数")
    private Integer maxTimesPerDay;

    public Integer getMaxTimesPerDay() {
        return maxTimesPerDay;
    }

    public void setMaxTimesPerDay(Integer maxTimesPerDay) {
        this.maxTimesPerDay = maxTimesPerDay;
    }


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
}
