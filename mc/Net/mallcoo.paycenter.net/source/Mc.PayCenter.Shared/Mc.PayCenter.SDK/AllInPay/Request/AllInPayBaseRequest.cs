using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    /// <summary>
    /// 
    /// </summary>
    public class AllInPayBaseRequest
    {
        /// <summary>
        /// 集团商户号
        /// </summary>
        [HttpParam("orgid")]
        [JsonProperty("orgid")]
        public string Orgid { get; set; }

        /// <summary>
        /// 实际交易的商户号
        /// </summary>
        [HttpParam("cusid")]
        [JsonProperty("cusid")]
        public string CusId { get; set; }

        /// <summary>
        /// 平台分配的APPID
        /// </summary>
        [HttpParam("appid")]
        [JsonProperty("appid")]
        public string Appid { get; set; }

        /// <summary>
        /// 接口版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string Version { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string Sign { get; set; }

        public AllInPayBaseRequest(AllInPayAccount account)
        {
            CusId = account.CusId;
            Appid = account.AppId;
            Version = "11";
        } 
    }
}
