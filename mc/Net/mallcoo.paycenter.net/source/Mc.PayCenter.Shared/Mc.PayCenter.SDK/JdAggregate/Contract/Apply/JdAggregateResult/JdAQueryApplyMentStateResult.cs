using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 
    /// </summary>
    public class JdAQueryApplyMentStateResult
    {
        /// <summary>
        ///商铺信息集合
        /// </summary>
        [JsonProperty("declareList")]
        public List<JdAQueryApplyMentStateModel> DeclareList { get; set; }
    }


    /// <summary>
    /// 京东聚合支付查询商铺信息返回实体
    /// </summary>
    public class JdAQueryApplyMentStateModel
    {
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
        /// 审核状态
        /// </summary>
        [JsonProperty("declareStatus")]
        public string DeclareStatus { get; set; }
        /// <summary>
        /// 审核意见
        /// </summary>
        [JsonProperty("auditOpinion")]
        public string AuditOpinion { get; set; }
        /// <summary>
        /// 是否可修改
        /// </summary>
        [JsonProperty("canUpdate")]
        public string CanUpdate { get; set; }

        /// <summary>
        /// 保单步骤
        /// </summary>
        [JsonProperty("currentStep")]
        public string CurrentStep { get; set; }
    }
}
