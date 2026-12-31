package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10 16:55
 * @Desc TODO
 */
public class CheckReservationQualificationResponse {
    @ApiModelProperty(value = "用户ID", example = "789012")
    private Long userId;

    @ApiModelProperty(value = "手机号", example = "13909090901")
    private String mobile;

    @ApiModelProperty(value = "会员卡号", example = "13909090901")
    private String cardNo;

    /**
     * 人数限制
     */
    private int personLimitCount;

    @ApiModelProperty(value = "是否可预约", example = "true")
    private boolean canReservation;

    /**
     * 预约时间（未来几天）
     */
    @ApiModelProperty(value = "预约时间（未来几天）", example = "7")
    private int reservationDays;

    /**
     * 单次预约时长（小时）
     */
    @ApiModelProperty(value = "单次预约时长（小时）", example = "2")
    private int reservationDuration;

    /**
     * 预约场次间隔（分钟）
     */
    @ApiModelProperty(value = "预约场次间隔（分钟）", example = "30")
    private int reservationInterval;

    /**
     * 每日可预约开始时段
     */
    @JsonFormat(pattern = "HH:mm")
    @ApiModelProperty(value = "每日可预约开始时段", example = "10:00")
    private LocalTime dailyReservationStartTime;

    /**
     * 每日可预约结束时段
     */
    @JsonFormat(pattern = "HH:mm")
    @ApiModelProperty(value = "每日可预约结束时段", example = "20:00")
    private LocalTime dailyReservationEndTime;

    @ApiModelProperty(value = "会员卡类型ID", example = "1")
    private Integer cardTypeID;

    /**
     * 当前会员卡名称（等级）
     */
    @ApiModelProperty(value = "当前会员卡名称（等级）", example = "黄金会员")
    private String cardTitle;

    /**
     * 预约说明
     */
    @ApiModelProperty(value = "预约说明")
    private String reservationDesc;

    /**
     * 扫码入场距离（米）
     */
    @ApiModelProperty(value = "扫码入场距离（米）")
    private int scanCodeDistance = 2000;

    public int getScanCodeDistance() {
        return scanCodeDistance;
    }

    public void setScanCodeDistance(int scanCodeDistance) {
        this.scanCodeDistance = scanCodeDistance;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public boolean isCanReservation() {
        return canReservation;
    }

    public void setCanReservation(boolean canReservation) {
        this.canReservation = canReservation;
    }

    public int getReservationDays() {
        return reservationDays;
    }

    public void setReservationDays(int reservationDays) {
        this.reservationDays = reservationDays;
    }

    public int getReservationDuration() {
        return reservationDuration;
    }

    public void setReservationDuration(int reservationDuration) {
        this.reservationDuration = reservationDuration;
    }

    public int getReservationInterval() {
        return reservationInterval;
    }

    public void setReservationInterval(int reservationInterval) {
        this.reservationInterval = reservationInterval;
    }

    public LocalTime getDailyReservationStartTime() {
        return dailyReservationStartTime;
    }

    public void setDailyReservationStartTime(LocalTime dailyReservationStartTime) {
        this.dailyReservationStartTime = dailyReservationStartTime;
    }

    public LocalTime getDailyReservationEndTime() {
        return dailyReservationEndTime;
    }

    public void setDailyReservationEndTime(LocalTime dailyReservationEndTime) {
        this.dailyReservationEndTime = dailyReservationEndTime;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }

    public int getPersonLimitCount() {
        return personLimitCount;
    }

    public void setPersonLimitCount(int personLimitCount) {
        this.personLimitCount = personLimitCount;
    }
}
