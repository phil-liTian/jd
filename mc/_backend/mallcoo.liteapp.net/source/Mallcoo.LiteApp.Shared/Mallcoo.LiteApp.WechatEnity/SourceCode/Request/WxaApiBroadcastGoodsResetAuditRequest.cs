using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaApiBroadcastGoodsResetAuditRequest : BaseRequest
    {
        public long auditId { get; set; }
        public long goodsId { get; set; }
    }
  
}
