using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付查询报单状态请求体
    /// </summary>
    public class JdAQueryApplyMentStateData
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
        /// 商户简称
        /// </summary>
        [JsonProperty("customerShortName")]
        public string CustomerShortName { get; set; }
        /// <summary>
        /// 报单状态
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        [JsonProperty("pageNum")]
        public string PageNum { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        public JdAQueryApplyMentStateData(string customerNum, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            CustomerNum = customerNum;
        }
    }
}
