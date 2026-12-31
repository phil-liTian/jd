using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 增开进件渠道查询结果
    /// </summary>
    public class JdaApplyAddtionalProductQueryResult
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 申请单流水号
        /// </summary>
        [JsonProperty("batchId")]
        public string BatchId { get; set; }
        /// <summary>
        /// 增开申请单代码
        /// </summary>
        [JsonProperty("applyCode")]
        public string ApplyCode { get; set; }

        /// <summary>
        /// 增开申请单描述
        /// </summary>
        [JsonProperty("applyMsg")]
        public string ApplyMsg { get; set; }

        /// <summary>
        /// 增开产品详情
        /// </summary>
        [JsonProperty("applyDetail")]
        public List<ApplyAddtionalProductApplyDetail> ApplyDetails { get; set; }
    }

    /// <summary>
    /// 增开产品详情
    /// </summary>
    public class ApplyAddtionalProductApplyDetail
    {
        /// <summary>
        /// 打款验证代码
        /// </summary>
        [JsonProperty("bankType")]
        public string BankType { get; set; }

        /// <summary>
        /// 产品开通状态
        /// </summary>
        [JsonProperty("applyStatus")]
        public string ApplyStatus { get; set; }
    }
}
