using Mc.PayCenter.Entity;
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
    /// 增开支付产品查询参数
    /// </summary>
    public class JdaApplyAddtionalProductQueryData : JdaBaseRequestModel
    {
        /// <summary>
        /// 申请单请求流水号
        /// </summary>
        [JsonProperty("batchId")]
        public string BatchId { get; set; }

        public JdaApplyAddtionalProductQueryData(JdaShopApplyMentsInfo info,string batchId, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            CustomerNum = info.CustomerNum;
            BatchId = batchId;
        }
    }
}
