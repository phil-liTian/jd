package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-07-29
 */
public class ExchangeLimit {
    /**
     * 每日限购
     */
    @Field("LimitDay")
    private long limitDay;
    /**
     * 每人限购
     */
    @Field("LimitPerson")
    private long limitPerson;

    /**
     * 每人每日限购
     */
    @Field("LimitPersonByDay")
    private long limitPersonByDay;

    /**
     * 是否自定义月份配置
     */
    @Field("IsCustomMonthConfig")
    private boolean hasCustomMonthConfig;
    /**
     * 投放时间
     */
    @Field("PutInTime")
    private LocalDateTime putInTime;

    /**
     * 月份
     */
    @Field("MonthInterval")
    private  int monthInterval;

    /**
     * 上限
     */
    @Field("MonthlyLimit")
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
