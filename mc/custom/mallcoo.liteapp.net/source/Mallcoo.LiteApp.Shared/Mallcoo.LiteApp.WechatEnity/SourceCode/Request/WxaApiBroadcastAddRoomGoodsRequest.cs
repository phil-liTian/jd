using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaApiBroadcastAddRoomGoodsRequest : BaseRequest
    {
        public long[] ids { get; set; }
        public long roomId { get; set; }
    }
 
}
