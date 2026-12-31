package com.jd.mallcoo.custom.mp.contract.dto.zhgjt;

import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.write.style.ColumnWidth;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalDateTimeConverter;

import java.time.LocalDateTime;

/**
 * 消费记录导出DTO
 * @author liuxiaoqing45
 * @date 2026-03-20
 */
public class FuelConsumptionRecordExportDto {
    /**
     * 加油订单号
     */
    @ExcelProperty("加油订单号")
    @ColumnWidth(20)
    @JsonProperty("RefuelOrderNo")
    private String refuelOrderNo;
    
    /**
     * 油品
     */
    @ExcelProperty("油品")
    @ColumnWidth(15)
    @JsonProperty("OilType")
    private String oilType;
    
    /**
     * 油品单价
     */
    @ExcelProperty("油品单价")
    @ColumnWidth(15)
    @JsonProperty("OilUnitPrice")
    private String oilUnitPrice;
    
    /**
     * 枪号
     */
    @ExcelProperty("枪号")
    @ColumnWidth(10)
    @JsonProperty("GunNo")
    private String gunNo;
    
    /**
     * 升数
     */
    @ExcelProperty("升数")
    @ColumnWidth(10)
    @JsonProperty("Liter")
    private String liter;
    
    /**
     * 加油订单时间
     */
    @ExcelProperty(value = "加油订单时间", converter = LocalDateTimeConverter.class)
    @ColumnWidth(20)
    @JsonProperty("RefuelOrderTime")
    private LocalDateTime refuelOrderTime;
    
    /**
     * 用户手机号
     */
    @ExcelProperty("用户手机号")
    @ColumnWidth(15)
    @JsonProperty("UserMobile")
    private String userMobile;
    
    /**
     * 用户名称
     */
    @ExcelProperty("用户名称")
    @ColumnWidth(15)
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 加油金额
     */
    @ExcelProperty("加油金额")
    @ColumnWidth(15)
    @JsonProperty("RefuelAmount")
    private String refuelAmount;
    
    /**
     * 实付款
     */
    @ExcelProperty("实付款")
    @ColumnWidth(15)
    @JsonProperty("ActualPayment")
    private String actualPayment;
    
    /**
     * 加油站站点
     */
    @ExcelProperty("加油站站点")
    @ColumnWidth(20)
    @JsonProperty("GasStation")
    private String gasStation;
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
}