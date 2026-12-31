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
    /// 查询二级商编请求参数
    /// </summary>
    public class JdAQuerySubMchIdData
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
        /// 商户产品类型
        /// </summary>
        [JsonProperty("productType")]
        public string ProductType { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        public JdAQuerySubMchIdData(string customerNum, string productType, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            CustomerNum = customerNum;
            ProductType = productType;
        }
    }
}
