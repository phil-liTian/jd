package com.jd.mallcoo.custom.contract.request.zhgjt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

/**
 * 新增消费记录请求
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
public class AddFuelConsumptionRecordRequest extends BaseMallIDRequest {
    /**
     * 加油订单号
     */
    @JsonProperty("RefuelOrderNo")
    private String refuelOrderNo;
    
    /**
     * 油品
     */
    @JsonProperty("OilType")
    private String oilType;
    
    /**
     * 油品单价
     */
    @JsonProperty("OilUnitPrice")
    private String oilUnitPrice;
    
    /**
     * 枪号
     */
    @JsonProperty("GunNo")
    private String gunNo;
    
    /**
     * 升数
     */
    @JsonProperty("Liter")
    private String liter;
    
    /**
     * 加油订单时间
     */
    @JsonProperty("RefuelOrderTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refuelOrderTime;
    
    /**
     * 用户手机号
     */
    @JsonProperty("UserMobile")
    private String userMobile;
    
    /**
     * 用户名称
     */
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 加油金额
     */
    @JsonProperty("RefuelAmount")
    private String refuelAmount;
    
    /**
     * 实付款
     */
    @JsonProperty("ActualPayment")
    private String actualPayment;
    
    /**
     * 加油站站点
     */
    @JsonProperty("GasStation")
    private String gasStation;

    public String getRefuelOrderNo() {
        return refuelOrderNo;
    }

    public void setRefuelOrderNo(String refuelOrderNo) {
        this.refuelOrderNo = refuelOrderNo;
    }

    public String getOilType() {
        return oilType;
    }

    public void setOilType(String oilType) {
        this.oilType = oilType;
    }

    public String getOilUnitPrice() {
        return oilUnitPrice;
    }

    public void setOilUnitPrice(String oilUnitPrice) {
        this.oilUnitPrice = oilUnitPrice;
    }

    public String getGunNo() {
        return gunNo;
    }

    public void setGunNo(String gunNo) {
        this.gunNo = gunNo;
    }

    public String getLiter() {
        return liter;
    }

    public void setLiter(String liter) {
        this.liter = liter;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getRefuelAmount() {
        return refuelAmount;
    }

    public void setRefuelAmount(String refuelAmount) {
        this.refuelAmount = refuelAmount;
    }

    public String getActualPayment() {
        return actualPayment;
    }

    public void setActualPayment(String actualPayment) {
        this.actualPayment = actualPayment;
    }

    public String getGasStation() {
        return gasStation;
    }

    public void setGasStation(String gasStation) {
        this.gasStation = gasStation;
    }

    public LocalDateTime getRefuelOrderTime() {
        return refuelOrderTime;
    }

    public void setRefuelOrderTime(LocalDateTime refuelOrderTime) {
        this.refuelOrderTime = refuelOrderTime;
    }
}