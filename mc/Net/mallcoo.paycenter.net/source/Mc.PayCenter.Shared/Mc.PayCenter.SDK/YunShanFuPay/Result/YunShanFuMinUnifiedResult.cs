using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付统一下单返回参数
    /// </summary>
    public class YunShanFuUnifiedResult: YunShanFuBaseResult
    {
        /// <summary>
        /// 产品类型
        /// </summary>
        [HttpParam("bizType")]
        [JsonProperty("bizType")]
        public string bizType { get; set; }

        /// <summary>
        /// 签名公钥证书
        /// </summary>
        [HttpParam("signPubKeyCert")]
        [JsonProperty("signPubKeyCert")]
        public string signPubKeyCert { get; set; }

        /// <summary>
        /// 银联受理订单号
        /// </summary>
        [HttpParam("tn")]
        [JsonProperty("tn")]
        public string tn { get; set; }

        /// <summary>
        /// 订单发送时间，YYYYMMDDhhmmss
        /// </summary>
        [HttpParam("txnTime")]
        [JsonProperty("txnTime")]
        public string txnTime { get; set; }
        /// <summary>
        ///请求方保留域
        /// </summary>
        [HttpParam("reqReserved")]
        [JsonProperty("reqReserved")]
        public string reqReserved { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string merId { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderId")]
        [JsonProperty("orderId")]
        public string orderId { get; set; }
        /// <summary>
        /// 保留域
        /// </summary>
        [HttpParam("reserved")]
        [JsonProperty("reserved")]
        public string reserved { get; set; }
    }
}
