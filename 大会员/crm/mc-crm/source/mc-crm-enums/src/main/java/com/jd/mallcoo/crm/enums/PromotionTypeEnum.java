package com.jd.mallcoo.crm.enums;

/**
 * 优惠类型枚举
 *
 * @author yuanchengman
 */
public enum PromotionTypeEnum implements CommonEnum {
    /**
     * 未知
     */
    NONE(0, "未知"),
    /**
     * 折扣
     */
    Discount(1, "折扣"),
    /**
     * 满减
     */
    FullReduction(2, "满减"),
    /**
     * 随机立减
     */
    RandomReduction(3, "随机立减"),
    /**
     * 免运费
     */
    FreeShipping(4, "免运费"),
    /**
     * 积分抵扣
     */
    PointDeduction(5, "积分抵扣"),
    /**
     * 优惠券
     */
    Coupon(6, "优惠券"),
    /**
     * 其他
     */
    Other(500, "其他"),
    ;

    PromotionTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private final int code;
    private final String desc;

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    private static final PromotionTypeEnum[] VALUES = PromotionTypeEnum.values();

    public static PromotionTypeEnum getEnum(int code) {
        for (PromotionTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
