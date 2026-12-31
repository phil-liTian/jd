using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Senparc.Weixin.MP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class Card_MemberCard_Cell_My : Senparc.Weixin.MP.AdvancedAPIs.Card.CustomCell
    {
        public string app_brand_user_name { get; set; }
        public string app_brand_pass { get; set; }
    }
}
