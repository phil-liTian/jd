using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaApiBroadcastGetApprovedGoodsRequest : BaseRequest
    {
        public int offset { get; set; }
        public int limit { get; set; }
        public int status { get; set; }
    }
 
}
