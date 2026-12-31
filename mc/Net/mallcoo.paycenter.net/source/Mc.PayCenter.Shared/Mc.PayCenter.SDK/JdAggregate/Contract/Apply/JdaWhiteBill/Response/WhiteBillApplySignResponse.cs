using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 白条申请签约返回参数
    /// </summary>
    public class WhiteBillApplySignResponse
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 合同编码
        /// </summary>
        [JsonProperty("contractCode")]
        public string ContractCode { get; set; }
        /// <summary>
        /// 签约 url
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// 提交返回代码
        /// </summary>
        [JsonProperty("applyCode")]
        public string ApplyCode { get; set; }

        /// <summary>
        /// 提交返回描述
        /// </summary>
        [JsonProperty("applyMsg")]
        public string ApplyMsg { get; set; }
    }
}
