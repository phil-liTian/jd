using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaQueryQuotaResponse : BaseResponse
    {
        public int rest { get; set; }
        public int limit { get; set; }
        public int speedup_rest { get; set; }
        public int speedup_limit { get; set; }
    }
}
