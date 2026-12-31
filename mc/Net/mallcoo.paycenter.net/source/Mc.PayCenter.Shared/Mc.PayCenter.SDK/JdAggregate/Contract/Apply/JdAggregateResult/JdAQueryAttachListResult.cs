using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付查询附件列表结果集
    /// </summary>
    public class JdAQueryAttachListResult
    {
        /// <summary>
        ///账户类型
        /// </summary>
        [JsonProperty("accountType")]
        public string AccountType { get; set; }

        /// <summary>
        ///附件信息集合
        /// </summary>
        [JsonProperty("attachList")]
        public List<JdAQueryAttachModel> AttachList { get; set; }
    }

    /// <summary>
    /// 附件信息实体
    /// </summary>
    public class JdAQueryAttachModel
    {
        /// <summary>
        /// 附件编号
        /// </summary>
        [JsonProperty("attachNum")]
        public string AttachNum { get; set; }
        /// <summary>
        /// 附件名称
        /// </summary>
        [JsonProperty("fileName")]
        public string FileName { get; set; }
        /// <summary>
        /// 附件地址
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        [JsonProperty("attachType")]
        public string AttachType { get; set; }
    }
}
