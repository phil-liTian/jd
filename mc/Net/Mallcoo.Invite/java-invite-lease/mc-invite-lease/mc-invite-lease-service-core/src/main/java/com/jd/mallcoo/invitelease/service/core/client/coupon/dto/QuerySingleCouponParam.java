package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

public class QuerySingleCouponParam {

    //
    // 摘要:
    //     卡券信息ID【与VCode二选一】
    public long CardVoucherInfoID;

    //
    // 摘要:
    //     卡券的VCode【与CardVoucherInfoID二选一】
    public String VCode;

    //
    // 摘要:
    //     商场ID【必填】
    public long MallID;

    //
    // 摘要:
    //     如果商户券，商户ID必传；如果是商场券，商户ID请传默认值0
//        [Obsolete("实际查询时没用到")]
    public long ShopID;


    public long getCardVoucherInfoID() {
        return CardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long cardVoucherInfoID) {
        CardVoucherInfoID = cardVoucherInfoID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }
}
