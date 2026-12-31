using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 京东聚合支付进件附件信息请求参数
    /// </summary>
    public class JdaAttachInfoRequest
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        public string AttachType { get; set; }
        /// <summary>
        /// 附件文件
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        /// 附件编号
        /// </summary>
        public string AttachNum { get; set; }
    }
}
