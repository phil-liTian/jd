package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 根据CouponID或VCode获取指定券的明细 入参
 */
public class CouponByIDOrVCodeParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * MallID【必填】
     */
    private long MallID;

    /**
     * 券ID【与VCode二选一】
     */
    private long CouponID;

    /**
     * 券码【与CouponID二选一】
     */
    private String VCode;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }
}