package com.jd.mallcoo.mp.mp.core.business.coupon;

import com.jd.mallcoo.mp.mp.contract.dto.CouponMsgRes;
import com.jd.mallcoo.mp.mp.contract.dto.VoucherBonusViewModel;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionSign;

import java.util.List;

public interface ICouponService {

    CouponMsgRes sendCoupon(Long userId, Long couponId);

    CouponMsgRes verifyCoupon(Long userId, String couponCode);

    List<Object> getUserCoupons(Long userId, Integer status);

    Object getCouponDetail(Long couponId);

    List<VoucherBonusViewModel> getDetails();

    CouponMsgRes couponPutIn(Promotion oldModel, Promotion newModel);

    CouponMsgRes sendCoupon(Promotion promotion, PromotionSign obj, UserCModel userInfo);
}
