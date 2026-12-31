using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 上传图片返回结果
    /// </summary>
    public class CircleMediaUploadResult: WxBusinessCircleApplyBaseResult
    {
        /// <summary>
        /// 媒体文件标识 Id
        /// </summary>
        [HttpParam("media_id")]
        public string media_id { get; set; }
    }
}
