using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇微信小程序支付退款返回参数
    /// </summary>
    public class InJoyMinPayRefundResponse : InJoyPayBaseResponse
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 平台流水号
        /// </summary>
        [HttpParam("trxNo")]
        [JsonProperty("trxNo")]
        public string trxNo { get; set; }

        /// <summary>
        /// 原商户订单号
        /// </summary>
        [HttpParam("srcOrderNo")]
        [JsonProperty("srcOrderNo")]
        public string srcOrderNo { get; set; }
        /// <summary>
        /// 退款金额,分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public string orderAmount { get; set; }
    }
}
