using Senparc.Weixin.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class PayGiveMemberResponse : WxJsonResult
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
        public string rule_id { get; set; }
        public List<fail_mchid_list_item> fail_mchid_list { get; set; }
        public List<string> succ_mchid_list { get; set; }
    }

    public class fail_mchid_list_item
    {
        public string mchid { get; set; }
        public string errcode { get; set; }
        public string errmsg { get; set; }
        public string occupy_rule_id { get; set; }
        public string occupy_appid { get; set; }
    }
}
