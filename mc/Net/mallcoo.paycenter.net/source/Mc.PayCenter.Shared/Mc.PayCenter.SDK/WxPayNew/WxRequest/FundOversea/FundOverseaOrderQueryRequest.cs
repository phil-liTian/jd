namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    /// 查询出境结果请求参数
    /// </summary>
    public class FundOverseaOrderQueryRequest
    {
        /// <summary>
        ///商户出境单号
        /// </summary>
        public string out_order_id { get; set; }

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
