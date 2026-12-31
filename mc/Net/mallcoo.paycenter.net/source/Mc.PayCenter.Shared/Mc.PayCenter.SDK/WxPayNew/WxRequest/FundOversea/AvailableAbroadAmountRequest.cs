namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    /// 查询订单可出境金额请求参数
    /// </summary>
    public class AvailableAbroadAmountRequest
    {
        /// <summary>
        ///二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }
    }
}
