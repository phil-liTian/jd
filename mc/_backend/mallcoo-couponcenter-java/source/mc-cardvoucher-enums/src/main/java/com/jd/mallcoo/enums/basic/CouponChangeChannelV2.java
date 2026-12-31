package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券变更渠道(渠道代表业务类型)
 */
public enum CouponChangeChannelV2 implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 猫管家|1
     */
    MallManager(1, "猫管家"),

    /**
     * 后台|2
     */
    MP(2, "后台"),

    /**
     * 口令核销|3
     */
    PassWord(3, "口令核销"),

    /**
     * 会员系统|4
     */
    UserSystem(4, "会员系统"),

    /**
     * 停车|5
     */
    Parking(5, "停车"),

    /**
     * 开放平台|6
     */
    OpenPlatform(6, "开放平台"),

    /**
     * 团购|7
     */
    Groupbuy(7, "团购"),

    /**
     * C端用户|8
     */
    ClientUser(8, "C端用户"),

    /**
     * 活动|9
     */
    Activity(9, "活动"),

    /**
     * 优惠|10
     */
    Promotion(10, "优惠"),

    /**
     * 抽奖|11
     */
    Lottery(11, "抽奖"),

    /**
     * 签到|12
     */
    CheckIn(12, "签到"),

    /**
     * 打印发券|13
     */
    PrintSendCoupon(13, "打印发券"),

    /**
     * 后台发券|14
     */
    MPSendCoupon(14, "后台发券"),

    /**
     * 积分换礼|15
     */
    PointsForGift(15, "积分换礼"),

    /**
     * 问卷调查|16
     */
    Questionnaire(16, "问卷调查"),

    /**
     * 兑换码|17
     */
    RedemptionCode(17, "兑换码"),

    /**
     * 满赠|18
     */
    Incentive(18, "满赠"),

    /**
     * 盒子|19
     */
    MallcooShopBox(19, "盒子"),

    /**
     * 收单|20
     */
    ReciveOrder(20, "收单"),

    /**
     * 礼品卡促销|21
     */
    GiftCard(21, "礼品卡促销"),

    /**
     * 智能营销|22
     */
    MarketingAutomation(22, "智能营销"),

    /**
     * 运动云勋章|23
     */
    MovementOfCloudMedal(23, "运动云勋章"),

    /**
     * 邀请|24
     */
    Invitation(24, "邀请"),

    /**
     * 电子印章|25
     */
    ElectronicSeal(25, "电子印章"),

    /**
     * 电影院|26
     */
    Cinema(26, "电影院"),

    /**
     * 生日礼|27
     */
    BirthdayGift(27, "生日礼"),

    /**
     * 升级礼|28
     */
    UpgradeGift(28, "升级礼"),

    /**
     * 微信券系统|29
     */
    WechatVoucherSystem(29, "微信券系统"),

    /**
     * 开卡|30
     */
    OpenCard(30, "开卡"),

    /**
     * IMS主动|31
     */
    MarketingAutomationActive(31, "IMS主动"),

    /**
     * IMS自动实时|32
     */
    MarketingAutomationRealTime(32, "IMS自动实时"),

    /**
     * IMS自动定时|33
     */
    MarketingAutomationTiming(33, "IMS自动定时"),

    /**
     * 电商|34
     */
    ShoppingMall(34, "电商"),

    /**
     * 青蛙券|35
     */
    FrogPro(35, "青蛙券"),

    /**
     * 社群-圈子|36
     */
    CommunityCircle(36, "社群-圈子"),

    /**
     * IMS主动(集团)|37
     */
    MarketingAutomationActive_Group(37, "IMS主动(集团)"),

    /**
     * IMS自动实时(集团)|38
     */
    MarketingAutomationRealTime_Group(38, "IMS自动实时(集团)"),

    /**
     * IMS自动定时(集团)|39
     */
    MarketingAutomationTiming_Group(39, "IMS自动定时(集团)"),

    /**
     * 满赠(集团)|40
     */
    Incentive_Group(40, "满赠(集团)"),

    /**
     * 套餐大礼包|41
     */
    PackageSpree(41, "套餐大礼包"),

    /**
     * 买单|42
     */
    MallcooPay(42, "买单"),

    /**
     * 定制扫码积分|43
     */
    SYGJActivity(43, "定制扫码积分"),

    /**
     * 营销游戏|44
     */
    AppStoreLottery(44, "营销游戏"),

    /**
     * 白得|45
     */
    BaiDe(45, "白得"),

    /**
     * 领券中心|46
     */
    CouGetHub(46, "领券中心"),

    /**
     * 定制任务机制系统|47
     */
    CDCustomTaskSystem(47, "定制任务机制系统"),

    /**
     * 天环广场试用商品券|48
     */
    TrialProduct(48, "天环广场试用商品券"),

    /**
     * 天环广场试用奖励|49
     */
    TrialAward(49, "天环广场试用奖励"),

    /**
     * 勋章|50
     */
    Medal(50, "勋章"),

    /**
     * 音乐喷泉|51
     */
    MusicalFountain(51, "音乐喷泉"),

    /**
     * IFS定制消费积分换券|52
     */
    IFSConsume(52, "IFS定制消费积分换券"),

    /**
     * park1903储值卡券核销|53
     */
    ParkDepositUse(53, "park1903储值卡券核销"),

    /**
     * 前滩太古里-智能跑道|54
     */
    SportReward(54, "前滩太古里-智能跑道"),

    /**
     * IFS定制Office Club会员发券|55
     */
    IFSOfficeClubCoupon(55, "IFS定制Office Club会员发券"),

    /**
     * 云闪付券系统|56
     */
    YunShanFuCouponSystem(56, "云闪付券系统"),

    /**
     * 卡券-券码导出|57
     */
    Coupon_CodeExport(57, "券码添加"),

    /**
     * 卡券-领取码|58
     */
    Coupon_GetCode(58, "领取码添加"),

    /**
     * 定制积分换礼活动|59
     */
    CustomGiftActivity(59, "定制积分换礼活动"),

    /**
     * 荟聚服务-物品领取|60
     */
    GoodScollection(60, "物品领取"),

    /**
     * 荟聚服务-礼品包装|61
     */
    GiftWrapping(61, "礼品包装"),

    /**
     * 渝北吾悦-到店打卡|62
     */
    YuBei_ShopPunchIn(62, "到店打卡"),

    /**
     * 吾悦-商户券营销|63
     */
    WuYue_ShopRule_Marketing(63, "商户券营销"),

    /**
     * 渝北吾悦-预约抽签|64
     */
    WuYue_Appointment_Draw(64, "预约抽签"),

    /**
     * 长宁八八定制停车券核销|65
     */
    CustomChangning88ParkCoupon(65, "长宁八八定制停车券核销"),

    /**
     * 新鸿基撤销核销|66
     */
    XHG_CancelVerifi(66, "新鸿基撤销核销"),

    /**
     * 尚嘉中心-消费返现|67
     */
    SJZX_ConsumeReturnMoney(67, "尚嘉中心-消费返现"),

    /**
     * 付费会员（作废券使用）|68
     */
    MemberPro(68, "付费会员"),

    /**
     * 成都天府大悦城-定制新人礼|69
     */
    DYCGiftPackage(69, "成都天府大悦城-定制新人礼"),

    /**
     * 券手动操作|70
     */
    CouponManual(70, "券手动操作"),

    /**
     * 定制核销券|71
     */
    Custom_Use_Coupon(71, "定制核销券"),

    /**
     * 企业微信|72
     */
    Wecom(72, "企业微信"),

    /**
     * 支付宝专用金|73
     */
    AlipayPvc(73, "支付宝专用金"),

    /**
     * 星河-提货卡|74
     */
    StoredValueCard(74, "星河-提货卡"),

    /**
     * 电商（抖音）|75
     */
    ShoppingMall_Tiktok(75, "电商（抖音）");

    private final int code;
    private final String desc;

    CouponChangeChannelV2(int code, String desc) {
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
