using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 完成保单返回结果集
    /// </summary>
    public class JdACompleteApplyMentResult
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string customerNum { get; set; }
        /// <summary>
        /// 商户全称
        /// </summary>
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        [JsonProperty("declareStatus")]
        public string DeclareStatus { get; set; }
        /// <summary>
        /// 报单描述
        /// </summary>
        [JsonProperty("auditMsg")]
        public string AuditMsg { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 有效地址
        /// </summary>
        [JsonProperty("activeAddress")]
        public string ActiveAddress { get; set; }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        [JsonProperty("email")]
        public string Email { get; set; }
    }
}
