using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 白条打款验证请求参数
    /// </summary>
    public class WhiteBillVerifyAmountRequest
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 代理商编号
        /// </summary>
        [JsonProperty("agentNum")]
        public string AgentNum { get; set; }
        /// <summary>
        /// 打款验证金额
        /// </summary>
        [JsonProperty("amount")]
        public string Amount { get; set; }
    }
}
