using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 附件上传接口返回结果集
    /// </summary>
    public class JdACreateAttachUploadResult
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
    }
}
