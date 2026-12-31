package com.jd.mallcoo.tuan.common.enums;

public enum BonusAction implements CommonEnum {
    BonusSum(0, "总积分"),
    Cost(1, "消费积分"),
    CostScan(2, "小票扫码积分"),
    CostPhotograph(3, "小票拍照积分"),
    Manual(4, "手动调整"),
    Game(5, "游戏发放积分"),
    Lottery(6, "抽奖发放积分"),
    SignIn(7, "签到发放积分"),
    Activity(8, "参与活动发放积分"),
    Groupon(9, "参与团购发放积分"),
    NewUser(10, "新用户奖励积分"),
    MobileVeryCode(11, "手机验证奖励"),
    PersonInfo(12, "完善个人资料"),
    Question(13, "回答问卷"),
    ReserveSeat(14, "在线订座"),
    Order(15, "在线点菜"),
    LineUp(16, "排号奖励"),
    Comment(17, "发表评论"),
    UseCoupon(18, "使用优惠券"),
    UseGrouponCoupon(19, "使用团购券"),
    CustomerServicePlatform(20, "客服台积分"),
    GiftReturn(21, "礼品返还"),
    FullGift(22, "满赠赠送积分"),
    PromotionReward(23, "促销奖励"),
    MemberRights(24, "会员权益"),
    TaskReward(25, "任务奖励"),
    SignIn_ForOther(26, "第三方签到积分"),
    MallcooGold(27, "兑换获得金币"),
    MergeMallCard(100, "微信合并会员卡"),
    YunshanfuMultipleBonus(101, "云闪付多倍积分"),
    Gift_Redu(1000, "礼品兑换"),
    Product_Redu(1001, "电商"),
    Activity_Redu(1002, "活动扣积分"),
    Game_Redu(1003, "积分游戏"),
    ParkCoupon_Redu(1004, "积分换停车券"),
    CashCoupon_Redu(1005, "积分换现金券"),
    MovieTicket_Redu(1006, "积分换电影票"),
    ProductReservation_Redu(1007, "畅销商品预定"),
    ServiceReservation_Redu(1008, "服务预定"),
    ParkFee_Redu(1009, "积分抵停车费"),
    Groupon_Redu(1010, "积分抵团购"),
    Auction_Redu(1011, "竞拍"),
    Lottery_Redu(1022, "抽奖积分兑换"),
    BonusClear_Redu(1023, "积分清零"),
    FullGift_Redu(1024, "满赠扣除积分"),
    Cost_Rede(1025, "积分抵线下消费"),
    ResBookingSeat_Redu(1026, "订座扣减积分"),
    ResQueue_Redu(1027, "排号扣减积分"),
    ParkFeeMianmi_Redu(1028, "积分免密抵停车费"),
    BonusCoupon_Redu(1029, "积分换券"),
    Tmall_Redu(1030, "天猫积分兑换"),
    BookParking(1031, "预定车位"),
    BookParkingExtend(1032, "延长预约车位"),
    MallcooGold_Redu(1033, "兑换金币"),
    MMallcooPay_Redu(1034, "买单金额抵扣"),
    GoodsLease_Redu(1035, "物品租借抵扣"),
    SmartVend_Redu(1036, "会员礼品站抵扣"),
    YunshanfuMultipleBonus_Redu(1037, "云闪付多倍积分扣减"),
    SmartVend_Deduction(1038, "会员礼品站扣减"),
    Activity_Redu_Return(2100, "积分参加活动返还"),
    Cost_Return(2101, "退货退积分"),
    Product_Redu_Return(2102, "电商积分退还"),
    FullGift_Return(2103, "满赠赠送退还积分"),
    FullGift_Redu_Return(2104, "满赠扣除退还积分"),
    ResBookingSeat_Redu_Return(2105, "订座退积分"),
    ResQueue_Redu_Return(2106, "排号退积分"),
    ParkFee_Redu_Return(2017, "积分抵停车费退还"),
    ParkFeeMianmi_Redu_Return(2018, "积分免密抵停车费退还"),
    Tmall_Redu_Return(2019, "天猫积分兑换退还"),
    MovieTicket_Redu_Return(2020, "积分换电影票退还"),
    BookParking_Return(2021, "预定车位退还"),
    BookParkingExtend_Return(2022, "积分延长预约车位退还"),
    Groupon_Redu_Return(2023, "积分抵团购退还"),
    PromotionReward_Return(2024, "促销奖励退还"),
    MallcooGold_Redu_Return(2025, "兑换金币退还"),
    MallcooGold_Return(2026, "兑换获得金币退还"),
    MMallcooPay_Redu_Return(2027, "买单金额抵扣退还"),
    MemberPro_Rights_Return(2028, "付费会员退款退权益"),
    SmartVend_Redu_Return(2029, "会员礼品站抵扣退还"),
    GoodsLease_Redu_Return(2030, "物品租借抵扣退还"),
    SmartVend_Deduction_Return(2031, "会员礼品站扣减退还"),
    Others(2000, "其他"),
    OffLine(2001, "线下积分");

    private final int code;
    private final String desc;

    BonusAction(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}