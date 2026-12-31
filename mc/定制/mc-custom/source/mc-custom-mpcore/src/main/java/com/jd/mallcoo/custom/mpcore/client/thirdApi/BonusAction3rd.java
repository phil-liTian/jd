package com.jd.mallcoo.custom.mpcore.client.thirdApi;

import java.security.PublicKey;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class BonusAction3rd {
    public BonusAction3rd(Integer code, String en_code, String description) {
        this.en_code=en_code;
        this.code = code;
        this.description = description;
    }


    private Integer code;
    private String en_code;
    private String description;


    private static Map<Integer, BonusAction3rd> mapping = new HashMap<>() {{
        put(1002, new BonusAction3rd(14, "Activity", "积分参加活动"));
        put(7, new BonusAction3rd(13, "CheckIn", "签到送积分"));
        put(17, new BonusAction3rd(22, "Comment", "评论送积分"));
        put(1000, new BonusAction3rd(4, "ExchangeGift", "积分换礼"));
        put(1003,new BonusAction3rd(15, "Game", "积分参与游戏"));
        put(1010,new BonusAction3rd(20, "Groupon", "积分抵团购"));
        put(12,new BonusAction3rd(11, "Information", "完善资料送积分"));
        put(8,new BonusAction3rd(12, "JoinActivity", "参与活动"));
        put(13,new BonusAction3rd(24, "JoinQuestionNaire", "参与问卷调查"));
        put(1006,new BonusAction3rd(17, "MovieTicket", "积分换电影票"));
        put(1004,new BonusAction3rd(16, "ParkCoupon", "积分换停车券"));
        put(1009,new BonusAction3rd(18, "ParkFee", "积分抵停车费"));
        put(5,new BonusAction3rd(9, "ParticipateGame", "游戏送积分"));
        put(1001,new BonusAction3rd(19, "Product", "积分抵商品"));
        put(10,new BonusAction3rd(6, "Register", "注册送积分"));
        put(2,new BonusAction3rd(1, "SweepConsumptionSmallTicket", "扫码积分"));
        put(18,new BonusAction3rd(23, "UseCoupon", "使用优惠券"));
        put(19,new BonusAction3rd(5, "UseGrouponCoupon", "团购券送积分"));
        put(6,new BonusAction3rd(25, "Lottery", "抽奖送积分"));
        put(1022,new BonusAction3rd(26, "Lottery_Redu", "抽奖积分兑换"));
        put(1028,new BonusAction3rd(1028, "ParkFeeMianmi_Redu", "积分免密抵停车费"));
        put(2017,new BonusAction3rd(28, "ParkFee_Redu", "积分退还"));
        put(2018,new BonusAction3rd(29, "ParkFeeMianmi_Redu_Return", "积分免密退还"));
        put(4,new BonusAction3rd(204, "Manual", "手动调整"));
        put(9,new BonusAction3rd(209, "JoinGroupon", "参与团购发放积分"));
        put(11,new BonusAction3rd(211, "MobileVeryCode", "手机验证奖励"));
        put(21,new BonusAction3rd(221, "GiftReturn", "礼品返还"));
        put(22,new BonusAction3rd(222, "FullGift", "满赠赠送积分"));
        put(23,new BonusAction3rd(223, "PromotionReward", "促销奖励"));
        put(24,new BonusAction3rd(224, "MemberRights", "会员权益"));
        put(25,new BonusAction3rd(225, "TaskReward", "任务奖励"));
        put(100,new BonusAction3rd(300, "MergeMallCard", "微信合并会员卡"));
        put(1005,new BonusAction3rd(1005, "CashCoupon_Redu", "积分换现金券"));
        put(1007,new BonusAction3rd(1007, "ProductReservation_Redu", "畅销商品预定"));
        put(1008,new BonusAction3rd(1008, "ServiceReservation_Redu", "服务预定"));
        put(1011,new BonusAction3rd(1011, "Auction_Redu", "竞拍"));
        put(1023,new BonusAction3rd(1023, "BonusClear_Redu", "积分清零"));
        put(1024,new BonusAction3rd(1024, "FullGift_Redu", "满赠扣除积分"));
        put(1025,new BonusAction3rd(1025, "Cost_Rede", "积分抵线下消费"));
        put(1026,new BonusAction3rd(1026, "ResBookingSeat_Redu", "订座扣减积分"));
        put(1027,new BonusAction3rd(1027, "ResQueue_Redu", "排号扣减积分"));
        put(1029,new BonusAction3rd(1029, "BonusCoupon_Redu", "积分换券"));
        put(2100,new BonusAction3rd(2100, "Activity_Redu_Return", "活动退积分"));
        put(2101,new BonusAction3rd(2101, "Cost_Return", "退货退积分"));
        put(2102,new BonusAction3rd(2102, "Product_Redu_Return", "积分抵商品退还"));
        put(2103,new BonusAction3rd(2103, "FullGift_Return", "满赠赠送退还积分"));
        put(2104,new BonusAction3rd(2104, "FullGift_Redu_Return", "满赠扣除退还积分"));
        put(2105,new BonusAction3rd(2105, "ResBookingSeat_Redu_Return", "订座退积分"));
        put(2106,new BonusAction3rd(2106, "ResQueue_Redu_Return", "排号退积分"));
        put(2000,new BonusAction3rd(2000, "Others", "其他"));
        put(2001,new BonusAction3rd(2001, "OffLine", "线下积分"));
        put(2024,new BonusAction3rd(2024, "PromotionReward_Return", "促销奖励退还"));
        put(26,new BonusAction3rd(301, "SignIn_ForOther", "第三方签到积分"));
        put(27,new BonusAction3rd(27, "MallcooGold", "兑换获得金币"));
        put(1030,new BonusAction3rd(1030, "Tmall_Redu", "天猫积分兑换"));
        put(1031,new BonusAction3rd(1031, "BookParking", "预定车位"));
        put(1032,new BonusAction3rd(1032, "BookParkingExtend", "延长预约车位"));
        put(1033,new BonusAction3rd(1033, "MallcooGold_Redu", "兑换扣减金币"));
        put(1034,new BonusAction3rd(1034, "MMallcooPay_Redu", "买单金额抵扣"));
        put(1035,new BonusAction3rd(1035, "GoodsLease_Redu", "物品租借抵扣"));
        put(2019,new BonusAction3rd(2019, "Tmall_Redu_Return", "天猫积分兑换退还"));
        put(2020,new BonusAction3rd(2020, "MovieTicket_Redu_Return", "积分换电影票退还"));
        put(2021,new BonusAction3rd(2021, "BookParking_Return", "预定车位退还"));
        put(2022,new BonusAction3rd(2022, "BookParkingExtend_Return", "积分延长预约车位退还"));
        put(2023,new BonusAction3rd(2023, "Groupon_Redu_Return", "积分抵团购退还"));
        put(2025,new BonusAction3rd(2025, "MallcooGold_Redu_Return", "兑换金币退还"));
        put(2026,new BonusAction3rd(2026, "MallcooGold_Return", "兑换获得金币退还"));
        put(2027,new BonusAction3rd(2027, "MMallcooPay_Redu_Return", "买单金额抵扣退还"));
        put(1036,new BonusAction3rd(1036, "SmartVend_Redu", "派样机抵扣"));
        put(101,new BonusAction3rd(101, "YunshanfuMultipleBonus", "云闪付多倍积分"));
        put(1037,new BonusAction3rd(1037, "YunshanfuMultipleBonus_Redu", "云闪付多倍积分扣减"));
        put(1,new BonusAction3rd(201, "Cost", "消费积分"));

    }};
    private static Map<Integer,BonusAction3rd> channelMapping=new HashMap<>(){{
        put(1,new BonusAction3rd(3,"PosBox","posbox"));
        put(2,new BonusAction3rd(0,"Scan","扫码"));
        put(3,new BonusAction3rd(2,"Service","服务台积分"));
        put(4,new BonusAction3rd(1,"Photo","拍照"));
        put(5,new BonusAction3rd(4,"Pos","pos机"));
        put(6,new BonusAction3rd(5,"CRM","线下CRM"));
        put(7,new BonusAction3rd(6,"AliPay","口碑"));
        put(8,new BonusAction3rd(7,"PaPay","平安付"));
        put(9,new BonusAction3rd(9,"MeiTuan","美团点评"));
        put(10,new BonusAction3rd(10,"TMallCloudMall","天猫云Mall"));
        put(11,new BonusAction3rd(11,"WeiXinMall","微信商圈"));
        put(12,new BonusAction3rd(12,"BonusMall","积分商城"));
        put(13,new BonusAction3rd(13,"PayBill","买单"));
        put(14,new BonusAction3rd(14,"Yunshanfu","云闪付商圈"));
    }};
    public static BonusAction3rd getByBonusAction(Integer code){
        if(mapping.containsKey(code)){
            return mapping.get(code);
        }
        return new BonusAction3rd(0,"None","调整积分");
    }
    public static BonusAction3rd getChannel(Integer code){
        if(channelMapping.containsKey(code)){
            return channelMapping.get(code);
        }
        return null;
    }


    public String getEn_code() {
        return en_code;
    }

    public void setEn_code(String en_code) {
        this.en_code = en_code;
    }


    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
