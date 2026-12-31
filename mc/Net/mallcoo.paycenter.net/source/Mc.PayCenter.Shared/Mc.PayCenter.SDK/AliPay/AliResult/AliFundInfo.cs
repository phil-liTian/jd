using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝支付信息
    /// </summary>
    public class AliFundInfo
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        [HttpParam("fund_channel")]
        [JsonProperty("fund_channel")]
        public string FundChanncel { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        [HttpParam("amount")]
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        /// <summary>
        /// 渠道实际付款金额
        /// </summary>
        [HttpParam("real_amount")]
        [JsonProperty("real_amount")]
        public decimal RealAmount { get; set; }
    }
}
