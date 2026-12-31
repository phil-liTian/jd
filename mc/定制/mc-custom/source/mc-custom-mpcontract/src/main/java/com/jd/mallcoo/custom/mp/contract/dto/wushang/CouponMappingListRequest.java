package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class CouponMappingListRequest extends BasePageRequestV2 {
    private String misCouponId;
    private Long couponId;

    public String getMisCouponId() {
        return misCouponId;
    }

    public void setMisCouponId(String misCouponId) {
        this.misCouponId = misCouponId;
    }

    public Long getCouponId() {
        return couponId;
    }

    public void setCouponId(Long couponId) {
        this.couponId = couponId;
    }
}
