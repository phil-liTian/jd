using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券变更渠道(渠道代表业务类型)
    /// </summary>
    [Description("券变更渠道")]
    public enum CouponChangeChannelV2 : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 猫管家|1
        /// </summary>
        [Description("猫管家")]
        MallManager = 1,

        /// <summary>
        /// 后台|2
        /// </summary>
        [Description("后台")]
        MP = 2,

        /// <summary>
        /// 口令核销|3
        /// </summary>
        [Description("口令核销")]
        PassWord = 3,

        /// <summary>
        /// 会员系统|4
        /// </summary>
        [Description("会员系统")]
        UserSystem = 4,

        /// <summary>
        /// 停车|5
        /// </summary>
        [Description("停车")]
        Parking = 5,

        /// <summary>
        /// 开放平台|6
        /// </summary>
        [Description("开放平台")]
        OpenPlatform = 6,

        /// <summary>
        /// 团购|7
        /// </summary>
        [Description("团购")]
        Groupbuy = 7,

        /// <summary>
        /// C端用户|8
        /// </summary>
        [Description("C端用户")]
        ClientUser = 8,

        /// <summary>
        /// 活动|9
        /// </summary>
        [Description("活动")]
        Activity = 9,

        /// <summary>
        /// 优惠|10
        /// </summary>
        [Description("优惠")]
        Promotion = 10,

        /// <summary>
        /// 抽奖|11
        /// </summary>
        [Description("抽奖")]
        Lottery = 11,

        /// <summary>
        /// 签到|12
        /// </summary>
        [Description("签到")]
        CheckIn = 12,

        /// <summary>
        /// 打印发券|13
        /// </summary>
        [Description("打印发券")]
        PrintSendCoupon = 13,

        /// <summary>
        /// 后台发券|14
        /// </summary>
        [Description("后台发券")]
        MPSendCoupon = 14,

        /// <summary>
        /// 积分换礼|15
        /// </summary>
        [Description("积分换礼")]
        PointsForGift = 15,

        /// <summary>
        /// 问卷调查|16
        /// </summary>
        [Description("问卷调查")]
        Questionnaire = 16,

        /// <summary>
        /// 兑换码|17
        /// </summary>
        [Description("兑换码")]
        RedemptionCode = 17,

        /// <summary>
        /// 满赠|18
        /// </summary>
        [Description("满赠")]
        Incentive = 18,

        /// <summary>
        /// 盒子|19
        /// </summary>
        [Description("盒子")]
        MallcooShopBox = 19,

        /// <summary>
        /// 收单|20
        /// </summary>
        [Description("收单")]
        ReciveOrder = 20,

        /// <summary>
        /// 礼品卡促销
        /// </summary>
        [Description("礼品卡促销")]
        GiftCard=21,

        /// <summary>
        /// 智能营销 | 22
        /// </summary>
        [Description("智能营销")]
        MarketingAutomation = 22,

        /// <summary>
        /// 运动云勋章 | 23
        /// </summary>
        [Description("运动云勋章")]
        MovementOfCloudMedal = 23,

        /// <summary>
        /// 邀请 | 24
        /// </summary>
        [Description("邀请")]
        Invitation = 24,

        /// <summary>
        /// 电子印章 | 25
        /// </summary>
        [Description("电子印章")]
        ElectronicSeal = 25,

        /// <summary>
        /// 电影院 | 26
        /// </summary>
        [Description("电影院")]
        Cinema = 26,
    }
}
