package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalTime;
import java.util.List;

/**
 * 预约设置 去除预约功能
 * 已废弃
 */
@Deprecated
public class ReserveSettings {
    @Field(value = "ReservationDes")
    private String reservationDes; // 预约须知
    @Field(value = "DaysAllowedForReservation")
    private int daysAllowedForReservation; // 可提前预约活动的天数
    @Field(value = "DailyStartTime")
    private LocalTime dailyStartTime; // 每日放开新一天的预约时间
    @Field(value = "LatestReserveTime")
    private int latestReserveTime; // 每场次开始前停止预约

    // 场次设置
    @Field(value = "SessionSettings")
    private List<SessionSetting> sessionSettings; // 场次时间和最大预约人数的设置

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

    public String getReservationDes() {
        return reservationDes;
    }

    public void setReservationDes(String reservationDes) {
        this.reservationDes = reservationDes;
    }

    public int getDaysAllowedForReservation() {
        return daysAllowedForReservation;
    }

    public void setDaysAllowedForReservation(int daysAllowedForReservation) {
        this.daysAllowedForReservation = daysAllowedForReservation;
    }

    public LocalTime getDailyStartTime() {
        return dailyStartTime;
    }

    public void setDailyStartTime(LocalTime dailyStartTime) {
        this.dailyStartTime = dailyStartTime;
    }

    public int getLatestReserveTime() {
        return latestReserveTime;
    }

    public void setLatestReserveTime(int latestReserveTime) {
        this.latestReserveTime = latestReserveTime;
    }

    public List<SessionSetting> getSessionSettings() {
        return sessionSettings;
    }

    public void setSessionSettings(List<SessionSetting> sessionSettings) {
        this.sessionSettings = sessionSettings;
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
}
