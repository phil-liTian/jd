package com.jd.mallcoo.cardvoucher.mp.repository.util;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;

import java.util.List;

/**
 * 券表处理帮助类
 * 对应 C#: HandleCouponHelper (Mc.CardVoucher.MP.Repository.Util)
 */
public final class HandleCouponHelper {

    private HandleCouponHelper() {
        // 工具类，禁止实例化
    }

    /**
     * 券表通用的使用状态处理【单条】
     *
     * @param coupon 券信息
     * @return 处理后的券信息
     */
    public static CardVoucherInfo handleCoupon(CardVoucherInfo coupon) {
        if (coupon == null) {
            return coupon;
        }

        coupon.setUseState(CouponBusiness.getExpireState(coupon.getUseState(), coupon.getOverdueTime()));
        return coupon;
    }

    /**
     * 券表通用的使用状态处理【多条】
     *
     * @param couponList 券实体集合
     * @return 处理后的券实体集合
     */
    public static List<CardVoucherInfo> handleCouponList(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return couponList;
        }

        for (CardVoucherInfo coupon : couponList) {
            coupon.setUseState(CouponBusiness.getExpireState(coupon.getUseState(), coupon.getOverdueTime()));
        }

        return couponList;
    }
}
