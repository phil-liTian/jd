package com.jd.mallcoo.open.api.web.enums;

/**
 * 积分事件枚举
 * 转换自 C# Mc.OpenPlatform.Enum.ScoreEvent
 */
public enum ScoreEvent {

    // ========== 加积分动作 ==========

    /**
     * 总积分
     */
    BONUS_SUM(0, "总积分"),

    /**
     * 消费积分
     */
    COST(1, "消费积分"),

    /**
     * 小票扫码积分
     */
    COST_SCAN(2, "小票扫码积分"),

    /**
     * 小票拍照积分
     */
    COST_PHOTOGRAPH(3, "小票拍照积分"),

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
    SIGN_IN(7, "签到发放积分"),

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
     * 在线订座
     */
    RESERVE_SEAT(14, "在线订座"),

    /**
     * 在线点菜
     */
    ORDER(15, "在线点菜"),

    /**
     * 排号奖励
     */
    LINE_UP(16, "排号奖励"),

    /**
     * 发表评论
     */
    COMMENT(17, "发表评论"),

    /**
     * 使用优惠券
     */
    USE_COUPON(18, "使用优惠券"),

    /**
     * 使用团购券
     */
    USE_GROUPON_COUPON(19, "使用团购券"),

    /**
     * 客服台积分
     */
    CUSTOMER_SERVICE_PLATFORM(20, "客服台积分"),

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
     * 签到积分(第三方)
     */
    SIGN_IN_FOR_OTHER(26, "签到积分(第三方)"),

    /**
     * 兑换Mallcoo金币
     */
    MALLCOO_GOLD(27, "兑换Mallcoo金币"),

    /**
     * 权益中心发放积分
     */
    RIGHT_CENTER(30, "权益中心发放积分"),

    /**
     * 微信合并会员卡
     */
    MERGE_MALL_CARD(100, "微信合并会员卡"),

    /**
     * 云闪付多倍积分
     */
    YUNSHANFU_MULTIPLE_BONUS(101, "云闪付多倍积分"),

    // ========== 减积分动作 ==========

    /**
     * 礼品兑换，减积分
     */
    GIFT_REDU(1000, "礼品兑换"),

    /**
     * 积分抵商品
     */
    PRODUCT_REDU(1001, "积分抵商品"),

    /**
     * 积分参加活动
     */
    ACTIVITY_REDU(1002, "积分参加活动"),

    /**
     * 积分游戏
     */
    GAME_REDU(1003, "积分游戏"),

    /**
     * 积分换停车券
     */
    PARK_COUPON_REDU(1004, "积分换停车券"),

    /**
     * 积分换现金券
     */
    CASH_COUPON_REDU(1005, "积分换现金券"),

    /**
     * 积分换电影票
     */
    MOVIE_TICKET_REDU(1006, "积分换电影票"),

    /**
     * 畅销商品预定
     */
    PRODUCT_RESERVATION_REDU(1007, "畅销商品预定"),

    /**
     * 服务预定
     */
    SERVICE_RESERVATION_REDU(1008, "服务预定"),

    /**
     * 积分抵停车费
     */
    PARK_FEE_REDU(1009, "积分抵停车费"),

    /**
     * 积分抵团购
     */
    GROUPON_REDU(1010, "积分抵团购"),

    /**
     * 竞拍
     */
    AUCTION_REDU(1011, "竞拍"),

    /**
     * 抽奖积分兑换
     */
    LOTTERY_REDU(1022, "抽奖积分兑换"),

    /**
     * 积分清零
     */
    BONUS_CLEAR_REDU(1023, "积分清零"),

    /**
     * 满赠扣除积分
     */
    FULL_GIFT_REDU(1024, "满赠扣除积分"),

    /**
     * 积分抵线下消费
     */
    COST_REDE(1025, "积分抵线下消费"),

    /**
     * 订座扣减积分
     */
    RES_BOOKING_SEAT_REDU(1026, "订座扣减积分"),

    /**
     * 排号扣减积分
     */
    RES_QUEUE_REDU(1027, "排号扣减积分"),

    /**
     * 积分免密抵停车费
     */
    PARK_FEE_MIANMI_REDU(1028, "积分免密抵停车费"),

    /**
     * 积分换券
     */
    BONUS_COUPON_REDU(1029, "积分换券"),

    /**
     * 天猫积分兑换
     */
    TMALL_REDU(1030, "天猫积分兑换"),

    /**
     * 预定车位
     */
    BOOK_PARKING(1031, "预定车位"),

    /**
     * 积分延长预约车位
     */
    BOOK_PARKING_EXTEND(1032, "积分延长预约车位"),

    /**
     * 兑换Mallcoo金币
     */
    MALLCOO_GOLD_REDU(1033, "兑换Mallcoo金币"),

    /**
     * 买单金额抵扣
     */
    MMALLCOO_PAY_REDU(1034, "买单金额抵扣"),

    /**
     * 物品租借抵扣
     */
    GOODS_LEASE_REDU(1035, "物品租借抵扣"),

    /**
     * 派样机抵扣
     */
    SMART_VEND_REDU(1036, "派样机抵扣"),

    /**
     * 云闪付多倍积分扣减
     */
    YUNSHANFU_MULTIPLE_BONUS_REDU(1037, "云闪付多倍积分扣减"),

    // ========== 其他 ==========

    /**
     * 其他
     */
    OTHERS(2000, "其他"),

    /**
     * 线下积分
     */
    OFF_LINE(2001, "线下积分"),

    /**
     * 积分抵停车费退还
     */
    PARK_FEE_REDU_RETURN(2017, "积分抵停车费退还"),

    /**
     * 积分免密抵停车费退还
     */
    PARK_FEE_MIANMI_REDU_RETURN(2018, "积分免密抵停车费退还"),

    /**
     * 天猫积分兑换退还
     */
    TMALL_REDU_RETURN(2019, "天猫积分兑换退还"),

    /**
     * 积分换电影票退还
     */
    MOVIE_TICKET_REDU_RETURN(2020, "积分换电影票退还"),

    /**
     * 预定车位退还
     */
    BOOK_PARKING_RETURN(2021, "预定车位退还"),

    /**
     * 积分延长预约车位退还
     */
    BOOK_PARKING_EXTEND_RETURN(2022, "积分延长预约车位退还"),

    /**
     * 积分抵团购退还
     */
    GROUPON_REDU_RETURN(2023, "积分抵团购退还"),

    /**
     * 促销奖励退还
     */
    PROMOTION_REWARD_RETURN(2024, "促销奖励退还"),

    /**
     * 兑换金币退还
     */
    MALLCOO_GOLD_REDU_RETURN(2025, "兑换金币退还"),

    /**
     * 兑换获得金币退还
     */
    MALLCOO_GOLD_RETURN(2026, "兑换获得金币退还"),

    /**
     * 买单金额抵扣退还
     */
    MMALLCOO_PAY_REDU_RETURN(2027, "买单金额抵扣退还"),

    /**
     * 积分参加活动返还
     */
    ACTIVITY_REDU_RETURN(2100, "积分参加活动返还"),

    /**
     * 退货退积分
     */
    COST_RETURN(2101, "退货退积分"),

    /**
     * 积分抵商品退还
     */
    PRODUCT_REDU_RETURN(2102, "积分抵商品退还"),

    /**
     * 满赠赠送退还积分
     */
    FULL_GIFT_RETURN(2103, "满赠赠送退还积分"),

    /**
     * 满赠扣除退还积分
     */
    FULL_GIFT_REDU_RETURN(2104, "满赠扣除退还积分"),

    /**
     * 订座退积分
     */
    RES_BOOKING_SEAT_REDU_RETURN(2105, "订座退积分"),

    /**
     * 排号退积分
     */
    RES_QUEUE_REDU_RETURN(2106, "排号退积分");

    private final int value;
    private final String description;

    ScoreEvent(int value, String description) {
        this.value = value;
        this.description = description;
    }

    public int getValue() {
        return value;
    }

    public String getDescription() {
        return description;
    }

    /**
     * 根据值获取枚举
     */
    public static ScoreEvent fromValue(int value) {
        for (ScoreEvent event : values()) {
            if (event.value == value) {
                return event;
            }
        }
        return null;
    }

    /**
     * 检查值是否有效
     */
    public static boolean isDefined(Integer value) {
        if (value == null) {
            return false;
        }
        return fromValue(value) != null;
    }
}
