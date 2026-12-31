using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    ///修改商户信息结果集
    /// </summary>
    public class JdAModifyCustomerInfoResult
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
    }
}
