using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝小程序支付V2版本返回结果集
    /// </summary>
    public class AliMinPayV2Result : AliResponse
    {
        public AliMinPayV2Result()
        {
            ResponseName = "alipay_trade_create_response";
        }

        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
    }
}
