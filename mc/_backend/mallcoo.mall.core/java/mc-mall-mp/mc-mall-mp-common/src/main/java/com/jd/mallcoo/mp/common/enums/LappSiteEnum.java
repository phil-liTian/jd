package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 站点枚举
 *
 * @author mallcoo
 */
public enum LappSiteEnum implements CommonEnum {
    /**
     * home主站
     */
    HOME_MOBILE(101, "home主站"),
    /**
     * 用户中心
     */
    USER_MOBILE(102, "用户中心"),
    /**
     * 团购
     */
    GROUPON_MOBILE(103, "团购"),
    /**
     * 停车场
     */
    PARK_MOBILE(104, "停车场"),
    /**
     * 电影
     */
    MOVIE_MOBILE(105, "电影"),
    /**
     * 抽奖
     */
    LUCK_DRAW_MOBILE(106, "抽奖"),
    /**
     * 内容
     */
    CONTENT_MOBILE(107, "内容"),
    /**
     * 美食
     */
    CATERING_MOBILE(108, "美食"),
    /**
     * 礼品，m.mallcoo.cn/a/gift
     */
    GIFT_MOBILE(109, "礼品"),
    /**
     * 优惠活动
     */
    PROMOTION_MOBILE(110, "优惠活动"),
    /**
     * 券
     */
    COUPON_MOBILE(111, "券"),
    /**
     * 电商
     */
    SHOPPING_MOBILE(112, "电商"),
    /**
     * 买单
     */
    MALLCOO_PAY_MOBILE(113, "买单"),
    /**
     * 勋章
     */
    MEDAL_MOBILE(114, "勋章"),
    /**
     * 金币乐园
     */
    GOLD_COIN_PARADISE_MOBILE(115, "金币乐园"),
    /**
     * 企业微信
     */
    WE_CHAT_MOBILE(116, "企业微信"),
    /**
     * 营销插件
     */
    MARKETING_PLUGIN(117, "营销插件");

    private final int code;
    private final String desc;

    LappSiteEnum(int code, String desc) {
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
}
