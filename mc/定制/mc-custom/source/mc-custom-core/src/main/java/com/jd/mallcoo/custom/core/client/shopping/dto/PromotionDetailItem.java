package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class PromotionDetailItem {
    //
    // 摘要:
    //     券中心 券Id
    public Long CouponID ;

    //
    // 摘要:
    //     券类型
    public Integer Type ;

    //
    // 摘要:
    //     原始优惠金额
    public Double PromotionPrice ;

    //
    // 摘要:
    //     原始优惠积分
    public Double PromotionPoints ;

    //
    // 摘要:
    //     退款过后的优惠金额 PromotionPrice-BackPromotionPrice
    public Double SubPromotionPrice ;

    //
    // 摘要:
    //     退款过后的优惠积分 PromotionPoints-BackPromotionPoints
    public Double SubPromotionPoints ;

    //
    // 摘要:
    //     退还优惠金额;
    public Double BackPromotionPrice ;

    //
    // 摘要:
    //     退还兑换积分
    public Double BackPromotionPoints ;

    //
    // 摘要:
    //     券模板编号
    public String CouponCode ;

    //
    // 摘要:
    //     活动Id 券优惠的时为券活动Id,秒杀时为秒杀活动Id
    public long RefId ;

    //
    // 摘要:
    //     商户集合
    public List<Long> ShopIds ;

    //
    // 摘要:
    //     券中心VCode
    public String VCode ;
}
