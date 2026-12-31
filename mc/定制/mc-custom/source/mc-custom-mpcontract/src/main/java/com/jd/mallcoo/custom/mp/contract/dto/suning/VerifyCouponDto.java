package com.jd.mallcoo.custom.mp.contract.dto.suning;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 17:03
 * @desc : 文件描述
 */
public class VerifyCouponDto {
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

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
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
}
