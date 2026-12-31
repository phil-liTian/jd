using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaPluginRequest : BaseRequest
    {
        public string action { get; set; }
        public string plugin_appid { get; set; }
        public string user_version { get; set; }
    }
}
