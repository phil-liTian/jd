using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinPayGiveMemberRequest
    {
        public rule_info rule_info { get; set; }
    }
    public class rule_info
    {
        public const string type = "RULE_TYPE_PAY_MEMBER_CARD";
        public base_info base_info { get; set; }
        public member_rule member_rule { get; set; }
    }

    public class base_info
    {
        public List<string> mchid_list { get; set; }
        public long begin_time { get; set; }
        public long end_time { get; set; }
    }
    public class member_rule
    {
        public string card_id { get; set; }
        public long least_cost { get; set; }
        public long max_cost { get; set; }
        public string jump_url { get; set; }
    }
}
