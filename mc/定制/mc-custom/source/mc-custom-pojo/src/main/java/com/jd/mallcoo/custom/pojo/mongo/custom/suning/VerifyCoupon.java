package com.jd.mallcoo.custom.pojo.mongo.custom.suning;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 15:55
 * @desc : 核销券信息
 */
public class VerifyCoupon {

    public VerifyCoupon(){}
    public VerifyCoupon(long couponId,String ruleNo,String vCode,String couponName){
        this.couponId= couponId;
        this.ruleNo = ruleNo;
        this.vCode = vCode;
        this.couponName = couponName;
        this.opTime = LocalDateTime.now();
    }

    /**
     *  券ID
     */
    private long couponId;


    /**
     * 券名称
     */
    private String couponName;

    /**
     * 券编号
     */
    private String ruleNo;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 操作时间
     */
    private LocalDateTime opTime;

    public long getCouponId() {
        return couponId;
    }

    public void setCouponId(long couponId) {
        this.couponId = couponId;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getOpTime() {
        return opTime;
    }

    public void setOpTime(LocalDateTime opTime) {
        this.opTime = opTime;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }
}
