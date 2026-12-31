using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxMiniAppGetWxaCodeRequest : BaseRequest
    {
        public string path { get; set; }
        public double width { get; set; }

        public bool auto_color { get; set; }

        public Dictionary<string, object> line_color { get; set; }

        public bool  is_hyaline { get; set; }
    }
}
