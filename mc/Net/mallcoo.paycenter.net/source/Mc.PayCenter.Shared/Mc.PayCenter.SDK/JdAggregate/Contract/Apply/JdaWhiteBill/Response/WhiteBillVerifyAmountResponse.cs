using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 白条打款验证返回参数
    /// </summary>
    public class WhiteBillVerifyAmountResponse
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 代理商编号
        /// </summary>
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        /// <summary>
        /// 打款验证代码
        /// </summary>
        [JsonProperty("applyCode")]
        public string ApplyCode { get; set; }

        /// <summary>
        /// 打款验证描述
        /// </summary>
        [JsonProperty("applyMsg")]
        public string ApplyMsg { get; set; }
    }
}
