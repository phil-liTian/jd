package com.jd.mallcoo.custom.pojo.mongo.custom.zhgjt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 消费记录实体类
 * @author liuxiaoqing45
 * @date 2026-03-19
 */
@Document(collection = "ZHGJTFuelConsumptionRecord")
public class FuelConsumptionRecord extends BaseIDEntity {
    /**
     * 加油订单号
     */
    @Field("RefuelOrderNo")
    private String refuelOrderNo;

    /**
     * 油品
     */
    @Field("OilType")
    private String oilType;

    /**
     * 油品单价
     */
    @Field("OilUnitPrice")
    private String oilUnitPrice;

    /**
     * 枪号
     */
    @Field("GunNo")
    private String gunNo;

    /**
     * 升数
     */
    @Field("Liter")
    private String liter;

    /**
     * 加油订单时间
     */
    @Field("RefuelOrderTime")
    private LocalDateTime refuelOrderTime;

    /**
     * 用户手机号
     */
    @Field("UserMobile")
    private String userMobile;

    /**
     * 用户名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 加油金额
     */
    @Field("RefuelAmount")
    private String refuelAmount;

    /**
     * 实付款
     */
    @Field("ActualPayment")
    private String actualPayment;

    /**
     * 加油站站点
     */
    @Field("GasStation")
    private String gasStation;

    /**
     * 用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 会员卡号
     */
    @Field("CardNo")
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