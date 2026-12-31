package com.jd.mallcoo.mp.pojo.entity.promotion;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 活动优惠对应券商场Or商户集合
 */
@Data
public class PromotionCoupon {

    /**
     * 券规则ID
     */
    @Field("CouponRuleID")
    private Long couponRuleID;

    /**
     * 是否商场券
     */
    @Field("IsMallCoupon")
    private Boolean isMallCoupon;

    /**
     * 券对应商户集合
     */
    @Field("ShopIDList")
    private List<Long> shopIDList;
}
