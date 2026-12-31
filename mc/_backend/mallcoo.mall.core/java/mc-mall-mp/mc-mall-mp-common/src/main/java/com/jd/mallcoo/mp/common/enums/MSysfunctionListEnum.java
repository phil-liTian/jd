package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 轻应用系统功能枚举
 * 10个为一组，10的倍数是组头，如电影Movie = 10、团购MallGroupon = 20
 * 只支持100组（其中第一组即0-9暂不使用）
 * >=1000之后的都是组员，属于前面100组里面的某一组的扩展，约定为组头乘100，也是10元为一组，比如电影组超过了10个组员，可以用1011（1010保留）
 *
 * @author mallcoo
 */
public enum MSysfunctionListEnum implements CommonEnum {
    /**
     * 电影
     */
    MOVIE(10, "电影"),
    /**
     * 影院列表
     */
    CINEMA_LIST(11, "影院列表"),
    /**
     * 影院详情
     */
    CINEMA_DETAIL(12, "影院详情"),
    /**
     * 电影订单列表
     */
    MOVIE_ORDER_LIST(14, "电影订单列表"),
    /**
     * 团购
     */
    MALL_GROUPON(20, "团购"),
    /**
     * 团购列表
     */
    MALL_GROUPON_LIST(21, "团购列表"),
    /**
     * 团购分类
     */
    MALL_GROUPON_CATEGORY(22, "团购分类"),
    /**
     * 团购详情
     */
    MALL_GROUPON_DETAIL(23, "团购详情"),
    /**
     * 团购订单列表
     */
    MALL_GROUPON_ORDER_LIST(24, "团购订单列表"),
    /**
     * 优惠
     */
    PROMOTION(30, "优惠"),
    /**
     * 优惠列表
     */
    PROMOTION_LIST(31, "优惠列表"),
    /**
     * 优惠分类
     */
    PROMOTION_CATEGORY(32, "优惠分类"),
    /**
     * 优惠详情
     */
    PROMOTION_DETAIL(33, "优惠详情"),
    /**
     * 活动
     */
    ACTIVITY(40, "活动"),
    /**
     * 活动列表
     */
    ACTIVITY_LIST(41, "活动列表"),
    /**
     * 活动分类
     */
    ACTIVITY_CATEGORY(42, "活动分类"),
    /**
     * 活动详情
     */
    ACTIVITY_DETAIL(43, "活动详情"),
    /**
     * 我的活动
     */
    MY_ACTIVITY(44, "我的活动"),
    /**
     * 我的报名记录
     */
    SIGN_UP_RECORD(45, "我的报名记录"),
    /**
     * 商户
     */
    SHOP(50, "商户"),
    /**
     * 商户列表
     */
    SHOP_LIST(51, "商户列表"),
    /**
     * 商户详情
     */
    SHOP_DETAIL(52, "商户详情"),
    /**
     * 美食
     */
    FOOD(60, "美食"),
    /**
     * 美食列表
     */
    FOOD_LIST(61, "美食列表"),
    /**
     * 我的订座
     */
    MY_BOOK(62, "我的订座"),
    /**
     * 积分
     */
    INTEGRAL(70, "积分"),
    /**
     * 自动积分
     */
    SELF_INTEGRAL(71, "自动积分"),
    /**
     * 拍照积分
     */
    PHOTO_INTEGRAL(72, "拍照积分"),
    /**
     * 扫码积分
     */
    SCAN_QR_CODE_INTEGRAL(73, "扫码积分"),
    /**
     * 积分查询
     */
    BONUS_SEARCH(74, "积分查询"),
    /**
     * 小程序自助积分
     */
    APPLET_INTEGRAL(75, "小程序自助积分"),
    /**
     * 抽奖
     */
    LOTTERY(80, "抽奖"),
    /**
     * 刮刮乐
     */
    LOTTERY_GGL(81, "刮刮乐"),
    /**
     * 摇一摇
     */
    LOTTERY_YYY(82, "摇一摇"),
    /**
     * 滚滚乐
     */
    LOTTERY_LHJ(83, "滚滚乐"),
    /**
     * 大转盘
     */
    LOTTERY_DZP(84, "大转盘"),
    /**
     * 地图
     */
    MAP(90, "地图"),
    /**
     * 商户位置
     */
    SHOP_LOCATION(91, "商户位置"),
    /**
     * 楼层地图
     */
    FLOOR_MAP(92, "楼层地图"),
    /**
     * 停车场
     */
    PARK(100, "停车场"),
    /**
     * 停车场首页
     */
    PARK_LIST(101, "停车场首页"),
    /**
     * 停车缴费记录
     */
    PARK_ORDER_LIST(102, "停车缴费记录"),
    /**
     * 车辆绑定
     */
    PARK_BIND_CAR_MANAGE(103, "车辆绑定"),
    /**
     * 内容管理
     */
    CONTENT(110, "内容管理"),
    /**
     * 分类列表
     */
    CONTENT_CATEGORY_LIST(111, "分类列表"),
    /**
     * 内容列表
     */
    CONTENT_LIST(112, "内容列表"),
    /**
     * 内容详情
     */
    CONTENT_DETAIL(113, "内容详情"),
    /**
     * 应用功能
     */
    APPLICATION(120, "应用功能"),
    /**
     * 扫一扫
     */
    SCAN_QR_CODE(121, "扫一扫"),
    /**
     * 签到
     */
    CHECKIN(122, "签到"),
    /**
     * 敬请期待
     */
    WAIT(123, "敬请期待"),
    /**
     * 意见反馈
     */
    FEEDBACK(124, "意见反馈"),
    /**
     * 商场简介
     */
    MALL_INTRO(125, "商场简介"),
    /**
     * 注册首页
     */
    REGISTER(130, "注册首页"),
    /**
     * 消息中心
     */
    NOTICE(131, "消息中心"),
    /**
     * 个人中心
     */
    USER_CENTER(140, "个人中心"),
    /**
     * 会员首页
     */
    USER_CENTER_INDEX(141, "会员首页"),
    /**
     * 我的券包
     */
    COUPON_INDEX(142, "我的券包"),
    /**
     * 会员权益
     */
    MEMBER_BENEFITS(143, "会员权益"),
    /**
     * 我的排号
     */
    MY_QUEUE(151, "我的排号"),
    /**
     * 服务
     */
    SERVICE(160, "服务"),
    /**
     * 服务列表
     */
    SERVICE_LIST(161, "服务列表"),
    /**
     * 积分换礼
     */
    GIFT(170, "积分换礼"),
    /**
     * 礼品列表
     */
    GIFT_LIST(171, "礼品列表"),
    /**
     * 兑换记录
     */
    GIFT_RECORD(172, "兑换记录"),
    /**
     * 礼品分类
     */
    GIFT_CATEGORY(173, "礼品分类"),
    /**
     * 礼品详情
     */
    GIFT_DETAIL(174, "礼品详情"),
    /**
     * 电商
     */
    SHOPPING(180, "电商"),
    /**
     * 商品详情
     */
    PRODUCT_DETAIL(184, "商品详情"),
    /**
     * 精选分类
     */
    PRODUCT_CHOISE_CATEGORY(185, "精选分类"),
    /**
     * 分类
     */
    PRODUCT_CATEGORY(186, "分类"),
    /**
     * 购物车
     */
    PRODUCT_SHOPPING_CAR(187, "购物车"),
    /**
     * 我的订单
     */
    PRODUCT_ORDER(188, "我的订单"),
    /**
     * 买单
     */
    MALLCOO_PAY(190, "买单"),
    /**
     * 买单详情
     */
    MALLCOO_PAY_DETAIL(194, "买单详情"),
    /**
     * 勋章
     */
    MEDAL(210, "勋章"),
    /**
     * 任务中心
     */
    MEDAL_MISSION_LIST(211, "任务中心"),
    /**
     * 勋章列表
     */
    MEDAL_LIST(212, "勋章列表"),
    /**
     * 金币乐园
     */
    GOLD_COIN_PARADISE(220, "金币乐园"),
    /**
     * 首页
     */
    GOLD_COIN_PARADISE_INDEX(221, "首页"),
    /**
     * 企微客服
     */
    WE_CHAT_CUSTOMER(230, "企微客服"),
    /**
     * 客服地址
     */
    WE_CHAT_CUSTOMER_INDEX(231, "客服地址"),
    /**
     * 营销插件
     */
    MARKETING_PLUGIN(260, "营销插件"),
    /**
     * 幸运大转盘
     */
    MARKETING_ROTARY(261, "幸运大转盘"),
    /**
     * 幸运摇一摇
     */
    MARKETING_SHAKE(262, "幸运摇一摇"),
    /**
     * 幸运滚滚乐
     */
    MARKETING_SCROLL(263, "幸运滚滚乐"),
    /**
     * 幸运刮刮乐
     */
    MARKETING_SCRATCH(264, "幸运刮刮乐");

    private final int code;
    private final String desc;

    MSysfunctionListEnum(int code, String desc) {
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
