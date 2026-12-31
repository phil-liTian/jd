package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 排队设置
 */
public class QueueSystemConfig {
    /**
     * 排队须知
     */
    @Field(value = "QueueDes")
    private String queueDes;

    /**
     * 排队提示文案
     */
    @Field(value = "Remark")
    private String remark;

    /**
     * 超时过号时效
     */
    @Field(value = "CallAheadTime")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    /**
     * 超前叫号
     */
    @Field(value = "AdvanceCall")
    private Integer advanceCall;//提前几位发送到号通知

    /**
     * 是否开启超前叫号倒计时
     */
    @Field(value = "AllowAdvance")
    private boolean allowAdvance;

    /**
     * 是否允许员工线下代取号
     */
    @Field(value = "AllowOffline")
    private boolean allowOffline;

    /**
     * 是否开启排队未入场惩罚的开关
     */
    @Field(value = "EnableNoShowPenalty")
    private boolean enableNoShowPenalty;

    /**
     * 累积多少个月内计算未入场
     */
    @Field(value = "NoShowPenaltyMoths")
    private int noShowPenaltyMoths;

    /**
     * 未到场次数
     */
    @Field(value = "NoShowLimit")
    private int noShowLimit; // 预约未到场取消预约资格的次数限制

    /**
     * 频繁预约未到场禁止取号的月数
     */
    @Field(value = "NoShowPenaltyDurationMonths")
    private int noShowPenaltyDurationMonths;

    public boolean isAllowAdvance() {
        return allowAdvance;
    }

    public void setAllowAdvance(boolean allowAdvance) {
        this.allowAdvance = allowAdvance;
    }

    public Integer getAdvanceCall() {
        return advanceCall;
    }

    public void setAdvanceCall(Integer advanceCall) {
        this.advanceCall = advanceCall;
    }

    public String getQueueDes() {
        return queueDes;
    }

    public void setQueueDes(String queueDes) {
        this.queueDes = queueDes;
    }

    public int getCallAheadTime() {
        return callAheadTime;
    }

    public void setCallAheadTime(int callAheadTime) {
        this.callAheadTime = callAheadTime;
    }

    public boolean isAllowOffline() {
        return allowOffline;
    }

    public void setAllowOffline(boolean allowOffline) {
        this.allowOffline = allowOffline;
    }

    public boolean isEnableNoShowPenalty() {
        return enableNoShowPenalty;
    }

    public void setEnableNoShowPenalty(boolean enableNoShowPenalty) {
        this.enableNoShowPenalty = enableNoShowPenalty;
    }

    public int getNoShowPenaltyMoths() {
        return noShowPenaltyMoths;
    }

    public void setNoShowPenaltyMoths(int noShowPenaltyMoths) {
        this.noShowPenaltyMoths = noShowPenaltyMoths;
    }

    public int getNoShowLimit() {
        return noShowLimit;
    }

    public void setNoShowLimit(int noShowLimit) {
        this.noShowLimit = noShowLimit;
    }

    public int getNoShowPenaltyDurationMonths() {
        return noShowPenaltyDurationMonths;
    }

    public void setNoShowPenaltyDurationMonths(int noShowPenaltyDurationMonths) {
        this.noShowPenaltyDurationMonths = noShowPenaltyDurationMonths;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
