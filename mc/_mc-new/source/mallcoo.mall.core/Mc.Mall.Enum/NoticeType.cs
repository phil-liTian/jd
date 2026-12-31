using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum

{
    /// <summary>
    /// 消息类型枚举
    /// </summary>
    public enum NoticeType
    {
        /// <summary>
        /// 用户排队|1
        /// </summary>
        User_LineUp = 1,

        /// <summary>
        /// 用户预订|2
        /// </summary>
        User_Order = 2,

        /// <summary>
        /// 商家接收预订|3
        /// </summary>
        Shop_Order = 3,

        /// <summary>
        /// 优惠详情|4
        /// </summary>
        Promo_Detail = 4,

        /// <summary>
        /// 活动详情|5
        /// </summary>
        Activity_Detail = 5,

        /// <summary>
        /// 搜索|6
        /// </summary>
        Search_Solr = 6,

        /// <summary>
        /// 发送手机验证码|7
        /// </summary>
        User_SendCheckCode = 7,

        /// <summary>
        /// 找回密码|8
        /// </summary>
        User_FindPwd = 8,

        /// <summary>
        /// 修改密码|9
        /// </summary>
        User_UpdatePwd = 9,

        /// <summary>
        /// 检查手机号|10
        /// </summary>
        User_CheckMobile = 10,

        /// <summary>
        /// 购票成功|11
        /// </summary>
        Movie_BuyTicket = 11,

        /// <summary>
        /// 优惠券详情|12
        /// </summary>
        Ticket_Detail = 12,

        /// <summary>
        /// 电影会员卡充值|13
        /// </summary>
        Movie_RechargeCard = 13,

        /// <summary>
        /// 团购购买|14
        /// </summary>
        Groupon_Buy = 14,

        /// <summary>
        /// 特卖购买|15
        /// </summary>
        Product_Buy = 15,

        /// <summary>
        /// 商家团购详情|16
        /// </summary>
        Groupon_Detail = 16,

        /// <summary>
        /// 商场团购详情|17
        /// </summary>
        MallGroupon_Detail = 17,

        /// <summary>
        /// 特卖详情|18
        /// </summary>
        Product_Detail = 18,

        /// <summary>
        /// 电影详情|19
        /// </summary>
        Movie_Detail = 19,

        /// <summary>
        /// 互动反馈|20
        /// </summary>
        Feedback = 20,

        /// <summary>
        /// 通知消息|21
        /// </summary>
        Notification = 21,

        /// <summary>
        /// 路由器手机验证码|22
        /// </summary>
        Protel_SendCheckCode = 22,

        /// <summary>
        /// 爱琴海停车场接口|23
        /// </summary>
        AQHParkApi = 23,

        /// <summary>
        /// 促销验证|24
        /// </summary>
        Verify_Promotion = 24,

        /// <summary>
        /// 团购验证|25
        /// </summary>
        Verify_Groupon = 25,

        /// <summary>
        /// 特卖验证|26
        /// </summary>
        Verify_Product = 26,

        /// <summary>
        /// 权益验证|27
        /// </summary>
        Verify_Right = 27,

        /// <summary>
        /// 活动礼品验证|28
        /// </summary>
        Verify_ActivityGift = 28,

        /// <summary>
        /// 上海大悦城短信|29
        /// </summary>
        SMS_ShDyc = 29,

        /// <summary>
        /// 游戏奖品列表|30
        /// </summary>
        Game_Awards = 30,

        /// <summary>
        /// 活动列表|31
        /// </summary>
        Activity_List = 31,

        /// <summary>
        /// 优惠列表|32
        /// </summary>
        Promotion_List = 32,

        /// <summary>
        /// 团购列表|33
        /// </summary>
        Groupon_List = 33,

        /// <summary>
        /// 特卖列表|34
        /// </summary>
        Product_List = 34,

        /// <summary>
        /// 成功支付停车费|35
        /// </summary>
        ParkFee_Payed = 35,

        /// <summary>
        /// 世界城停车场接口|36
        /// </summary>
        SJCParkApi = 36,

        /// <summary>
        /// 查询商场会员积分|37
        /// </summary>
        SearchMemberBonus = 37,

        /// <summary>
        /// 拍品券发放通知 |38
        /// </summary>
        AuctionCoupon = 38,

        /// <summary>
        /// 注册成功送礼通知 | 39
        /// </summary>
        RegisterSendGift = 39,

        /// <summary>
        /// 围栏推送 | 40
        /// </summary>
        EFence = 40,

        /// <summary>
        /// 团购券列表 | 41
        /// </summary>
        GrouponCouponList = 41,

        /// <summary>
        /// 礼品券列表 | 42
        /// </summary>
        GiftCouponList = 42,


        /// <summary>
        /// portal发送验证码|900
        /// </summary>
        PortalSendCode = 900,

        /// <summary>
        /// 其他临时情况|998
        /// </summary>
        Other = 998,

        /// <summary>
        /// 跳转到指定地址|999
        /// </summary>
        GoToUrl = 999,

    }
}
