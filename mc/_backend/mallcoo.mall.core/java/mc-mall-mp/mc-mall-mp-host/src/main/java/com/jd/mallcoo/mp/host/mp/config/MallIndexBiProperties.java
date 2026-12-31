package com.jd.mallcoo.mp.host.mp.config;

import lombok.Data;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
@Data
@Component
public class MallIndexBiProperties {

    /** 微信粉丝数（getCount type=1） */
    @Value("${bi.service.index-data.wx-count:}")
    private String wxCount;

    /** 积分发放数（getCount type=2） */
    @Value("${bi.service.index-data.bonus-count:}")
    private String bonusCount;

    /** 优惠券核销数（getCount type=3） */
    @Value("${bi.service.index-data.coupon-count:}")
    private String couponCount;

    /** 会员数（getCount type=4） */
    @Value("${bi.service.index-data.member-count:}")
    private String memberCount;

    /** 停车金额（getCount type=5） */
    @Value("${bi.service.index-data.park-money-count:}")
    private String parkMoneyCount;

    /** 团购订单数（getCount type=6） */
    @Value("${bi.service.index-data.tuan-order-count:}")
    private String tuanOrderCount;

    /** 微信粉丝分组（getCountGroup type=1） */
    @Value("${bi.service.index-data.wx-group:}")
    private String wxGroup;

    /** 积分分组（getCountGroup type=2） */
    @Value("${bi.service.index-data.bonus-group:}")
    private String bonusGroup;

    /** 优惠券分组（getCountGroup type=3） */
    @Value("${bi.service.index-data.coupon-group:}")
    private String couponGroup;

    /** 会员分组（getCountGroup type=4） */
    @Value("${bi.service.index-data.member-group:}")
    private String memberGroup;

    /** 停车金额分组（getCountGroup type=5） */
    @Value("${bi.service.index-data.park-money-group:}")
    private String parkMoneyGroup;

    /** 团购支付订单分组（getCountGroup type=6） */
    @Value("${bi.service.index-data.tuan-pay-order-group:}")
    private String tuanPayOrderGroup;

    /** 用户增长分组（getCountGroupByDate type=1） */
    @Value("${bi.service.index-data.user-growth-group:}")
    private String userGrowthGroup;

    /** 会员增长分组（getCountGroupByDate type=2） */
    @Value("${bi.service.index-data.member-growth-group:}")
    private String memberGrowthGroup;

    /** 发券分组（getCountGroupByDate type=3） */
    @Value("${bi.service.index-data.send-coupon-group:}")
    private String sendCouponGroup;

    /** 销券分组（getCountGroupByDate type=4） */
    @Value("${bi.service.index-data.destruction-coupon-group:}")
    private String destructionCouponGroup;

    /** 停车支付分组（getCountGroupByDate type=5） */
    @Value("${bi.service.index-data.park-pay-group:}")
    private String parkPayGroup;

    /** 团购订单分组（getCountGroupByDate type=6） */
    @Value("${bi.service.index-data.tuan-order-group:}")
    private String tuanOrderGroup;

    /** 活动分组（getCountGroupByDate type=7） */
    @Value("${bi.service.index-data.activity-group:}")
    private String activityGroup;

    /** 促销分组（getCountGroupByDate type=8） */
    @Value("${bi.service.index-data.promotion-group:}")
    private String promotionGroup;
}
