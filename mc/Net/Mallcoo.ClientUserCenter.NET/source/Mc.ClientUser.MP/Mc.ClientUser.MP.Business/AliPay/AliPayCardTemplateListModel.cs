using System.Collections.Generic;
using Mc.ClientUser.Entity;

namespace Mc.ClientUser.MP.Business.AliPay
{
    public class AliPayCardTemplateListModel
    {
        public List<MemberCardConfigSNS> Templates { get; set; } = new List<MemberCardConfigSNS>();
        public Dictionary<long, string> CardNames { get; set; } = new Dictionary<long, string>();
        public int CurrentVersion { get; set; } = 30;
        public string TargetTemplateID { get; set; }
        public bool Filtered { get; set; }
    }
}
