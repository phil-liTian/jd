package com.jd.mallcoo.custom.contract.dto.wushang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class CouponChangeRequest extends BaseMallIDRequest {
    private String coupon;

    public String getCoupon() {
        return coupon;
    }

    public void setCoupon(String coupon) {
        this.coupon = coupon;
    }
}
