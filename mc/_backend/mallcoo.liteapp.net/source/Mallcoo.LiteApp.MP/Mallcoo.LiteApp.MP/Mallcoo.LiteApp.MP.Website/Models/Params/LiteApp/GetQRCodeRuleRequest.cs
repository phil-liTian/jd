using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetQRCodeRuleRequest
    {
        public List<GetQrCodeRuleEntity> AppArray { get; set; }
    }

    public class GetQrCodeRuleEntity
    {
        public long MiniAppID { get; set; }
        public string AppID { get; set; }
    }
}