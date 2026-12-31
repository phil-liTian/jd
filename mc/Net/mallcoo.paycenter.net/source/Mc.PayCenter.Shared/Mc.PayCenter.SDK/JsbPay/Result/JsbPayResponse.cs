using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行微信支付返回参数
    /// </summary>
    public class JsbPayResponse : JsbPayResponseBase
    {
        /// <summary>
        /// 1-预下单成功、2-预下单失败
        /// </summary>
        [HttpParam("orderStatus")]
        [JsonProperty("orderStatus")]
        public string orderStatus { get; set; }

        /// <summary>
        /// 支付链接，预下单成功时返回
        /// </summary>
        [HttpParam("payUrl")]
        [JsonProperty("payUrl")]
        public string payUrl { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string outTradeNo { get; set; }

        /// <summary>
        /// 预下单平台订单号，注意与订单查询接口返回订单号不同，查询接口返回该笔预下单对应的平台支付订单号
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        [HttpParam("totalFee")]
        [JsonProperty("totalFee")]
        public string totalFee { get; set; }

        /// <summary>
        /// 支付链接有效时间
        /// </summary>
        [HttpParam("validTime")]
        [JsonProperty("validTime")]
        public string validTime { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        [HttpParam("errCode")]
        [JsonProperty("errCode")]
        public string errCode { get; set; }
    }
}
