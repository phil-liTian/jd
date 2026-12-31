package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

import java.time.LocalDateTime;

public class ParkingExtenssion {
    /**
     * 是否支持支付宝免密支付
     */
    private boolean allowNoSecPay;

    /**
     * 是否支持微信免密支付
     */
    private boolean allowWxNoSecPay;

    /**
     * 是否允许招行无感停车
     */
    private boolean allowCmbNoSecPay;

    /**
     * 是否允许京东无感停车
     */
    private boolean allowJdNoSecPay;

    /**
     * 是否使用微信免密支付
     */
    private boolean canUseWxSecPay;

    /**
     * 车牌号
     */
    private String carNumber;

    /**
     * 支付宝车场ID
     */
    private String aliParkingId;

    /**
     * 猫酷车场ID
     */
    private String parkingId;

    /**
     * 计费时长
     */
    private int chargingTime;

    /**
     * 京东代扣协议号
     */
    private String jdNoSecAgrNo;

    /**
     * 停车地点
     */
    private String parkPlace;

    /**
     * 车牌颜色
     */
    private String plateColor;

    /**
     * 停车场名称
     */
    private String parkingName;

    /**
     * 停车场设备id
     */
    private String deviceId;

    /**
     * 停车入场Id
     */
    private String parkingEntryId;

    /**
     * 入场时间
     */
    private LocalDateTime startTime;

    /**
     * 出场时间
     */
    private LocalDateTime endTime;

    /**
     * 是否支持微信支付分免密支付
     */
    private boolean allowWxPointNosecPay;

    /**
     * 是否能使用微信支付分免密支付
     */
    private boolean canUseWxPointNosecPay;

    /**
     * 支付宝进场流水号
     */
    private String aliSerialNo;

    /**
     * 猫酷车牌颜色，后续车牌颜色统一使用这个字段
     * 0:none
     * 1:蓝
     * 1：绿
     * 2：黄
     * 3：白
     * 4：黑
     */
    private Integer plateColorType;

    public boolean isAllowNoSecPay() {
        return allowNoSecPay;
    }

    public void setAllowNoSecPay(boolean allowNoSecPay) {
        this.allowNoSecPay = allowNoSecPay;
    }

    public boolean isAllowWxNoSecPay() {
        return allowWxNoSecPay;
    }

    public void setAllowWxNoSecPay(boolean allowWxNoSecPay) {
        this.allowWxNoSecPay = allowWxNoSecPay;
    }

    public boolean isAllowCmbNoSecPay() {
        return allowCmbNoSecPay;
    }

    public void setAllowCmbNoSecPay(boolean allowCmbNoSecPay) {
        this.allowCmbNoSecPay = allowCmbNoSecPay;
    }

    public boolean isAllowJdNoSecPay() {
        return allowJdNoSecPay;
    }

    public void setAllowJdNoSecPay(boolean allowJdNoSecPay) {
        this.allowJdNoSecPay = allowJdNoSecPay;
    }

    public boolean isCanUseWxSecPay() {
        return canUseWxSecPay;
    }

    public void setCanUseWxSecPay(boolean canUseWxSecPay) {
        this.canUseWxSecPay = canUseWxSecPay;
    }

    public String getCarNumber() {
        return carNumber;
    }

    public void setCarNumber(String carNumber) {
        this.carNumber = carNumber;
    }

    public String getAliParkingId() {
        return aliParkingId;
    }

    public void setAliParkingId(String aliParkingId) {
        this.aliParkingId = aliParkingId;
    }

    public String getParkingId() {
        return parkingId;
    }

    public void setParkingId(String parkingId) {
        this.parkingId = parkingId;
    }

    public int getChargingTime() {
        return chargingTime;
    }

    public void setChargingTime(int chargingTime) {
        this.chargingTime = chargingTime;
    }

    public String getJdNoSecAgrNo() {
        return jdNoSecAgrNo;
    }

    public void setJdNoSecAgrNo(String jdNoSecAgrNo) {
        this.jdNoSecAgrNo = jdNoSecAgrNo;
    }

    public String getParkPlace() {
        return parkPlace;
    }

    public void setParkPlace(String parkPlace) {
        this.parkPlace = parkPlace;
    }

    public String getPlateColor() {
        return plateColor;
    }

    public void setPlateColor(String plateColor) {
        this.plateColor = plateColor;
    }

    public String getParkingName() {
        return parkingName;
    }

    public void setParkingName(String parkingName) {
        this.parkingName = parkingName;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public String getParkingEntryId() {
        return parkingEntryId;
    }

    public void setParkingEntryId(String parkingEntryId) {
        this.parkingEntryId = parkingEntryId;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public boolean isAllowWxPointNosecPay() {
        return allowWxPointNosecPay;
    }

    public void setAllowWxPointNosecPay(boolean allowWxPointNosecPay) {
        this.allowWxPointNosecPay = allowWxPointNosecPay;
    }

    public boolean isCanUseWxPointNosecPay() {
        return canUseWxPointNosecPay;
    }

    public void setCanUseWxPointNosecPay(boolean canUseWxPointNosecPay) {
        this.canUseWxPointNosecPay = canUseWxPointNosecPay;
    }

    public String getAliSerialNo() {
        return aliSerialNo;
    }

    public void setAliSerialNo(String aliSerialNo) {
        this.aliSerialNo = aliSerialNo;
    }

    public Integer getPlateColorType() {
        return plateColorType;
    }

    public void setPlateColorType(Integer plateColorType) {
        this.plateColorType = plateColorType;
    }
}
