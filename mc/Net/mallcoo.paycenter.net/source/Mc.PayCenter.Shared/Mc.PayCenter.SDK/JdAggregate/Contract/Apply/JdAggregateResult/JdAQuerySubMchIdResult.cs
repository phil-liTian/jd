using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 查询二级商编返回参数
    /// </summary>
    public class JdAQuerySubMchIdResult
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
        /// 产品二级商户编号
        /// </summary>
        [JsonProperty("productCustomerNo")]
        public string ProductCustomerNo { get; set; }
    }
}
