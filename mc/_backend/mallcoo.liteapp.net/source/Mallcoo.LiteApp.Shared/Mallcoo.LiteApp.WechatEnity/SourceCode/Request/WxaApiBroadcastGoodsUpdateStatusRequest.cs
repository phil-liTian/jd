using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaApiBroadcastGoodsUpdateStatusRequest : BaseRequest
    {
        public long[] goods_ids { get; set; }
    }
 
}
