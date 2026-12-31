package com.jd.mallcoo.tuan.common.enums;

/**
 * 券变更渠道(渠道代表业务类型)
 */
public enum CouponChangeChannelV2 implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    MallManager(1, "猫管家"),
    MP(2, "后台"),
    PassWord(3, "口令核销"),
    UserSystem(4, "会员系统"),
    Parking(5, "停车"),
    OpenPlatform(6, "开放平台"),
    Groupbuy(7, "团购"),
    ClientUser(8, "C端用户"),
    Activity(9, "活动"),
    Promotion(10, "优惠"),
    Lottery(11, "抽奖"),
    CheckIn(12, "签到"),
    PrintSendCoupon(13, "打印发券"),
    MPSendCoupon(14, "后台发券"),
    PointsForGift(15, "积分换礼"),
    Questionnaire(16, "问卷调查"),
    RedemptionCode(17, "兑换码"),
    Incentive(18, "满赠"),
    MallcooShopBox(19, "盒子"),
    ReciveOrder(20, "收单"),
    GiftCard(21, "礼品卡促销"),
    MarketingAutomation(22, "智能营销"),
    MovementOfCloudMedal(23, "运动云勋章"),
    Invitation(24, "邀请"),
    ElectronicSeal(25, "电子印章"),
    Cinema(26, "电影院"),
    BirthdayGift(27, "生日礼"),
    UpgradeGift(28, "升级礼"),
    WechatVoucherSystem(29, "微信券系统"),
    OpenCard(30, "开卡"),
    MarketingAutomationActive(31, "IMS主动"),
    MarketingAutomationRealTime(32, "IMS自动实时"),
    MarketingAutomationTiming(33, "IMS自动定时"),
    ShoppingMall(34, "电商"),
    FrogPro(35, "青蛙券"),
    CommunityCircle(36, "社群-圈子"),
    MarketingAutomationActive_Group(37, "IMS主动(集团)"),
    MarketingAutomationRealTime_Group(38, "IMS自动实时(集团)"),
    MarketingAutomationTiming_Group(39, "IMS自动定时(集团)"),
    Incentive_Group(40, "满赠(集团)"),
    PackageSpree(41, "套餐大礼包"),
    MallcooPay(42, "买单"),
    SYGJActivity(43, "定制扫码积分"),
    AppStoreLottery(44, "营销游戏"),
    BaiDe(45, "白得"),
    CouGetHub(46, "领券中心"),
    CDCustomTaskSystem(47, "定制任务机制系统"),
    TrialProduct(48, "天环广场试用商品券"),
    TrialAward(49, "天环广场试用奖励"),
    Medal(50, "勋章"),
    MusicalFountain(51, "音乐喷泉"),
    IFSConsume(52, "IFS定制消费积分换券"),
    ParkDepositUse(53, "park1903储值卡券核销"),
    SportReward(54, "前滩太古里-智能跑道"),
    IFSOfficeClubCoupon(55, "IFS定制Office Club会员发券"),
    YunShanFuCouponSystem(56, "云闪付券系统"),
    Coupon_CodeExport(57, "券码添加"),
    Coupon_GetCode(58, "领取码添加"),
    CustomGiftActivity(59, "定制积分换礼活动"),
    GoodScollection(60, "物品领取"),
    GiftWrapping(61, "礼品包装"),
    YuBei_ShopPunchIn(62, "到店打卡"),
    WuYue_ShopRule_Marketing(63, "商户券营销"),
    WuYue_Appointment_Draw(64, "预约抽签"),
    CustomChangning88ParkCoupon(65, "长宁八八定制停车券核销"),
    XHG_CancelVerifi(66, "新鸿基撤销核销"),
    SJZX_ConsumeReturnMoney(67, "尚嘉中心-消费返现"),
    MemberPro(68, "付费会员"),
    DYCGiftPackage(69, "成都天府大悦城-定制新人礼"),
    CouponManual(70, "券手动操作"),
    Custom_Use_Coupon(71, "定制核销券"),
    Wecom(72, "企业微信"),
    AlipayPvc(73, "支付宝专用金");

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
