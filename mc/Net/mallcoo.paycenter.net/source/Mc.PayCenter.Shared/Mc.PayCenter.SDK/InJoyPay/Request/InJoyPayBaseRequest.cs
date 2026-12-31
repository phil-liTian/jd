using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇基础参数
    /// </summary>
    public class InJoyPayBaseRequest
    {
        /// <summary>
        /// 接口版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string version { get; set; }

        /// <summary>
        /// 签名类型,仅支持RSA
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("merchantNo")]
        [JsonProperty("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 集团商户号
        /// </summary>
        [HttpParam("orgMerchantNo")]
        [JsonProperty("orgMerchantNo")]
        public string orgMerchantNo { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string sign { get; set; }

        public InJoyPayBaseRequest(InJoyPayAccount account)
        {
            signType = "RSA";
            version = "1.0";
            merchantNo = account.MerchantNo;
        }
    }
}
