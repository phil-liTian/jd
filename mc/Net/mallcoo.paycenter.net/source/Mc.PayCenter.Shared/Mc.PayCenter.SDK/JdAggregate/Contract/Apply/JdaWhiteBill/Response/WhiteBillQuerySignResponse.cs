using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 白条签约查询返回参数
    /// </summary>
    public class WhiteBillQuerySignResponse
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
        /// 合同名称
        /// </summary>
        [JsonProperty("contractName")]
        public string ContractName { get; set; }

        /// <summary>
        /// 签约url
        /// </summary>
        [JsonProperty("contractDownloadUrl")]
        public string ContractDownloadUrl { get; set; }

        /// <summary>
        /// 合同签署时间
        /// </summary>
        [JsonProperty("contractSignTime")]
        public string ContractSignTime { get; set; }

        /// <summary>
        /// 合同失效时间
        /// </summary>
        [JsonProperty("contractExpireTime")]
        public string ContractExpireTime { get; set; }

        /// <summary>
        /// 合同履行状态
        /// </summary>
        [JsonProperty("contractStatus")]
        public int ContractStatus { get; set; }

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
