package com.jd.mallcoo.mp.common.enums.pqrt;

/**
 * 导出Excel类型枚举
 */
public enum ExportExcelType {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 用户列表
     */
    UserList(100, "用户列表"),

    /**
     * 会员列表
     */
    MallCardList(101, "会员列表"),

    /**
     * 意见反馈列表
     */
    MallQAList(102, "意见反馈列表"),

    /**
     * 退积分历史列表
     */
    ReturnBonusHistoryList(103, "退积分历史列表"),

    /**
     * 签到记录列表
     */
    CheckInRecordList(104, "签到记录列表"),

    /**
     * 商户外部ID关联列表
     */
    ThirdPartyShopCodeList(105, "商户外部ID关联列表"),

    /**
     * 扫码记录
     */
    PQRScanRecord(106, "扫码记录"),

    /**
     * 消费记录
     */
    SpendRecor(107, "消费记录"),

    /**
     * 订座列表
     */
    BookList(108, "订座列表"),

    /**
     * 排号订单列表
     */
    QueueList(109, "排号订单列表"),

    /**
     * 销售数据列表
     */
    SalesDataList(300, "销售数据列表"),

    /**
     * 凭证核销列表
     */
    VoucherRecord(401, "凭证核销列表"),

    /**
     * 抽奖记录列表
     */
    LotteryRecordList(402, "抽奖记录列表"),

    /**
     * 报名记录列表
     */
    SignRecordList(403, "报名记录列表"),

    /**
     * 付费会员购买记录
     */
    VIP_OrderList(404, "付费会员购买记录"),

    /**
     * 积分变更记录列表
     */
    BonusHistoryUserList(405, "积分变更记录列表"),

    /**
     * 付费会员兑换码明细
     */
    VIP_RedeemCodeDetail(406, "付费会员兑换码明细"),

    /**
     * 开户二维码
     */
    UserQrCode(407, "开户二维码"),

    /**
     * 付费会员列表
     */
    VIP_MemberPlus(408, "付费会员列表"),

    /**
     * 付费会员退单列表
     */
    VIP_RefundList(409, "付费会员退单列表"),

    /**
     * 兑换码明细列表
     */
    VIP_RedeemCodeDetailList(410, "兑换码明细列表"),

    /**
     * 积分商城订单
     */
    ShoppingMall_Order(501, "积分商城订单"),

    /**
     * 猫管家发券列表
     */
    CatSendVoucherList(601, "猫管家发券列表"),

    /**
     * 小票二维码投放点
     */
    DeliveryPointList(700, "小票二维码投放点"),

    /**
     * 营销插件抽奖记录
     */
    FunDrawList(801, "营销插件抽奖记录"),

    /**
     * 营销插件中奖记录
     */
    FunWinList(802, "营销插件中奖记录");

    private final int code;
    private final String desc;

    ExportExcelType(int code, String desc) {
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
