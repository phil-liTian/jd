using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetQRCodeRuleModel
    {
        public string AppID { get; set; }

        public List<string> RuleList { get; set; }

        public string JumpPubQuota { get; set; }
    }

    public class GetAliQRCodeRuleModel
    {
        public string AppID { get; set; }

        public List<GetAliQRCodeRuleEntity> RuleList { get; set; }

        public string JumpPubQuota { get; set; }
    }

    public class GetAliQRCodeRuleEntity
    {
        public string RouteUrl { get; set; }
        public string RedirectPage { get; set; }
        public string RouteGroup { get; set; }
    }

}