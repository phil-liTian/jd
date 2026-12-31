using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    /// Url Schema
    /// </summary>
    public class WxGenerateSchemeResponse : BaseResponse
    {
        /// <summary>
        /// 生成的小程序scheme码
        /// </summary>
        public string openlink { get; set; }
    }


}
