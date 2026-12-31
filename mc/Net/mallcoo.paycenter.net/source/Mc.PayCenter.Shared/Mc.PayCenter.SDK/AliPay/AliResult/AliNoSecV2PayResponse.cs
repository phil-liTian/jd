using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝免密支付V2版本返回参数
    /// </summary>
    public class AliNoSecV2PayResponse : AliResponse
    {
        /// <summary>
        /// 支付宝停车平台订单号
        /// </summary>
        [JsonProperty("parking_order_no")]
        public string ParkingOrderNo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("biz_code")]
        public string BizCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("biz_msg")]
        public string BizMsg { get; set; }

        public AliNoSecV2PayResponse()
        {
            ResponseName = "alipay_eco_mycar_parking_pay_apply_response";
        }
    }
}
