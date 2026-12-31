package com.jd.mallcoo.mp.common.enums;

/**
 * 卡券类型枚举
 * 对应 C#: Mc.CouponCenter.Enum.CardVoucherType
 *
 * <p>C# 使用 [Description] 特性 + GetDesc() 扩展方法获取中文名称，
 * Java 在此用 getDesc() 保持一致。
 */
public enum CardVoucherType implements CommonEnum {

    None(0, ""),
    Vouchers(1, "代金券"),
    DiscountCoupon(2, "折扣券"),
    ExchangeVoucher(3, "兑换券"),
    Coupon(4, "优惠券"),
    ParkingTicket(5, "停车券"),
    BuyCoupons(6, "团购券"),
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

    /**
     * 通过 code 获取描述（对齐 C# GetDesc()）
     *
     * @param code 卡券类型 code
     * @return 中文名称，未匹配返回空字符串（与 C# None 返回 "" 一致）
     */
    public static String getDescByCode(Integer code) {
        if (code == null) {
            return "";
        }
        for (CardVoucherType type : values()) {
            if (type.code == code) {
                return type.desc;
            }
        }
        return "";
    }
}
