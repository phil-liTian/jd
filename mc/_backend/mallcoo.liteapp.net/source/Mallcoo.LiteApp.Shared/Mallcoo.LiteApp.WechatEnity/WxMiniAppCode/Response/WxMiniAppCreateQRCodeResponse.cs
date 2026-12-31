using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxMiniAppCreateQRCodeResponse : BaseResponse
    {
        public string contentType { get; set; }

        public byte[] buffer { get; set; }
    }

  
}
