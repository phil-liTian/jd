using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxMiniAppGetWxaCodeUnlimitedRequest : BaseRequest
    {
        public string scene { get; set; }
        public string page { get; set; }

        public double width { get; set; }

        public bool auto_color { get; set; }

        public object line_color { get; set; }

        public bool  is_hyaline { get; set; }
    }
}
