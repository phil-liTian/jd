package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 轻应用系统功能枚举
 * 10个为一组，10的倍数是组头
 */
public enum MSysfunctionList implements CommonEnum {
    Movie(10, "电影"),
    CinemaList(11, "影院列表"),
    CinemaDetail(12, "影院详情"),
    MovieOrderList(14, "电影订单列表"),

    MallGroupon(20, "团购"),
    MallGrouponList(21, "团购列表"),
    MallGrouponCategory(22, "团购分类"),
    MallGrouponDetail(23, "团购详情"),
    MallGrouponOrderList(24, "团购订单列表"),

    Promotion(30, "优惠"),
    PromotionList(31, "优惠列表"),
    PromotionCategory(32, "优惠分类"),
    PromotionDetail(33, "优惠详情"),

    Activity(40, "活动"),
    ActivityList(41, "活动列表"),
    ActivityCategory(42, "活动分类"),
    ActivityDetail(43, "活动详情"),
    MyAtivity(44, "我的活动"),
    SignUpRecord(45, "我的报名记录"),

    Shop(50, "商户"),
    ShopList(51, "商户列表"),
    ShopDetail(52, "商户详情"),

    Food(60, "美食"),
    FoodList(61, "美食列表"),
    MyBook(62, "我的订座"),

    Integral(70, "积分"),
    SelfIntegral(71, "自动积分"),
    PhotoIntegral(72, "拍照积分"),
    ScanQRCodeIntegral(73, "扫码积分"),
    BonusSearch(74, "积分查询"),
    AppletIntegral(75, "小程序自助积分"),

    Lottery(80, "抽奖"),
    LotteryGGL(81, "刮刮乐"),
    LotteryYYY(82, "摇一摇"),
    LotteryLHJ(83, "滚滚乐"),
    LotteryDZP(84, "大转盘"),

    Map(90, "地图"),
    ShopLocation(91, "商户位置"),
    FloorMap(92, "楼层地图"),

    Park(100, "停车场"),
    ParkList(101, "停车场首页"),
    ParkOrderList(102, "停车缴费记录"),
    ParkBindCarManage(103, "车辆绑定"),

    Content(110, "内容管理"),
    ContentCategoryList(111, "分类列表"),
    ContentList(112, "内容列表"),
    ContentDetail(113, "内容详情"),

    Application(120, "应用功能"),
    ScanQRCode(121, "扫一扫"),
    Checkin(122, "签到"),
    Wait(123, "敬请期待"),
    Feedback(124, "意见反馈"),
    MallIntro(125, "商场简介"),

    Register(130, "注册首页"),

    Notice(131, "消息中心"),

    UserCenter(140, "个人中心"),
    UserCenterIndex(141, "会员首页"),
    CouponIndex(142, "我的券包"),
    MemberBenefits(143, "会员权益"),

    MyQueue(151, "我的排号"),

    Service(160, "服务"),
    ServiceList(161, "服务列表"),

    Gift(170, "积分换礼"),
    GiftList(171, "礼品列表"),
    GiftRecord(172, "兑换记录"),
    GiftCategory(173, "礼品分类"),
    GiftDetail(174, "礼品详情"),

    Shopping(180, "电商"),
    ProductDetail(184, "商品详情"),
    ProductChoiseCategory(185, "精选分类"),
    ProductCategory(186, "分类"),
    ProductShoppingCar(187, "购物车"),
    ProductOrder(188, "我的订单"),

    MallcooPay(190, "买单"),
    MallcooPayDetail(194, "买单详情"),

    Medal(210, "勋章"),
    MedalMissionList(211, "任务中心"),
    MedalList(212, "勋章列表"),

    GoldCoinParadise(220, "金币乐园"),
    GoldCoinParadiseIndex(221, "首页"),

    WeChatCustomer(230, "企微客服"),
    WeChatCustomerIndex(231, "客服地址"),

    MarketingPlugin(260, "营销插件"),
    Marketing_Rotary(261, "幸运大转盘"),
    Marketing_Shake(262, "幸运摇一摇"),
    Marketing_Scroll(263, "幸运滚滚乐"),
    Marketing_Scratch(264, "幸运刮刮乐");

    private final int code;
    private final String desc;

    MSysfunctionList(int code, String desc) {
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