using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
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
        [Description("")]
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
        GiftCard = 21,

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

        /// <summary>
        /// 生日礼 | 27
        /// </summary>
        [Description("生日礼")]
        BirthdayGift = 27,

        /// <summary>
        /// 升级礼 | 28
        /// </summary>
        [Description("升级礼")]
        UpgradeGift = 28,

        /// <summary>
        /// 微信券系统 | 29
        /// </summary>
        [Description("微信券系统")]
        WechatVoucherSystem = 29,

        /// <summary>
        /// 开卡 | 30
        /// </summary>
        [Description("开卡")]
        OpenCard = 30,

        /// <summary>
        /// IMS主动 | 31
        /// </summary>
        [Description("IMS主动")]
        MarketingAutomationActive = 31,

        /// <summary>
        /// IMS自动实时 | 32
        /// </summary>
        [Description("IMS自动实时")]
        MarketingAutomationRealTime = 32,

        /// <summary>
        /// IMS自动定时 | 33
        /// </summary>
        [Description("IMS自动定时")]
        MarketingAutomationTiming = 33,

        /// <summary>
        /// 电商 | 34
        /// </summary>
        [Description("电商")]
        ShoppingMall = 34,

        /// <summary>
        /// 青蛙券 | 35
        /// </summary>
        [Description("青蛙券")]
        FrogPro = 35,

        /// <summary>
        /// 社群-圈子 | 36
        /// </summary>
        [Description("社群-圈子")]
        CommunityCircle = 36,

        /// <summary>
        /// IMS主动(集团) | 37
        /// </summary>
        [Description("IMS主动(集团)")]
        MarketingAutomationActive_Group = 37,

        /// <summary>
        /// IMS自动实时(集团) | 38
        /// </summary>
        [Description("IMS自动实时(集团)")]
        MarketingAutomationRealTime_Group = 38,

        /// <summary>
        /// IMS自动定时(集团) | 39
        /// </summary>
        [Description("IMS自动定时(集团)")]
        MarketingAutomationTiming_Group = 39,

        /// <summary>
        /// 满赠(集团)|40
        /// </summary>
        [Description("满赠(集团)")]
        Incentive_Group = 40,

        /// <summary>
        /// 套餐大礼包 | 41
        /// </summary>
        [Description("套餐大礼包")]
        PackageSpree = 41,

        /// <summary>
        /// 买单 | 42
        /// </summary>
        [Description("买单")]
        MallcooPay = 42,

        /// <summary>
        /// 定制扫码积分 | 43
        /// </summary>
        [Description("定制扫码积分")]
        SYGJActivity = 43,

        /// <summary>
        /// 营销游戏 | 44
        /// </summary>
        [Description("营销游戏")]
        AppStoreLottery = 44,

        /// <summary>
        /// 白得 | 45
        /// </summary>
        [Description("白得")]
        BaiDe = 45,

        /// <summary>
        /// 领券中心 | 46
        /// </summary>
        [Description("领券中心")]
        CouGetHub = 46,

        /// <summary>
        /// 定制任务机制系统 | 47
        /// </summary>
        [Description("定制任务机制系统")]
        CDCustomTaskSystem = 47,

        /// <summary>
        /// 天环广场试用商品券 | 48
        /// </summary>
        [Description("天环广场试用商品券")]
        TrialProduct = 48,

        /// <summary>
        /// 天环广场试用奖励 | 48
        /// </summary>
        [Description("天环广场试用奖励")]
        TrialAward = 49,

        /// <summary>
        /// 勋章 | 50
        /// </summary>
        [Description("勋章")]
        Medal = 50,

        /// <summary>
        /// 音乐喷泉 | 51
        /// 注：只核销，不发券
        /// </summary>
        [Description("音乐喷泉")]
        MusicalFountain = 51,

        /// <summary>
        /// IFS定制消费积分换券 | 52
        /// </summary>
        [Description("IFS定制消费积分换券")]
        IFSConsume = 52,

        /// <summary>
        /// park1903储值卡券核销 | 53
        /// 注：只核销，不发券
        /// </summary>
        [Description("park1903储值卡券核销")]
        ParkDepositUse = 53,

        /// <summary>
        /// 前滩太古里-智能跑道 | 54
        /// </summary>
        [Description("前滩太古里-智能跑道")]
        SportReward = 54,

        /// <summary>
        /// IFS定制Office Club会员发券 | 55
        /// </summary>
        [Description("IFS定制Office Club会员发券")]
        IFSOfficeClubCoupon = 55,

        /// <summary>
        /// 卡券-券码导出 | 57
        /// </summary>
        [Description("券码添加")]
        Coupon_CodeExport = 57,

        /// <summary>
        /// 卡券-领取码 | 58
        /// </summary>
        [Description("领取码添加")]
        Coupon_GetCode = 58,

        /// <summary>
        /// 定制积分换礼活动 | 59
        /// </summary>
        [Description("定制积分换礼活动")]
        CustomGiftActivity = 59,

        /// <summary>
        /// 荟聚服务-物品领取 | 60
        /// </summary>
        [Description("物品领取")]
        GoodScollection = 60,

        /// <summary>
        /// 荟聚服务-礼品包装 | 61
        /// </summary>
        [Description("礼品包装")]
        GiftWrapping = 61,

        /// <summary>
        /// 渝北吾悦-到店打卡 | 62
        /// </summary>
        [Description("到店打卡")]
        YuBei_ShopPunchIn = 62,

        /// <summary>
        /// 吾悦-商户券营销 | 63
        /// </summary>
        [Description("商户券营销")]
        WuYue_ShopRule_Marketing = 63,

        /// <summary>
        /// 渝北吾悦-预约抽签 | 64
        /// </summary>
        [Description("预约抽签")]
        WuYue_Appointment_Draw = 64,

        /// <summary>
        /// 长宁八八定制停车券核销 | 65
        /// </summary>
        [Description("长宁八八定制停车券核销")]
        CustomChangning88ParkCoupon = 65,

        /// <summary>
        /// 新鸿基撤销核销 | 66
        /// </summary>
        [Description("新鸿基撤销核销")]
        XHG_CancelVerifi = 66,

        /// <summary>
        /// 尚嘉中心-消费返现 | 67
        /// </summary>
        [Description("尚嘉中心-消费返现")]
        SJZX_ConsumeReturnMoney = 67,

        /// <summary>
        /// 付费会员（作废券使用） | 68
        /// </summary>
        [Description("付费会员")]
        MemberPro = 68,

        /// <summary>
        /// 成都天府大悦城-定制新人礼 | 69
        /// </summary>
        [Description("成都天府大悦城-定制新人礼")]
        DYCGiftPackage = 69,

        /// <summary>
        /// 券手动操作 | 70
        /// </summary>
        [Description("券手动操作")]
        CouponManual = 70,

        /// <summary>
        /// 定制核销券 | 71
        /// </summary>
        [Description("定制核销券")]
        Custom_Use_Coupon = 71,

        /// <summary>
        /// 企业微信 | 72
        /// </summary>
        [Description("企业微信")]
        Wecom = 72,

        /// <summary>
        /// 支付宝专用金 | 73
        /// </summary>
        [Description("支付宝专用金")]
        AlipayPvc = 73,

        /// <summary>
        /// 星河-提货卡 | 74
        /// </summary>
        [Description("星河-提货卡")]
        StoredValueCard = 74,

        /// <summary>
        /// 电商（抖音） | 75
        /// </summary>
        [Description("电商（抖音）")]
        ShoppingMall_Tiktok = 75,

        /// <summary>
        /// 停车缴费加购 | 76
        /// </summary>
        [Description("停车缴费加购")]
        ParkingAdditional = 76,

        /// <summary>
        /// 宜家券系统 | 77
        /// </summary>
        [Description("宜家券系统")]
        IkeaCouponSystem = 77,

        /// <summary>
        /// 型动计划 | 78
        /// </summary>
        [Description("型动计划")]
        XingdongPlan = 78,
    }
}
