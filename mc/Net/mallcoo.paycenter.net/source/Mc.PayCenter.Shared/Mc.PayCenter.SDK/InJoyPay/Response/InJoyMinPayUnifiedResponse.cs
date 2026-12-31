using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇微信小程序统一下单返回参数
    /// </summary>
    public class InJoyMinPayUnifiedResponse: InJoyPayBaseResponse
    {
        /// <summary>
        /// 商户订单号，32位
        /// </summary>
        [HttpParam("orderNo")]
        [JsonProperty("orderNo")]
        public string orderNo { get; set; }
        /// <summary>
        /// 金额,分
        /// </summary>
        [HttpParam("orderAmount")]
        [JsonProperty("orderAmount")]
        public string orderAmount { get; set; }

        /// <summary>
        /// 平台流水号
        /// </summary>
        [HttpParam("trxNo")]
        [JsonProperty("trxNo")]
        public string trxNo { get; set; }

        /// <summary>
        /// 支付参数
        /// </summary>
        [HttpParam("payInfo")]
        [JsonProperty("payInfo")]
        public string payInfo { get; set; }
    }

    /// <summary>
    /// 小程序支付请求
    /// </summary>
    public class InJoyMiniPayRequest
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        [HttpParam("timeStamp")]
        [JsonProperty("timeStamp")]
        public string timeStamp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("package")]
        [JsonProperty("package")]
        public string package { get; set; }

        /// <summary>
        /// 支付签名
        /// </summary>
        [HttpParam("paySign")]
        [JsonProperty("paySign")]
        public string paySign { get; set; }
        /// <summary>
        /// appid
        /// </summary>
        [HttpParam("appId")]
        [JsonProperty("appId")]
        public string appId { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string signType { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary
        [HttpParam("nonceStr")]
        [JsonProperty("nonceStr")]
        public string nonceStr { get; set; }
    }
}
