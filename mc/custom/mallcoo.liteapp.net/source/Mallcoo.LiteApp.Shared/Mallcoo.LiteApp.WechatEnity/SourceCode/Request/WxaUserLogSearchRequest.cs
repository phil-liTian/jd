using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaUserLogSearchRequest : BaseRequest
    {
        public  string date { get; set; }
        public long begintime { get; set; }
        public long endtime { get; set; }
        public int start { get; set; }
        public int limit { get; set; }
        public string traceId { get; set; }
        public string url { get; set; }
        public string id { get; set; }
        public string filterMsg { get; set; }
        public int level { get; set; }
    }
}
