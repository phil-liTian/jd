using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaApiBroadcastGoodsMediaImageUploadRequest : BaseRequest
    {
        public MultipartContent media { get; set; }
        public string type { get; set; }
    }
 
}
