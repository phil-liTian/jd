using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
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
    /// 白条签约查询请求参数
    /// </summary>
    public class WhiteBillQuerySignRequest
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
        /// 合同编码
        /// </summary>
        [JsonProperty("contractCode")]
        public string ContractCode { get; set; }

        public WhiteBillQuerySignRequest(JdaShopApplyMentsInfo info,string contractCode, JdaApplyAccount account)
        {
            CustomerNum = info.CustomerNum;
            AgentNum = account.AgentNum;
            ContractCode = contractCode;
        }
    }
}
