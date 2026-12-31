using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    /// 
    /// </summary>
    public class WxaApiBroadcastGoodsMediaImageUploadResponse : BaseResponse
    {
        public string type { get; set; }
        public string media_id { get; set; }
        public long created_at { get; set; }
    }

}
