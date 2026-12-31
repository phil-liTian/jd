package com.jd.mallcoo.custom.mp.contract.response.huiju;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * 会员领取
 */
public class ReceiveOrderCouponInfoModel implements Serializable {
    public ReceiveOrderCouponInfoModel() {
    }

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     * 券投放ID
     */
    @ApiModelProperty(value = "券投放ID")
    private long putID;

    /**
     *  券ID
     */
    @ApiModelProperty(value = "券ID")
    private long ruleID;

    /**券 有效期 备注*/
    @ApiModelProperty(value = "券 有效期 备注")
    private String couponYXQ;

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
}
