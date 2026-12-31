using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    public class AliNoSecRefundResponse:AliResponse
    {
        public AliNoSecRefundResponse()
        {
            ResponseName = "alipay_eco_mycar_parking_order_refund_response";
        }
        [JsonProperty("refund_no")]
        public string RefundNo { get; set; }       
        [JsonProperty("order_no")]
        public string OrderNo { get; set; }         
        [JsonProperty("out_refund_no")]
        public string OutRefundNo { get; set; }
        [JsonProperty("refund_fee")]
        public decimal RefundFee { get; set; }
    }
}
