package com.jd.mallcoo.custom.contract.dto.hj;

import java.time.LocalDateTime;

public class OrderCouponResponse {
    /**
     * 券名称
     */
    private String couponName;

    /**
     * 券投放ID
     */
    private long putID;

    /**
     *  券ID
     */
    private long ruleID;

    /**券 有效期 备注*/
    private String couponYXQ;
    private LocalDateTime enableTime;
    private LocalDateTime overdueTime;
    /**
     *  券状态，0：待使用；1：已使用；2：已冻结；3：已作废；
     */
    private Integer couponStatus;
    private  String vCode;
    private  String bussinessID;

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getOverdueTime() {
        return overdueTime;
    }

    public void setOverdueTime(LocalDateTime overdueTime) {
        this.overdueTime = overdueTime;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getBussinessID() {
        return bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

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
}
