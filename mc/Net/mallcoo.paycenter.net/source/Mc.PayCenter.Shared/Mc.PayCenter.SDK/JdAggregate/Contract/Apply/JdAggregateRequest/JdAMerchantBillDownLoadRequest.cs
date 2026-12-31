using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 京东聚合二级商户账单请求参数
    /// </summary>
    public class JdAMerchantBillDownLoadRequest
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        [JsonProperty("agentNum")]
        public string AgentNum { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 账单日期
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }
    }
}
