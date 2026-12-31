using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 查询商户认证状态请求参数
    /// </summary>
    public class JdAQueryShopAuthStatusData: JdaBaseRequestModel
    {
        /// <summary>
        /// 微信商户号
        /// </summary>
        [JsonProperty("subCustomerNum")]
        public string SubCustomerNum { get; set; }

        /// <summary>
        /// 查询银行类型
        /// </summary>
        [JsonProperty("bankType")]
        public string BankType { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="account"></param>
        public JdAQueryShopAuthStatusData(string customerNum,string subCustomerNum, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            CustomerNum = customerNum;
            SubCustomerNum = subCustomerNum;
        }
    }
}
