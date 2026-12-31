package com.jd.mallcoo.tuan.common.cache;

/**
 * cache相关的值
 */
public class CacheConst {

    /**
     * tuanoffer表,目前一般是缓存时间6s
     */
    public static final String TuanOfferCacheKey = "tuanoffer:%s";

    /**
     * 商场全局配置，5s
     */
    public static final String GlobalConfigCacheKey = "global:%s";

    /**
     * 团购详情
     */
    public static final String TuanDetailCacheKey = "tuanDetail:%s";

    /**
     * 分类列表
     */
    public static final String CategoriesCacheKey = "categories:{%s}";

    /**
     * 团购商品信息
     */
    public static final String GoodsInfoCacheKey = "goodsInfo:%s";

    /**
     * 团购列表
     */
    public static final String TuanListCacheKey = "tuanList_%s_{}_{}_{}";

    /**
     * 营销规则
     */
    public static final String ActivityRuleCacheKey = "acitivityRule:%s_%s";

    /**
     * 营销活动
     */
    public static final String TuanActivityCacheKey = "tuanActivity:%s_%s";

    /**
     * 团购限流数量
     */
    public static final String TuanLimitCacheKey = "tuanLimit:%s";

    /**
     * 付费会员等级，5s
     */
    public static final String PaidMembersCardLevelCacheKey = "paidMembersCardLevel:%s";

    /**
     * 会员卡等级，5s
     */
    public static final String MemberCardLevelCacheKey = "memberCardLevel:%s";

    /**
     * 商场过滤mallId
     */
    public static final String MutilMallIdFilter = "mutilMallFilter";
}