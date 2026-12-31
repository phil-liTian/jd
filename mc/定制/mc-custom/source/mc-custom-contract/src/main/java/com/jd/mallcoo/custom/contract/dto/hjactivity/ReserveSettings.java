package com.jd.mallcoo.custom.contract.dto.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;
import java.util.List;

public class ReserveSettings {

    @ApiModelProperty(value = "预约须知")
    private String reservationDes; // 预约须知
    @ApiModelProperty(value = "可提前预约活动的天数")
    private int daysAllowedForReservation; // 可提前预约活动的天数
    @ApiModelProperty(value = "每日放开新一天的预约时间")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime dailyStartTime; // 每日放开新一天的预约时间
    @ApiModelProperty(value = "每场次开始前停止预约")
    private int latestReserveTime; // 每场次开始前停止预约

    // 场次设置
    @ApiModelProperty(value = "场次设置")
    private List<SessionSettingDTO> sessionSettings; // 场次时间和最大预约人数的设置

    @ApiModelProperty(value = "是否允许员工线下代取号")
    private boolean allowOffline;

    @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
    private boolean enableNoShowPenalty;

    @ApiModelProperty(value = "累积多少个月内计算未入场")
    private int noShowPenaltyMoths;

    @ApiModelProperty(value = "未到场次数")
    private int noShowLimit; // 预约未到场取消预约资格的次数限制

    @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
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

    public List<SessionSettingDTO> getSessionSettings() {
        return sessionSettings;
    }

    public void setSessionSettings(List<SessionSettingDTO> sessionSettings) {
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
