namespace Mc.PayCenter.SDK.WxPay
{
    public struct WxPayConst
    {
        /// <summary>
        /// 成功
        /// </summary>
        public const string SUCCESS = "SUCCESS";
        public const string CallbackSuccess= @"<xml><return_code><![CDATA[SUCCESS]]></return_code><return_msg><![CDATA[OK]]></return_msg></xml>";

        /// <summary>
        /// 从可用余额
        /// </summary>
        public const string FromRecharge = "REFUND_SOURCE_RECHARGE_FUNDS";
        /// <summary>
        /// 从未结算资金
        /// </summary>
        public const string FromUnsettled = "REFUND_SOURCE_UNSETTLED_FUNDS";
        /// <summary>
        /// 系统超时，使用相同参数重新发起请求
        /// </summary>
        public const string Systemerror = "SYSTEMERROR";
        /// <summary>
        /// 非法请求，直接失败
        /// </summary>
        public const string InvalidRequest = "INVALID_REQUEST";
        /// <summary>
        /// 订单已支付
        /// </summary>
        public const string OrderPaid = "ORDER_PAID";
        /// <summary>
        /// 扣款请求已受理，勿重复发起
        /// </summary>
        public const string OrderAccepted = "ORDER_ACCEPTED";
        /// <summary>
        /// 代扣失败
        /// </summary>
        public const string PayFail = "PAY_FAIL";
        /// <summary>
        /// 代扣已受理
        /// </summary>
        public const string PayAccepted = "ACCEPT";
    }
}
