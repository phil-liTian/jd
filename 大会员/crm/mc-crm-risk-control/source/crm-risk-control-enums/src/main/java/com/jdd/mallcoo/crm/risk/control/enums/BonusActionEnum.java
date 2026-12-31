package com.jdd.mallcoo.crm.risk.control.enums;

import java.util.ArrayList;
import java.util.List;

public enum BonusActionEnum implements CommonEnum {

    /**
     * 未设置
     */
    NONE(0, "未设置"),
    //REGION 加积分动作

    /**
     * 消费积分
     */
    COST(1, "消费积分"),

    /**
     * 总积分
     */
    BONUS_SUM(2, "总积分"),

    /**
     * 手动调整
     */
    MANUAL(4, "手动调整"),

    /**
     * 游戏发放积分
     */
    GAME(5, "游戏发放积分"),

    /**
     * 抽奖发放积分
     */
    LOTTERY(6, "抽奖发放积分"),

    /**
     * 签到发放积分
     */
    SIGNIN(7, "签到发放积分"),

    /**
     * 参与活动发放积分
     */
    ACTIVITY(8, "参与活动发放积分"),

    /**
     * 参与团购发放积分
     */
    GROUPON(9, "参与团购发放积分"),

    /**
     * 新用户奖励积分
     */
    NEW_USER(10, "新用户奖励积分"),

    /**
     * 手机验证奖励
     */
    MOBILE_VERY_CODE(11, "手机验证奖励"),

    /**
     * 完善个人资料
     */
    PERSON_INFO(12, "完善个人资料"),

    /**
     * 回答问卷
     */
    QUESTION(13, "回答问卷"),

    /**
     * 发表评论
     */
    COMMENT(17, "发表评论"),

    /**
     * 发表评论
     */
    USE_COUPON(18, "使用优惠券"),

    /**
     * 使用团购券
     */
    USE_GROUPON_COUPON(19, "使用团购券"),

    /**
     * 礼品返还
     */
    GIFT_RETURN(21, "礼品返还"),

    /**
     * 满赠赠送积分
     */
    FULL_GIFT(22, "满赠赠送积分"),

    /**
     * 促销奖励
     */
    PROMOTION_REWARD(23, "促销奖励"),

    /**
     * 会员权益
     */
    MEMBER_RIGHTS(24, "会员权益"),

    /**
     * 任务奖励
     */
    TASK_REWARD(25, "任务奖励"),

    /**
     * 兑换获得金币
     */
    MALLCOO_GOLD(27, "兑换获得金币"),

    /**
     * 第三方签到积分
     */
    SIGNIN_FOROTHER(26, "第三方签到积分"),

    /**
     * 微信合并会员卡
     */
    MERGE_MALL_CARD(100, "微信合并会员卡"),

    //ENDREGION

    //REGION 减积分动作

    //[DESCRIPTION("礼品兑换")]
    GIFT_REDU(1000, "礼品兑换"),

    //[DESCRIPTION("积分抵商品")]
    PRODUCT_REDU(1001, "积分抵商品"),

    //[DESCRIPTION("活动扣积分")]
    ACTIVITY_REDU(1002, "活动扣积分"),

    //[DESCRIPTION("积分游戏")]
    GAME_REDU(1003, "积分游戏"),


    //[DESCRIPTION("积分换停车券")]
    PARK_COUPON_REDU(1004, "积分换停车券"),


    //[DESCRIPTION("积分换现金券")]
    CASH_COUPON_REDU(1005, "积分换现金券"),


    //[DESCRIPTION("积分换电影票")]
    MOVIE_TICKET_REDU(1006, "积分换电影票"),


    //[DESCRIPTION("畅销商品预定")]
    PRODUCT_RESERVATION_REDU(1007, "畅销商品预定"),


    //[DESCRIPTION("服务预定")]
    SERVICE_RESERVATION_REDU(1008, "服务预定"),


    //[DESCRIPTION("积分抵停车费")]
    PARKFEE_REDU(1009, "积分抵停车费"),

    //[DESCRIPTION("积分抵团购")]
    GROUPON_REDU(1010, "积分抵团购"),


    //[DESCRIPTION("竞拍")]
    AUCTION_REDU(1011, "竞拍"),


    //[DESCRIPTION("抽奖积分兑换")]
    LOTTERY_REDU(1022, "抽奖积分兑换"),

    //[DESCRIPTION("积分清零")]
    BONUS_CLEAR_REDU(1023, "积分清零"),


    //[DESCRIPTION("满赠扣除积分")]
    FULL_GIFT_REDU(1024, "满赠扣除积分"),

    //[DESCRIPTION("积分抵线下消费")]
    COST_REDE(1025, "积分抵线下消费"),

    //[DESCRIPTION("订座扣减积分")]
    RES_BOOKING_SEAT_REDU(1026, "订座扣减积分"),

    //[DESCRIPTION("排号扣减积分")]
    RES_QUEUE_REDU(1027, "排号扣减积分"),

    //[DESCRIPTION("积分免密抵停车费")]
    PARK_FEEMIANMI_REDU(1028, "积分免密抵停车费"),

    //[DESCRIPTION("积分换券")]
    BONUS_COUPON_REDU(1029, "积分换券"),

    //[Description("天猫积分兑换")]
    TMALL_REDU(1030, "天猫积分兑换"),

    //[Description("预定车位")]
    BOOK_PARKING_REDU(1031, "预定车位"),

    //[Description("延长预约车位")]
    BOOK_PARKING_EXTEND(1032, "延长预约车位"),

    //[DESCRIPTION("兑换金币")]
    MALLCOO_GOLD_REDU(1033, "兑换金币"),

    //ENDREGION


    //REGION 业务返还积分

    //[DESCRIPTION("活动退积分")]
    ACTIVITY_REDU_RETURN(2100, "活动退积分"),

    //[DESCRIPTION("退货退积分")]
    COST_RETURN(2101, "退货退积分"),

    //[DESCRIPTION("积分抵商品退还")]
    PRODUCT_REDU_RETURN(2102, "积分抵商品退还"),

    //[DESCRIPTION("满赠赠送退还积分")]
    FULL_GIFT_RETURN(2103, "满赠赠送退还积分"),

    //[DESCRIPTION("满赠扣除退还积分")]
    FULL_GIFT_REDU_RETURN(2104, "满赠扣除退还积分"),

    //[DESCRIPTION("订座退积分")]
    RES_BOOKING_SEAT_REDU_RETURN(2105, "订座退积分"),

    //[DESCRIPTION("排号退积分")]
    RES_QUEUE_REDU_RETURN(2106, "排号退积分"),

    //[DESCRIPTION("积分抵停车费退还")]
    PARK_FEE_REDU_RETURN(2017, "积分抵停车费退还"),

    //[DESCRIPTION("积分免密抵停车费退还")]
    PARK_FEEMIANMI_REDU_RETURN(2018, "积分免密抵停车费退还"),

    //[Description("天猫积分兑换退还")]
    TMALL_REDU_RETURN(2019, "天猫积分兑换退还"),

    //[Description("积分换电影票退还")]
    MOVIETICKET_REDU_RETURN(2020, "积分换电影票退还"),

    //[Description("预定车位退还")]
    BOOK_PARKING_REDU_RETURN(2021, "预定车位退还"),

    //[Description("积分延长预约车位退还")]
    BOOK_PARKING_EXTEND_RETURN(2022, "积分延长预约车位退还"),

    //[Description("积分抵团购退还")]
    GROUPON_REDU_RETURN(2023, "积分抵团购退还"),

    //[Description("促销奖励退还")]
    PROMOTIONREWARD_RETURN(2024, "促销奖励退还"),

    //[DESCRIPTION("兑换金币退还")]
    MALLCOO_GOLD_REDU_RETURN(2025, "兑换金币退还"),

    //[DESCRIPTION("促销奖励退还")]
    PROMOTION_REWARD_RETURN(2024, "促销奖励退还"),

    //[DESCRIPTION("兑换获得金币退还")]
    MALLCOO_GOLD_RETURN(2026, "兑换获得金币退还"),
    //ENDREGION

    //[DESCRIPTION("其他")]
    OTHERS(2000, "其他"),

    //[DESCRIPTION("线下积分")]
    OFFLINE(2001, "线下积分");


    private final int code;
    private final String desc;

    @Override
    public int getCode() {
        return this.code;
    }

    @Override
    public String getDesc() {
        return this.desc;
    }

    BonusActionEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    /**
     * 构建积分变更记录列表、超上限积分记录列表筛选项 积分类型 数据源
     *
     * @return
     */
    public static List<BonusActionEnum> buildBonusActionEnums() {
        List<BonusActionEnum> list = new ArrayList<>();
        list.add(BonusActionEnum.COST);
        list.add(BonusActionEnum.MANUAL);
        list.add(BonusActionEnum.GAME);
        list.add(BonusActionEnum.LOTTERY);
        list.add(BonusActionEnum.SIGNIN);
        list.add(BonusActionEnum.ACTIVITY);
        list.add(BonusActionEnum.GROUPON);
        list.add(BonusActionEnum.NEW_USER);
        list.add(BonusActionEnum.MOBILE_VERY_CODE);
        list.add(BonusActionEnum.PERSON_INFO);
        list.add(BonusActionEnum.QUESTION);
        list.add(BonusActionEnum.COMMENT);
        list.add(BonusActionEnum.USE_COUPON);
        list.add(BonusActionEnum.USE_GROUPON_COUPON);
        list.add(BonusActionEnum.GIFT_RETURN);
        list.add(BonusActionEnum.MERGE_MALL_CARD);
        list.add(BonusActionEnum.GIFT_REDU);
        list.add(BonusActionEnum.PRODUCT_REDU);
        list.add(BonusActionEnum.ACTIVITY_REDU);
        list.add(BonusActionEnum.GAME_REDU);
        list.add(BonusActionEnum.PARK_COUPON_REDU);
        list.add(BonusActionEnum.CASH_COUPON_REDU);
        list.add(BonusActionEnum.MOVIE_TICKET_REDU);
        list.add(BonusActionEnum.PRODUCT_RESERVATION_REDU);
        list.add(BonusActionEnum.SERVICE_RESERVATION_REDU);
        list.add(BonusActionEnum.PARKFEE_REDU);
        list.add(BonusActionEnum.GROUPON_REDU);
        list.add(BonusActionEnum.AUCTION_REDU);
        list.add(BonusActionEnum.LOTTERY_REDU);
        list.add(BonusActionEnum.OFFLINE);
        list.add(BonusActionEnum.ACTIVITY_REDU_RETURN);
        list.add(BonusActionEnum.COST_RETURN);
        list.add(BonusActionEnum.BONUS_CLEAR_REDU);
        list.add(BonusActionEnum.BONUS_COUPON_REDU);
        list.add(BonusActionEnum.PROMOTION_REWARD);
        list.add(BonusActionEnum.COST_REDE);
        list.add(BonusActionEnum.RES_QUEUE_REDU);
        list.add(BonusActionEnum.RES_QUEUE_REDU_RETURN);
        list.add(BonusActionEnum.OTHERS);
        list.add(BonusActionEnum.PROMOTION_REWARD_RETURN);
        list.add(BonusActionEnum.MALLCOO_GOLD);
        list.add(BonusActionEnum.MALLCOO_GOLD_RETURN);
        list.add(BonusActionEnum.MALLCOO_GOLD_REDU);
        list.add(BonusActionEnum.MALLCOO_GOLD_REDU_RETURN);

        return list;
    }
}
