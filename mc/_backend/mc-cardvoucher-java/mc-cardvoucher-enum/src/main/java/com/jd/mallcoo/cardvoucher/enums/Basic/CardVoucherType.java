package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 卡券类型
 */
public enum CardVoucherType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 代金券
     */
    Vouchers(1, "代金券"),

    /**
     * 折扣券
     */
    DiscountCoupon(2, "折扣券"),

    /**
     * 兑换券
     */
    ExchangeVoucher(3, "兑换券"),

    /**
     * 优惠券
     */
    Coupon(4, "优惠券"),

    /**
     * 停车券
     */
    ParkingTicket(5, "停车券"),

    /**
     * 团购券
     */
    BuyCoupons(6, "团购券"),

    /**
     * 入场券
     */
    EntranceVoucher(7, "入场券");

    private final int code;
    private final String desc;

    CardVoucherType(int code, String desc) {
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
