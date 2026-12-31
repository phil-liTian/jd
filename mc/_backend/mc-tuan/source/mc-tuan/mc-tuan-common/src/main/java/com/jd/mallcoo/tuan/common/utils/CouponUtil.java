package com.jd.mallcoo.tuan.common.utils;

import com.jd.mallcoo.tuan.common.enums.CardVoucherType;

public class CouponUtil {

    /**
     * 根据券类型，获取其对应的类型简称
     */
    public static String getCouponTypeShort(CardVoucherType couponType) {
        return switch (couponType) {
            case Vouchers -> "代";
            case DiscountCoupon -> "折";
            case ExchangeVoucher -> "兑";
            case Coupon -> "惠";
            case ParkingTicket -> "停";
            case BuyCoupons -> "团";
            case EntranceVoucher -> "入";
            default -> "";
        };
    }

}
