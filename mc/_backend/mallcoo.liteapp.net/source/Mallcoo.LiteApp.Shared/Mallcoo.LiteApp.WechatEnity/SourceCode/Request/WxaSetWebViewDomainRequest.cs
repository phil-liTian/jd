using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaSetWebViewDomainRequest : BaseRequest
    {
        public string action { get; set; }
        public List<string> webviewdomain { get; set; }
    }
}
