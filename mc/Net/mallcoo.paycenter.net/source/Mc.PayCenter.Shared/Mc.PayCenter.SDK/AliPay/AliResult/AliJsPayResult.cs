using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    public class AliJsPayResult:AliResponse
    {
        public AliJsPayResult()
        {
            ResponseName = "alipay_trade_create_response";
        }

        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
    }
}
