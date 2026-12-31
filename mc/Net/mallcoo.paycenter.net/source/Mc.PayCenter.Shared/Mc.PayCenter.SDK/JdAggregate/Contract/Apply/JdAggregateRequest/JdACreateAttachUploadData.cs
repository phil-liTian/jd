using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 附件上传接口
    /// </summary>
    public class JdACreateAttachUploadData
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
        /// 加载数据
        /// </summary>
        /// <param name="url"></param>
        /// <param name="attachType"></param>
        /// <param name="customerNum"></param>
        public JdACreateAttachUploadData(string url,string attachType,string customerNum)
        {
            CustomerNum = customerNum;
            AttachType = attachType;
            File = Util.ImageUtil.GetImageBase64String(url);
        }
    }
}
