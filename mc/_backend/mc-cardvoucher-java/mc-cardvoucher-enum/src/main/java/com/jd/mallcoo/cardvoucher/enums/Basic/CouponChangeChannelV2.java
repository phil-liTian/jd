package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券变更渠道(渠道代表业务类型)
 */
public enum CouponChangeChannelV2 implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),
    
    /**
     * 猫管家
     */
    MallManager(1, "猫管家"),
    
    /**
     * 后台
     */
    MP(2, "后台"),
    
    /**
     * 口令核销
     */
    PassWord(3, "口令核销"),
    
    /**
     * 会员系统
     */
    UserSystem(4, "会员系统"),
    
    /**
     * 停车
     */
    Parking(5, "停车"),
    
    /**
     * 开放平台
     */
    OpenPlatform(6, "开放平台"),
    
    /**
     * 团购
     */
    Groupbuy(7, "团购"),
    
    /**
     * C端用户
     */
    ClientUser(8, "C端用户"),
    
    /**
     * 活动
     */
    Activity(9, "活动"),
    
    /**
     * 优惠
     */
    Promotion(10, "优惠"),
    
    /**
     * 抽奖
     */
    Lottery(11, "抽奖"),
    
    /**
     * 签到
     */
    CheckIn(12, "签到"),
    
    /**
     * 打印发券
     */
    PrintSendCoupon(13, "打印发券"),
    
    /**
     * 后台发券
     */
    MPSendCoupon(14, "后台发券"),
    
    /**
     * 积分换礼
     */
    PointsForGift(15, "积分换礼"),
    
    /**
     * 问卷调查
     */
    Questionnaire(16, "问卷调查"),
    
    /**
     * 兑换码
     */
    RedemptionCode(17, "兑换码"),
    
    /**
     * 满赠
     */
    Incentive(18, "满赠"),
    
    /**
     * 盒子
     */
    MallcooShopBox(19, "盒子"),
    
    /**
     * 收单
     */
    ReciveOrder(20, "收单"),
    
    /**
     * 礼品卡促销
     */
    GiftCard(21, "礼品卡促销"),
    
    /**
     * 智能营销
     */
    MarketingAutomation(22, "智能营销"),
    
    /**
     * 运动云勋章
     */
    MovementOfCloudMedal(23, "运动云勋章"),
    
    /**
     * 邀请
     */
    Invitation(24, "邀请"),
    
    /**
     * 电子印章
     */
    ElectronicSeal(25, "电子印章"),
    
    /**
     * 电影院
     */
    Cinema(26, "电影院"),
    
    /**
     * 生日礼
     */
    BirthdayGift(27, "生日礼"),
    
    /**
     * 升级礼
     */
    UpgradeGift(28, "升级礼"),
    
    /**
     * 微信券系统
     */
    WechatVoucherSystem(29, "微信券系统"),
    
    /**
     * 开卡
     */
    OpenCard(30, "开卡"),
    
    /**
     * IMS主动
     */
    MarketingAutomationActive(31, "IMS主动"),
    
    /**
     * IMS自动实时
     */
    MarketingAutomationRealTime(32, "IMS自动实时"),
    
    /**
     * IMS自动定时
     */
    MarketingAutomationTiming(33, "IMS自动定时"),
    
    /**
     * 电商
     */
    ShoppingMall(34, "电商"),
    
    /**
     * 青蛙券
     */
    FrogPro(35, "青蛙券"),
    
    /**
     * 社群-圈子
     */
    CommunityCircle(36, "社群-圈子"),
    
    /**
     * IMS主动(集团)
     */
    MarketingAutomationActive_Group(37, "IMS主动(集团)"),
    
    /**
     * IMS自动实时(集团)
     */
    MarketingAutomationRealTime_Group(38, "IMS自动实时(集团)"),
    
    /**
     * IMS自动定时(集团)
     */
    MarketingAutomationTiming_Group(39, "IMS自动定时(集团)"),
    
    /**
     * 满赠(集团)
     */
    Incentive_Group(40, "满赠(集团)"),
    
    /**
     * 套餐大礼包
     */
    PackageSpree(41, "套餐大礼包"),
    
    /**
     * 买单
     */
    MallcooPay(42, "买单"),
    
    /**
     * 定制扫码积分
     */
    SYGJActivity(43, "定制扫码积分"),
    
    /**
     * 营销游戏
     */
    AppStoreLottery(44, "营销游戏"),
    
    /**
     * 白得
     */
    BaiDe(45, "白得"),
    
    /**
     * 领券中心
     */
    CouGetHub(46, "领券中心"),
    
    /**
     * 定制任务机制系统
     */
    CDCustomTaskSystem(47, "定制任务机制系统"),
    
    /**
     * 天环广场试用商品券
     */
    TrialProduct(48, "天环广场试用商品券"),
    
    /**
     * 天环广场试用奖励
     */
    TrialAward(49, "天环广场试用奖励"),
    
    /**
     * 勋章
     */
    Medal(50, "勋章"),
    
    /**
     * 音乐喷泉
     * 注：只核销，不发券
     */
    MusicalFountain(51, "音乐喷泉"),
    
    /**
     * IFS定制消费积分换券
     */
    IFSConsume(52, "IFS定制消费积分换券"),
    
    /**
     * park1903储值卡券核销
     * 注：只核销，不发券
     */
    ParkDepositUse(53, "park1903储值卡券核销"),
    
    /**
     * 前滩太古里-智能跑道
     */
    SportReward(54, "前滩太古里-智能跑道"),
    
    /**
     * IFS定制Office Club会员发券
     */
    IFSOfficeClubCoupon(55, "IFS定制Office Club会员发券"),
    
    /**
     * 券码添加
     */
    Coupon_CodeExport(57, "券码添加"),
    
    /**
     * 领取码添加
     */
    Coupon_GetCode(58, "领取码添加"),
    
    /**
     * 定制积分换礼活动
     */
    CustomGiftActivity(59, "定制积分换礼活动"),
    
    /**
     * 物品领取
     */
    GoodScollection(60, "物品领取"),
    
    /**
     * 礼品包装
     */
    GiftWrapping(61, "礼品包装"),
    
    /**
     * 到店打卡
     */
    YuBei_ShopPunchIn(62, "到店打卡"),
    
    /**
     * 商户券营销
     */
    WuYue_ShopRule_Marketing(63, "商户券营销"),
    
    /**
     * 预约抽签
     */
    WuYue_Appointment_Draw(64, "预约抽签"),
    
    /**
     * 长宁八八定制停车券核销
     */
    CustomChangning88ParkCoupon(65, "长宁八八定制停车券核销"),
    
    /**
     * 新鸿基撤销核销
     */
    XHG_CancelVerifi(66, "新鸿基撤销核销"),
    
    /**
     * 尚嘉中心-消费返现
     */
    SJZX_ConsumeReturnMoney(67, "尚嘉中心-消费返现"),
    
    /**
     * 付费会员
     */
    MemberPro(68, "付费会员"),
    
    /**
     * 成都天府大悦城-定制新人礼
     */
    DYCGiftPackage(69, "成都天府大悦城-定制新人礼"),
    
    /**
     * 券手动操作
     */
    CouponManual(70, "券手动操作"),
    
    /**
     * 定制核销券
     */
    Custom_Use_Coupon(71, "定制核销券"),
    
    /**
     * 企业微信
     */
    Wecom(72, "企业微信"),
    
    /**
     * 支付宝专用金
     */
    AlipayPvc(73, "支付宝专用金"),
    
    /**
     * 星河-提货卡
     */
    StoredValueCard(74, "星河-提货卡"),
    
    /**
     * 电商（抖音）
     */
    ShoppingMall_Tiktok(75, "电商（抖音）"),
    
    /**
     * 停车缴费加购
     */
    ParkingAdditional(76, "停车缴费加购"),
    
    /**
     * 宜家券系统
     */
    IkeaCouponSystem(77, "宜家券系统"),
    
    /**
     * 型动计划
     */
    XingdongPlan(78, "型动计划"),
    
    /**
     * 券码导出
     */
    CouponCodeExport(79, "券码导出");
    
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
