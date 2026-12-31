using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.WebSite
{

    public class WeixinQrCodeJumpDeleteRequest
    {
        public string appId { get; set; }

        public long mallId { get; set; }

        public string prefix { get; set; }

        public WeixinQrCodeJumpDeleteRequest(string appId, long mallId, string prefix)
        {
            this.appId = appId;
            this.mallId = mallId;
            this.prefix = prefix;
        }
    }
}
