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
    public class CustomField_My : Senparc.Weixin.MP.AdvancedAPIs.Card.CustomField
    {
        public string name_type { get; set; }
        public string name { get; set; }
        public string app_brand_user_name { get; set; }
        public string app_brand_pass { get; set; }
    }
}
