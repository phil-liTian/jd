using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝小程序支付返回结果集
    /// </summary>
    public class AliMinPayResult: AliResponse
    {
        public AliMinPayResult()
        {
            ResponseName = "alipay_trade_create_response";
        }

        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
    }
}
