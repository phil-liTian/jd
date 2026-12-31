using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 程序基于模板上传版本
    /// </summary>
    public class MiniVersionUploadEntity : BaseAlipayMiniRequest
    {
        /// <summary>
        /// 小程序模板版本号。版本号必须满足 x.y.z, 且均为数字。不传默认使用最新在架（已上架）模板版本。
        /// </summary>
        public string template_version { get; set; }

        /// <summary>
        /// 自定义参数，用于配置商家小程序的个性化内容，具体使用方法参见示例代码
        /// </summary>
        public string ext { get; set; }

        /// <summary>
        /// 小程序模板 APPID
        /// </summary>
        public string template_id { get; set; }

        /// <summary>
        /// 商家小程序版本号。版本号必须满足 x.y.z, 且均为数字。要求版本号比商户之前最新的版本号高
        /// </summary>
        public string app_version { get; set; }
    }
}
