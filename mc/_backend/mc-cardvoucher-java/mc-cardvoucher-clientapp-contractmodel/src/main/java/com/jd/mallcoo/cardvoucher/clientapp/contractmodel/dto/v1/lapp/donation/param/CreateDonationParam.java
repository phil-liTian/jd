package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.param;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;

/**
 * 创建转赠参数
 */
public class CreateDonationParam extends LappBaseParam {

    /**
     * 券ID【与"VCode"二选一】
     */
    private Long couponID;

    /**
     * 券码【与"CouponID"二选一】
     */
    private String vCode;

    public Long getCouponID() {
        return couponID;
    }

    public void setCouponID(Long couponID) {
        this.couponID = couponID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }
}