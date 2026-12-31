package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
public class ExchangeLimitDto {

    public ExchangeLimitDto(){
         this.monthlyLimit=1;
         this.monthInterval=1;
    }
    /**
     * 每日限购
     */
    @JsonProperty("LimitDay")
    private long limitDay;
    /**
     * 积分
     */
    @JsonProperty("LimitPerson")
    private long limitPerson;
    /**
     * 每人每日限购
     */
    @JsonProperty("LimitPersonByDay")
    private long limitPersonByDay;
    /**
     * 是否自定义月份配置
     */
    @JsonProperty("IsCustomMonthConfig")
    private boolean hasCustomMonthConfig;
    /**
     * 投放时间
     */
    @JsonProperty("PutInTime")
    private LocalDateTime putInTime;

    /**
     * 月份
     */
    @JsonProperty("MonthInterval")
    private  int monthInterval;

    /**
     * 上限
     */
    @JsonProperty("MonthlyLimit")
    private  int monthlyLimit;

    public boolean isHasCustomMonthConfig() {
        return hasCustomMonthConfig;
    }

    public void setHasCustomMonthConfig(boolean hasCustomMonthConfig) {
        this.hasCustomMonthConfig = hasCustomMonthConfig;
    }

    public LocalDateTime getPutInTime() {
        return putInTime;
    }

    public void setPutInTime(LocalDateTime putInTime) {
        this.putInTime = putInTime;
    }

    public int getMonthInterval() {
        return monthInterval;
    }

    public void setMonthInterval(int monthInterval) {
        this.monthInterval = monthInterval;
    }

    public int getMonthlyLimit() {
        return monthlyLimit;
    }

    public void setMonthlyLimit(int monthlyLimit) {
        this.monthlyLimit = monthlyLimit;
    }

    public long getLimitPersonByDay() {
        return limitPersonByDay;
    }

    public void setLimitPersonByDay(long limitPersonByDay) {
        this.limitPersonByDay = limitPersonByDay;
    }

    public long getLimitDay() {
        return limitDay;
    }

    public void setLimitDay(long limitDay) {
        this.limitDay = limitDay;
    }

    public long getLimitPerson() {
        return limitPerson;
    }

    public void setLimitPerson(long limitPerson) {
        this.limitPerson = limitPerson;
    }
}
