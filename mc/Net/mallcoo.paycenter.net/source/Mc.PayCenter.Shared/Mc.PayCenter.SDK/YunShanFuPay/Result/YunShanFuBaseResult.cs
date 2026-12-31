using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付基础返回参数
    /// </summary>
    public class YunShanFuBaseResult
    {
        /// <summary>
        /// 应答码
        /// </summary>
        [HttpParam("respCode")]
        [JsonProperty("respCode")]
        public string respCode { get; set; }
        /// <summary>
        /// 应答信息
        /// </summary>
        [HttpParam("respMsg")]
        [JsonProperty("respMsg")]
        public string respMsg { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("signature")]
        [JsonProperty("signature")]
        public string signature { get; set; }

        /// <summary>
        /// 签名方法
        /// </summary>
        [HttpParam("signMethod")]
        [JsonProperty("signMethod")]
        public string signMethod { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string version { get; set; }

        /// <summary>
        /// 编码方式,默认取值：UTF-8
        /// </summary>
        [HttpParam("encoding")]
        [JsonProperty("encoding")]
        public string encoding { get; set; }



        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("txnType")]
        [JsonProperty("txnType")]
        public string txnType { get; set; }

        /// <summary>
        /// 交易子类
        /// </summary>
        [HttpParam("txnSubType")]
        [JsonProperty("txnSubType")]
        public string txnSubType { get; set; }

        /// <summary>
        /// 接入类型
        /// </summary>
        [HttpParam("accessType")]
        [JsonProperty("accessType")]
        public string accessType { get; set; }
    }
}
