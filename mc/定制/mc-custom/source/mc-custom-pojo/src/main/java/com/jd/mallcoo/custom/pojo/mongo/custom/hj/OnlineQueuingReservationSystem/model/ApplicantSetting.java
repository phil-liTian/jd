package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 申请人设置
 */
public class ApplicantSetting {

    /**
     * 是否开启申请人次数限制
     */
    @Field(value = "EnableLimitFrequency")
    private boolean enableLimitFrequency;

    /**
     * 每日次数限制
     */
    @Field(value = "LimitFrequency")
    private int limitFrequency;


    /**
     * 是否开启申请人数限制
     */
    @Field(value = "EnableLimitNumber")
    private boolean enableLimitNumber;

    /**
     * 频繁预约未到场禁止取号的月数
     */
    @Field(value = "LimitNumber")
    private int limitNumber;

    public boolean isEnableLimitFrequency() {
        return enableLimitFrequency;
    }

    public void setEnableLimitFrequency(boolean enableLimitFrequency) {
        this.enableLimitFrequency = enableLimitFrequency;
    }

    public int getLimitFrequency() {
        return limitFrequency;
    }

    public void setLimitFrequency(int limitFrequency) {
        this.limitFrequency = limitFrequency;
    }

    public boolean isEnableLimitNumber() {
        return enableLimitNumber;
    }

    public void setEnableLimitNumber(boolean enableLimitNumber) {
        this.enableLimitNumber = enableLimitNumber;
    }

    public int getLimitNumber() {
        return limitNumber;
    }

    public void setLimitNumber(int limitNumber) {
        this.limitNumber = limitNumber;
    }
}