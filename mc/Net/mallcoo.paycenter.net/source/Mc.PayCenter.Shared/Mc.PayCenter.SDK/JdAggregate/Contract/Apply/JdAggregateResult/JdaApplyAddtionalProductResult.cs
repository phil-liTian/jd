using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 增开产品请求返回参数
    /// </summary>
    public class JdaApplyAddtionalProductResult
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
    }
}
