using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaGetLiveInfoRequest : BaseRequest
    {
        public string action { get; set; }
        public long room_id { get; set; }
        public int start { get; set; }
        public int limit { get; set; }
    }
}
