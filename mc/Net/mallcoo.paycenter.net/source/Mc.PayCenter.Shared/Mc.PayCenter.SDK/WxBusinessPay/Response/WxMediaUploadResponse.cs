using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay.Response
{
    /// <summary>
    /// 图片上传响应参数
    /// </summary>
    public class WxMediaUploadResponse: WxBusinessResponseBase
    {
        /// <summary>
        /// 业务申请编号
        /// </summary>
        [HttpParam("media_id")]
        public string media_id { get; set; }
    }
}
