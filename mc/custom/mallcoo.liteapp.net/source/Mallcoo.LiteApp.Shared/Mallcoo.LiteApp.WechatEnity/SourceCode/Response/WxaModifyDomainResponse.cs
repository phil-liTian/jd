using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaModifyDomainResponse : BaseResponse
    {
        public List<string> requestdomain { get; set; }
        public List<string> wsrequestdomain { get; set; }
        public List<string> uploaddomain { get; set; }
        public List<string> downloaddomain { get; set; }
    }
}
