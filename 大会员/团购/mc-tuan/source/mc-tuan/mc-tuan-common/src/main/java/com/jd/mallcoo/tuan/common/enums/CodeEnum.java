package com.jd.mallcoo.tuan.common.enums;

/**
 * 错误码枚举<br/>
 * 系统错误码：[1,1000)<br/>
 * 业务错误码：[1001,5000)<br/>
 *
 * @author mallcoo
 */
public enum CodeEnum implements CommonEnum {
    // 系统错误码
    /**
     * 参数错误
     */
    SUCCESS(1, "成功"),
    FAIL(2, "失败"),
    SYSTEM_PARAM_ERROR(3, "参数错误"),

    // 业务错误码

    BIZ_STRATEGY_EMPTY(1001, "XXX不存在"),
    UserIdEmpty(1401, "用户Id为空"),
    UserNotFound(1402, "用户未找到"),
    UserDataError(1403, "用户数据错误"),
    UserIdError(1404, "用户错误"),
    UserMobileEmpty(1405, "用户没有手机号"),
    MallIdEmpty(1406, "商场Id为空"),
    AddTaskFailed(1408, "添加任务失败"),
    ResourceBusy(1409, "资源忙碌"),
    MallCardNotFound(1410, "会员卡未找到"),
    MallCardTypeError(1411, "会员卡类型错误"),
    MallCardDiscountTypeNotMatch(1412, "会员优惠类型不匹配"),
    TuanPriceChanged(1501, "团购价格变化"),
    BuyCountEmpty(1503, "购买数量为0"),
    TuanStockNotEnough(1502, "库存不多了"),
    TuanPriceEmpty(1504, "团购价为空"),
    BuyCountTooLarge(1505, "购买数量过多"),
    NoGoodsInfos(1506, "无商品可买"),
    BuyLimit(1507, "超出购买数量限制"),
    ErrorMall(1508, "商场编号错误"),
    ChannelEmpty(1509, "支付渠道未提供"),
    PayNumberEmpty(1510, "第三方支付单号为空"),
    FeeInvalid(1511, "支付费用非法"),
    PayTimeEmpty(1512, "支付时间为空"),
    AddDeliveryCouponTaskFailed(1513, "增加发券任务失败"),
    OrderCreateRequestEmpty(1514, "订单请求为空"),
    TuanVersionChanged(1520, "团购已修改"),
    StockDecred(1526, "请稍后重试"),
    CreatePayOrderRequestEmpty(1527, "请求为空"),
    InvalidOrderStatus(1528, "订单状态无效"),
    NeedCaptch(1529, "请输入验证码"),
    InvalidCaptch(1530, "验证码错误"),
    ScoreNotEnough(1532, "积分不足"),
    ScoreDeductFailed(1533, "积分抵扣失败"),
    CreateOrderLimited(1535, "当前下单人数过多，请稍后再试"),
    ActivityOrderNotCreated(1536, "营销活动下单失败：%s"),
    UserRiskReach(1538, "您当前使用的账户存在安全风险，暂被禁止下单，如有疑问请咨询平台服务商"),
    TuanNotFound(1601, "团购未找到"),
    TuanFrozen(1602, "团购已冻结"),
    TuanNotStarted(1603, "团购未开始"),
    TuanStopped(1604, "团购已结束"),
    TuanSaleout(1605, "团购已卖光"),
    TuanIdEmpty(1606, "团购Id为空"),
    TuanCouponNotFound(1607, "团购券未找到"),
    TuanShelfOff(1608, "团购已下架"),
    TuanVersionError(1610, "团购版本错误"),
    BuyerMsgOutOfLength(1611, "%s信息不能超过2000字符"),
    BuyerMsgEmpty(1612, "请填写%s信息"),
    BuyMinLimit(1613, "必须购买最少%s份"),
    TuanGoodsInfoNotFound(1614, "团购商品未找到"),
    StockNotEnough(1615, "当前库存不足,无法开团"),
    GroupIsOver(1616, "抱歉,该拼团已结束"),
    GroupIsFull(1617, "拼团已满"),
    GroupIsNotExist(1618, "拼单不存在"),
    GroupPriceChanged(1619, "拼团价格变化"),
    ScorePriceNotRight(1620, "抵扣金额计算错误"),
    MarketNotAllowMixPay(1623, "商场不支持积分支付"),
    AddOfferedGroupTaskFailed(1624, "增加拼团参团任务失败"),
    GroupItemIsNotExist(1625, "参团记录不存在"),
    AddAutoFoundGroupTaskFailed(1626, "增加到期成团任务失败"),
    RepeatJoinGroupRequest(1628, "您已参加过该拼团，请勿重复操作"),
    QueryNOReachedMaximum(1630, "查询数量达到上限"),
    MarketBuyLimit(1631, "【%s】活动商品，您最多可选购%s种"),
    GroupVersionIsTooLow(1632, "订单提交失败，请联系商场解决(小程序版本过低）"),
    CyclicBuyLimit(1636, "%s限购%s件"),
    NeedTheNewestVersion(1637, "提交订单失败，请升级最新版小程序"),
    RefundReasonEmpty(1701, "退款原因空"),
    OrderIdEmpty(1702, "订单号为空"),
    OrderItemIdEmpty(1703, "订单详情号为空"),
    OrderNotFound(1704, "订单未找到"),
    OrderNotPayed(1705, "订单未支付"),
    OrderItemNotFound(1706, "订单详情未找到"),
    RefundReasonTooLong(1710, "退款原因太长"),
    RefundAvailableTimeExpire(1711, "超过最长可退款时间"),
    CouponStatusUnknow(1714, "卡券正在恢复中"),
    FreezeCouponFailed(1715, "冻结卡券失败"),
    RefundOrderNotAuditing(1716, "退款不在审核中"),
    RefundOrderIdEmpty(1717, "退款单号不存在"),
    RefundOrderNotFound(1718, "退款单不存在"),
    UnFreezeCouponFailed(1719, "解冻卡券失败"),
    InvalidRefundOrderStatus(1720, "退款单状态错误"),
    RefundNumLargerZero(1724, "退款数量要大于0"),
    RefundNumNotEnough(1725, "可退款数量不足"),
    ShareFailed(1801, "分账异常"),
    NotShareFinalState(1804, "不是分账最终状态"),
    ;


    private final int code;
    private final String desc;

    CodeEnum(int code, String desc) {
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
