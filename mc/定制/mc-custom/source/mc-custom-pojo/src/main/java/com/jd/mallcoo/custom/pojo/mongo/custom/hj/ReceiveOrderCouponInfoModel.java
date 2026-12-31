package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 会员领取
 */
public class ReceiveOrderCouponInfoModel implements Serializable {
    public ReceiveOrderCouponInfoModel() {
    }

    public ReceiveOrderCouponInfoModel(String couponName, long putID, long ruleID, String couponYXQ,String couponVCode) {
        this.couponName = couponName;
        this.putID = putID;
        this.ruleID = ruleID;
        this.couponYXQ = couponYXQ;
        this.couponStatus = couponStatus;
        this.sendCouponStatus = sendCouponStatus;
        this.couponVCode = couponVCode;
    }

    /**
     * 券名称
     */
    @Field(value = "CouponName")
    private String couponName;

    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;

    /**
     *  券ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**券 有效期 备注*/
    @Field(value = "CouponYXQ")
    private String couponYXQ;


    /**
     *  券状态，0：待使用；1：已使用；2：已冻结；3：已作废；
     */
    @Field(value = "CouponStatus")
    private Integer couponStatus;


    /**
     * -2:发券失败
     * -1:发券超时
     * 0:未发券
     * 1:发券成功
     * 发券状态
     */
    @Field(value = "SendCouponStatus")
    private Integer sendCouponStatus;

    /**
     * 券码
     */
    @Field(value = "CouponVCode")
    private String couponVCode;


    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }


    public Integer getCouponStatus() {
        return couponStatus;
    }

    public void setCouponStatus(Integer couponStatus) {
        this.couponStatus = couponStatus;
    }

    public Integer getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(Integer sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public String getCouponVCode() {
        return couponVCode;
    }

    public void setCouponVCode(String couponVCode) {
        this.couponVCode = couponVCode;
    }
}
