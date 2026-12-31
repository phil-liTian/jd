package com.jd.mallcoo.tuan.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 团对应券商场Or商户集合
 */
public class TuanCoupon {
    /**
     * 券规则ID
     */
    @Field("CouponRuleID")
    private long couponRuleId;

    /**
     * 是否商场券
     */
    @Field("IsMallCoupon")
    private boolean isMallCoupon;

    /**
     * 券对应商户集合
     */
    @Field("ShopIDList")
    private List<Long> shopIdList;

    public long getCouponRuleId() {
        return couponRuleId;
    }

    public void setCouponRuleId(long couponRuleId) {
        this.couponRuleId = couponRuleId;
    }

    public boolean getIsMallCoupon() {
        return isMallCoupon;
    }

    public void setIsMallCoupon(boolean isMallCoupon) {
        this.isMallCoupon = isMallCoupon;
    }

    public List<Long> getShopIdList() {
        return shopIdList;
    }

    public void setShopIdList(List<Long> shopIdList) {
        this.shopIdList = shopIdList;
    }
}