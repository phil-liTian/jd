using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdAggregateRequest
{
    /// <summary>
    /// 京东聚合支付查询商户请求体
    /// </summary>
    public class JdAQueryCustomerInfoData
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [HttpParam("customerNum")]
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
    }
}
