package com.jd.mallcoo.tuan.common.enums;

/**
 * payService code
 */
public enum ResponseCode implements CommonEnum {
    Error(-1, "未知异常"),
    Fail(0, "失败"),
    Success(1, "成功"),
    UserIdError(4001, "用户无效"),
    MallIdError(4002, "商场无效"),
    PrivateKeyError(4003, "支付私钥配置错误"),
    PayOrderNotFound(4101, "支付单不存在"),
    PayAccountNotFound(4102, "未找到支付账户"),
    PayParameterEmpty(4103, "支付参数为空"),
    PayOrderExisted(4104, "支付单已存在"),
    PayOrderStateError(4105, "支付单状态错误"),
    PayAppNotFound(4106, "支付应用未找到"),
    ConfigNotFound(4107, "支付配置未找到"),
    ConfigDisabled(4108, "支付配置已禁用"),
    PayChannelInavailable(4109, "支付渠道不可用"),
    UnifiedOrderFaild(4110, "统一下单失败：{0}"),
    OrderAppIdCompareFailed(4111, "支付单号与应用ID不匹配"),
    NotOrderUser(4112, "用户发生变更，请重新下单"),
    OrderUpdateFailed(4113, "更新支付单失败"),
    OrderCreateError(4114, "支付中心下单失败"),
    OutOfRefundableAmount(4201, "超出可退金额"),
    RefundOrderNotFound(4202, "未找到退款单"),
    RefundOrderCreateFailed(4203, "创建退款单失败"),
    PayOutOfTime(4204, "支付超时"),
    RepeatPay(4205, "重复支付"),
    RefundAccountNotFound(4206, "未找到退款账户"),
    NoRefundCert(4207, "退款证书未配置"),
    AccountChanged(4208, "支付账户变更"),
    NotRefundUser(4209, "非用户退款单"),
    NoSecRefund(4210, "免密支付自动退款"),
    NoSecRefundAmountFailed(4211, "免密支付必须全额退款"),
    RefundArgsNotConfig(4212, "退款相关参数未配置"),
    RefundIsNotAllowed(4213, "该应用不支持退款"),
    OutOrderExistsed(4401, "外部订单号已存在"),
    OrderNotExists(4402, "订单不存在"),
    OrderStateError(4403, "订单已同步"),
    NotAllNull(4404, "{0}与{1}不能同时为空"),
    PayTimeNull(4405, "交易时间不能为空"),
    InvalidParam(4301, "{0}参数错误"),
    ApplyMentInfoNotFound(4302, "进件信息不存在"),
    ApplyMentOrderNotFound(4303, "进件工单不存在"),
    MerchantCertIsIllegal(4304, "商户证书不合法"),
    MallIsNotBind(4305, "电商平台账号未绑定该商场"),
    ShopPayAccountIsNotExist(4306, "商户支付账号不存在"),
    PlatformAccountBindIsError(4307, "电商平台账号绑定支付账号有误"),
    UpdateSettleMentFaild(4308, "修改结算信息失败：{0}"),
    MallStewardIsNotLogin(4309, "猫管家未登录"),
    OnlyAllowShopUse(4310, "本功能暂仅支持商户使用"),
    ShopIsSigned(4311, "当前商户已完成签约"),
    ApplyMentOrderStateIsError(4312, "进件状态异常"),
    ApplyMentOrderStateIsApplying(4313, "进件申请中，无法编辑"),
    CreateApplyMentOrderFaild(4314, "申请进件工单失败：{0}"),
    MallIsNotOpenApplyMent(4315, "商场尚未开通进件功能，请联系项目服务人员"),
    NotHasAuthorization(4316, "没有此权限"),
    AccountIsNotLogin(4317, "账号未登录"),
    UserIdentitiesIsNotMatch(4318, "用户身份不匹配"),
    ShopIsNotMatchMall(4319, "商户所属商场有误"),
    CertificateAndPasswordIsNotMatch(4320, "证书和证书密码不匹配"),
    ApplyMentTypeIsError(4321, "进件类型错误"),
    ApplyMentInfoIsError(4322, "进件信息错误"),
    ApplyMentInfoIsChangedPleaseRefresh(4323, "该进件信息已变更，请刷新页面"),
    ServiceAccountNotFound(4324, "未找到服务商账号"),
    MinServiceAccountNotFound(4325, "未找到小程序服务商账号"),
    ShopPayAccountTypeIsError(4326, "账号类型错误"),
    PlatformAccountIsNotBindShopPayAccount(4327, "电商平台账号未绑定支付账号"),
    ParameterError(4328, "参数错误"),
    ShopPayAccountIsError(4329, "商户支付账号异常"),
    VerifySignFaild(4330, "验签失败"),
    ChannelNotSupportFund(4501, "当前支付渠道不支持此功能"),
    FundWithdrawNotFound(4502, "提现数据找不到"),
    FundWithdrawFail(4503, "提现失败:{0}"),
    FundBalanceQueryFail(4504, "查询账户余额失败"),
    FundAccountNotFound(4505, "资金账户不存在"),
    FundAmountOverFlow(4506, "超过约定可提现金额进行提现"),
    CurrentShopAccountNotFoundOrComplete(4507, "当前商户尚未完成进件，请进件成功后重试"),
    FundWithdrawTimeSpan(4508, "提现时间间隔需大于15秒"),
    FinishOrderSharingFail(4509, "完结分账失败，原因:{0}"),
    SharingOrderQueryFail(4510, "查询分账状态失败，原因：{0}"),
    OutOfSubsidyRefundableAmount(4901, "补差回退金额不足"),
    BasicMessageNetError(5101, "基础信息获取网络异常"),
    BasicMessageNotSupport(5102, "基础信息不支持"),
    BasicMessageDeserializeError(5103, "基础信息参数转换异常");

    private final int code;
    private final String desc;

    ResponseCode(int code, String desc) {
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
