using Mc.PayCenter.SDK.WxPayNew.WxResult;

namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    /// 剩余可出境金额返回参数
    /// </summary>
    public class AvailableAbroadAmountResult : WxPayNewBaseResult
    {

        /// <summary>
        ///订单剩余可出境金额
        /// </summary>
        public long available_abroad_amount { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }
    }
}
