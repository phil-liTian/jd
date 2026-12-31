using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付修改附件请求体
    /// </summary>
   public class JdAModifyAttachInfoData
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        [JsonProperty("attachType")]
        public string AttachType { get; set; }
        /// <summary>
        /// 附件文件
        /// </summary>
        [JsonProperty("file")]
        public string File { get; set; }

        /// <summary>
        /// 附件编号
        /// </summary>
        [JsonProperty("attachNum")]
        public string AttachNum { get; set; }
    }
}
