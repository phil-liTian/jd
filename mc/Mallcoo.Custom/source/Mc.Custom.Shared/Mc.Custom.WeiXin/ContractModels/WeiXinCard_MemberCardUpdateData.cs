using Senparc.Weixin.MP.AdvancedAPIs.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinCard_MemberCardUpdateData : Card_MemberCardUpdateData
    {
        public bool wx_activate_after_submit { get; set; }
        public string wx_activate_after_submit_url { get; set; }
    }
}
