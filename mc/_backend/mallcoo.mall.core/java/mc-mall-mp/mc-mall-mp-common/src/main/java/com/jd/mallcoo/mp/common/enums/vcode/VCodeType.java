package com.jd.mallcoo.mp.common.enums.vcode;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 卡券类型
 */
public enum VCodeType implements CommonEnum {
    Vouchers(1, "代金券"),
    DiscountCoupon(2, "折扣券"),
    ExchangeVoucher(3, "兑换券"),
    Coupon(4, "优惠券"),
    ParkingTicket(5, "停车券"),
    BuyCoupons(6, "团购券"),
    EntranceVoucher(7, "入场券");
    
    private final int code;
    private final String desc;
    
    VCodeType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
