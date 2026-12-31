package com.jd.mallcoo.custom.mp.contract.dto.zhgjt;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * 消费记录DTO
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
public class FuelConsumptionRecordDto {
    /**
     * 记录ID
     */
    @JsonProperty("Id")
    private Long id;
    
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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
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
    
    /**
     * 状态
     */
    @JsonProperty("Status")
    private String status;
    
    /**
     * 说明
     */
    @JsonProperty("Remarks")
    private String remarks;
    
    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    @ExcelProperty("用户ID")
    private Long userId;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @ExcelProperty("会员卡号")
    private String cardNo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public LocalDateTime getRefuelOrderTime() {
        return refuelOrderTime;
    }

    public void setRefuelOrderTime(LocalDateTime refuelOrderTime) {
        this.refuelOrderTime = refuelOrderTime;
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

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}