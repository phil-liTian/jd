package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 15:19
 * @Desc TODO
 */
public enum CardVoucherTypeEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0,""),
    /**
     * 代金券
     */
    Vouchers(1,"代金券"),
    /**
     * 折扣券
     */
    DiscountCoupon(2,"折扣券"),
    /**
     * 兑换券
     */
    ExchangeVoucher(3,"兑换券"),
    /**
     * 优惠券
     */
    Coupon(4,"优惠券"),
    /**
     * 停车券
     */
    ParkingTicket(5,"停车券"),
    /**
     * 团购券
     */
    BuyCoupons(6,"团购券"),
    /**
     * 入场券
     */
    EntranceVoucher(7,"入场券");

    private final int code;
    private final String desc;

    CardVoucherTypeEnum(int code, String desc) {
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
