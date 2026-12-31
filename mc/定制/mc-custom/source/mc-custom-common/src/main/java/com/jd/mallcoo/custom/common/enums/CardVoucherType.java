package com.jd.mallcoo.custom.common.enums;

/**
 * @author liuxiaoqing45
 * @date 2022-06-17
 */
public enum CardVoucherType implements CommonEnum {
    /**
     *      无意义的，防止某些序列化工具在序列化时报错
     */
    NONE(0, "无意义的，防止某些序列化工具在序列化时报错"),
    /**
     * 代金券
     */
    VOUCHERS(1, "代金券"),
    /**
     * 折扣券
     */
    DISCOUNT_COUPON(2, "折扣券"),
    /**
     * 兑换券
     */
    EXCHANGE_VOUCHER(3, "兑换券"),
    /**
     * 兑换券
     */
    COUPON(4, "优惠券"),
    /**
     * 停车券
     */
    PARKING_TICKET(5, "停车券"),
    /**
     * 团购券
     */
    BUY_COUPONS(6, "团购券"),
    /**
     * 入场券
     */
    ENTRANCE_VOUCHER(7, "入场券");

    private final int code;
    private final String desc;

    CardVoucherType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        BizStatusEnum[] prints = BizStatusEnum.values();
        for (BizStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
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
