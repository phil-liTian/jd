package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 消息类型枚举
 */
public enum NoticeType implements CommonEnum {
    
    User_LineUp(1, "用户排队"),
    User_Order(2, "用户预订"),
    Shop_Order(3, "商家接收预订"),
    Promo_Detail(4, "优惠详情"),
    Activity_Detail(5, "活动详情"),
    Search_Solr(6, "搜索"),
    User_SendCheckCode(7, "发送手机验证码"),
    User_FindPwd(8, "找回密码"),
    User_UpdatePwd(9, "修改密码"),
    User_CheckMobile(10, "检查手机号"),
    Movie_BuyTicket(11, "购票成功"),
    Ticket_Detail(12, "优惠券详情"),
    Movie_RechargeCard(13, "电影会员卡充值"),
    Groupon_Buy(14, "团购购买"),
    Product_Buy(15, "特卖购买"),
    Groupon_Detail(16, "商家团购详情"),
    MallGroupon_Detail(17, "商场团购详情"),
    Product_Detail(18, "特卖详情"),
    Movie_Detail(19, "电影详情"),
    Feedback(20, "互动反馈"),
    Notification(21, "通知消息"),
    Protel_SendCheckCode(22, "路由器手机验证码"),
    AQHParkApi(23, "爱琴海停车场接口"),
    Verify_Promotion(24, "促销验证"),
    Verify_Groupon(25, "团购验证"),
    Verify_Product(26, "特卖验证"),
    Verify_Right(27, "权益验证"),
    Verify_ActivityGift(28, "活动礼品验证"),
    SMS_ShDyc(29, "上海大悦城短信"),
    Game_Awards(30, "游戏奖品列表"),
    Activity_List(31, "活动列表"),
    Promotion_List(32, "优惠列表"),
    Groupon_List(33, "团购列表"),
    Product_List(34, "特卖列表"),
    ParkFee_Payed(35, "成功支付停车费"),
    SJCParkApi(36, "世界城停车场接口"),
    SearchMemberBonus(37, "查询商场会员积分"),
    AuctionCoupon(38, "拍品券发放通知"),
    RegisterSendGift(39, "注册成功送礼通知"),
    EFence(40, "围栏推送"),
    GrouponCouponList(41, "团购券列表"),
    GiftCouponList(42, "礼品券列表"),
    PortalSendCode(900, "portal发送验证码"),
    Other(998, "其他临时情况"),
    GoToUrl(999, "跳转到指定地址");
    
    private final int code;
    private final String desc;
    
    NoticeType(int code, String desc) {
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
