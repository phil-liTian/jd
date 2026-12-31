package com.jd.mallcoo.service.core.service.model;

import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerGetCouponInfoModel;

public class GetCouponInfoModel {

    private APIResponse<InnerGetCouponInfoModel> response;

    private CardVoucherInfo coupon;

    private CouponAffiliate couponAffiliate;

    public GetCouponInfoModel() {
    }

    public GetCouponInfoModel(APIResponse<InnerGetCouponInfoModel> response, CardVoucherInfo coupon, CouponAffiliate couponAffiliate) {
        this.response = response;
        this.coupon = coupon;
        this.couponAffiliate = couponAffiliate;
    }

    public APIResponse<InnerGetCouponInfoModel> getResponse() {
        return response;
    }

    public void setResponse(APIResponse<InnerGetCouponInfoModel> response) {
        this.response = response;
    }

    public CardVoucherInfo getCoupon() {
        return coupon;
    }

    public void setCoupon(CardVoucherInfo coupon) {
        this.coupon = coupon;
    }

    public CouponAffiliate getCouponAffiliate() {
        return couponAffiliate;
    }

    public void setCouponAffiliate(CouponAffiliate couponAffiliate) {
        this.couponAffiliate = couponAffiliate;
    }
}
