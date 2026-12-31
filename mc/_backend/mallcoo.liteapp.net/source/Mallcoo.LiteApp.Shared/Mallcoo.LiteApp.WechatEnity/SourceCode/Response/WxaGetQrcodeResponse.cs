using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaGetQrcodeResponse : BaseResponse
    {
        /// <summary>
        /// 小程序图片
        /// </summary>
        public byte[] Image { get; set; }
    }
}
