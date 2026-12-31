
using System.ComponentModel;

namespace Mc.Mall.Enum

{
    /// <summary>
    /// 活动类型
    /// </summary>
    public enum ActivityType
    {
        /// <summary>
        /// 商场活动|1
        /// </summary>
        [Description("活动")]
        Activity = 1,

        /// <summary>
        /// 商家优惠|2
        /// </summary>
        [Description("优惠")]
        Promotion = 2,

        /// <summary>
        /// 商场团购|3
        /// </summary>
        [Description("团购")]
        MallGroupon = 3,

        /// <summary>
        /// 商家团购|4
        /// </summary>
        [Description("团购")]
        ShopGroupon = 4,



        /// <summary>
        ///商家特卖|5
        /// </summary>
        [Description("特卖")]
        Product = 5,

        /// <summary>
        /// 积分活动|6
        /// </summary>
        [Description("积分活动")]
        PointEvent = 6,

        /// <summary>
        /// 商户|7
        /// </summary>
        [Description("商户")]
        Shop = 7,

        /// <summary>
        /// 游戏|8
        /// </summary>
        [Description("游戏")]
        Game = 8,

        /// <summary>
        /// 美食|9
        /// </summary>
        [Description("美食")]
        Food = 9,

        /// <summary>
        /// 电影|10
        /// </summary>
        [Description("电影")]
        Movie = 10,

        /// <summary>
        /// 我的账单|11
        /// </summary>
        [Description("我的账单")]
        MyBills = 11,

        /// <summary>
        /// 电影达人|12
        /// </summary>
        [Description("电影达人")]
        MovieDoyen = 12,

        /// <summary>
        /// 我要签到|13
        /// </summary>
        [Description("我要签到")]
        CheckIn = 13,

        /// <summary>
        /// 我的红包|14
        /// </summary>
        [Description("我的红包")]
        RedEnvelope = 14,

        /// <summary>
        /// 登录|15
        /// </summary>
        [Description("登录")]
        Login = 15,

        /// <summary>
        /// 停车场|16
        /// </summary>
        [Description("停车场")]
        Park = 16,

        /// <summary>
        /// 积分兑换|17
        /// </summary>
        [Description("积分兑换")]
        BonusExchange = 17,

        /// <summary>
        /// 逛街达人|18
        /// </summary>
        [Description("逛街达人")]
        ShopingDoyen = 18,

        /// <summary>
        /// 我的优惠券|19
        /// </summary>
        [Description("我的优惠券")]
        MyCoupons = 19,

        /// <summary>
        /// 室内导航|20 
        /// </summary> 
        [Description("室内导航")]
        Map = 20,

        /// <summary>
        /// 会员|21 
        /// </summary> 
        [Description("会员")]
        Member = 21,

        /// <summary>
        /// 卡券|22 
        /// </summary> 
        [Description("卡券（储值卡）")]
        PrePaidCard = 22,

        /// <summary>
        /// 客服|23 
        /// </summary> 
        [Description("一键客服")]
        CustomService = 23,

        /// <summary>
        /// 影院|24 
        /// </summary> 
        [Description("影院")]
        MovieTheatre = 24,

        /// <summary>
        /// 抽奖|25
        /// </summary>
        [Description("抽奖")]
        LuckDraw = 25,

        /// <summary>
        /// 疯抢活动|26 
        /// </summary> 
        [Description("疯抢活动")]
        CrazyActivity = 26,

        /// <summary>
        /// 拍卖会|27 
        /// </summary> 
        [Description("拍卖会")]
        AuctionActivity = 27,

        /// <summary>
        /// 冰场|28 
        /// </summary> 
        [Description("冰场")]
        IceRink = 28,

        /// <summary>
        /// 餐饮商户|29
        /// </summary>
        [Description("餐饮商户")]
        ResShop=29,

        /// <summary>
        /// 扫一扫|30
        /// </summary>
        [Description("扫一扫")]
        Scan=30,

        /// <summary>
        /// HTML页面|90
        /// </summary>
        [Description("HTML页面")]
        HTMLLink = 90,

        /// <summary>
        /// 微信互动单元
        /// </summary>
        [Description("微信互动单元")]
        WeixinActivity = 91,

        /// <summary>
        /// 商家商品|92
        /// </summary>
        [Description("商家商品")]
        ShopItem = 92,

        /// <summary>
        /// 文章|93
        /// </summary>
        [Description("文章")]
        MallNews = 93,

        /// <summary>
        /// 我的|94
        /// </summary>
        [Description("我的")]
        Mine = 94,

        /// <summary>
        /// 敬请期待|95
        /// </summary>
        [Description("敬请期待")]
        Wait = 95,

        /// <summary>
        /// 自助积分|96
        /// </summary>
        [Description("自助积分")]
        SelfIntegral = 96,



        /// <summary>
        /// 积分查询|150
        /// </summary>
        [Description("积分查询")]
        BonusSearch = 150,

        /// <summary>
        /// 会员权益|151
        /// </summary>
        [Description("会员权益")]
        MemberBenefits = 151,

        /// <summary>
        /// 消息|152
        /// </summary>
        [Description("消息")]
        Notice = 152,

        /// <summary>
        /// 意见反馈|153
        /// </summary>
        [Description("意见反馈")]
        Feedback = 153,

        /// <summary>
        /// 我的排号|154
        /// </summary>
        [Description("我的排号")]
        MyQueue = 154,

        /// <summary>
        /// 车场缴费记录|155
        /// </summary>
        [Description("车场缴费记录")]
        ParkOrder = 155,

        /// <summary>
        /// 电影订单|156
        /// </summary>
        [Description("电影订单")]
        MovieOrder = 156,

        /// <summary>
        /// 我的券包|160
        /// </summary>
        [Description("我的券包")]
        CouponPack = 160,

        /// <summary>
        /// 第三方（有赞登陆）|170
        /// </summary>
        [Description("第三方")]
        ThirdParty = 170,
        /// <summary>
        /// 满赠| 173
        /// </summary>
        [Description("满赠")]
        Incentive =173



    }
}
