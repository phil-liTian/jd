using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecTradeResult
    {
        /// <summary>
        /// 商户会员号
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string MerId { get; set; }

        /// <summary>
        /// 会员类型
        /// </summary>
        [HttpParam("merType")]
        [JsonProperty("merType")]
        public string MerType { get; set; }
        /// <summary>
        /// 字符集，固定值UTF-8
        /// </summary>
        [HttpParam("charset")]
        [JsonProperty("charset")]
        public string Charset { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        [HttpParam("formatType")]
        [JsonProperty("formatType")]
        public string FormatType { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }

        /// <summary>
        /// 签名数据
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }

        /// <summary>
        /// 加密类型
        /// </summary>
        [HttpParam("encType")]
        [JsonProperty("encType")]
        public string EncType { get; set; }
        /// <summary>
        /// 加密数据
        /// </summary>
        [HttpParam("data")]
        [JsonProperty("data")]
        public string Data { get; set; }

        /// <summary>
        /// 请求唯一标识
        /// </summary>
        [HttpParam("reqId")]
        [JsonProperty("reqId")]
        public string ReqId { get; set; }

        /// <summary>
        /// 请求时间，格式： yyyyMMddHHmmss
        /// </summary>
        [HttpParam("reqTime")]
        [JsonProperty("reqTime")]
        public string ReqTime { get; set; }
    }
}
