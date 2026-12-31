using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付确认报单结果集
    /// </summary>
    public class JdAConfirmApplyMentStateResult
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 确认结果
        /// </summary>
        [JsonProperty("confirmResult")]
        public string ConfirmResult { get; set; }
        /// <summary>
        /// 确认失败原因
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
