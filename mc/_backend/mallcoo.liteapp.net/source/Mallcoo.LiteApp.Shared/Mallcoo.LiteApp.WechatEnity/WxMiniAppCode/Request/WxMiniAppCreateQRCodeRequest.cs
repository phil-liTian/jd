using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxMiniAppCreateQRCodeRequest : BaseRequest
    {
        public string path { get; set; }
        public double width { get; set; }
    }
}
