using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付宝免密支付撤销返回参数(V2版本)
    /// </summary>
    public class AliNoSecV2CancelResponse: AliResponse
    {

        public AliNoSecV2CancelResponse()
        {
            ResponseName = "alipay_eco_mycar_parking_pay_cancel_response";
        }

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
    }
}
