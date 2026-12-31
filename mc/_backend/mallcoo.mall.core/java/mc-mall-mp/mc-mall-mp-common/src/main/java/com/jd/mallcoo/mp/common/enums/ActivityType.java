package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 活动类型
 */
public enum ActivityType implements CommonEnum {
    
    Activity(1, "活动"),
    Promotion(2, "优惠"),
    MallGroupon(3, "团购"),
    ShopGroupon(4, "团购"),
    Product(5, "特卖"),
    PointEvent(6, "积分活动"),
    Shop(7, "商户"),
    Game(8, "游戏"),
    Food(9, "美食"),
    Movie(10, "电影"),
    MyBills(11, "我的账单"),
    MovieDoyen(12, "电影达人"),
    CheckIn(13, "我要签到"),
    RedEnvelope(14, "我的红包"),
    Login(15, "登录"),
    Park(16, "停车场"),
    BonusExchange(17, "积分兑换"),
    ShopingDoyen(18, "逛街达人"),
    MyCoupons(19, "我的优惠券"),
    Map(20, "室内导航"),
    Member(21, "会员"),
    PrePaidCard(22, "卡券（储值卡）"),
    CustomService(23, "一键客服"),
    MovieTheatre(24, "影院"),
    LuckDraw(25, "抽奖"),
    CrazyActivity(26, "疯抢活动"),
    AuctionActivity(27, "拍卖会"),
    IceRink(28, "冰场"),
    ResShop(29, "餐饮商户"),
    Scan(30, "扫一扫"),
    HTMLLink(90, "HTML页面"),
    WeixinActivity(91, "微信互动单元"),
    ShopItem(92, "商家商品"),
    MallNews(93, "文章"),
    Mine(94, "我的"),
    Wait(95, "敬请期待"),
    SelfIntegral(96, "自助积分"),
    BonusSearch(150, "积分查询"),
    MemberBenefits(151, "会员权益"),
    Notice(152, "消息"),
    Feedback(153, "意见反馈"),
    MyQueue(154, "我的排号"),
    ParkOrder(155, "车场缴费记录"),
    MovieOrder(156, "电影订单"),
    CouponPack(160, "我的券包"),
    ThirdParty(170, "第三方"),
    Incentive(173, "满赠");
    
    private final int code;
    private final String desc;
    
    ActivityType(int code, String desc) {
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

    /**
     * 根据 code 获取枚举
     * @param code 枚举值
     * @return ActivityType 枚举，找不到返回 null
     */
    public static ActivityType fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (ActivityType type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}
