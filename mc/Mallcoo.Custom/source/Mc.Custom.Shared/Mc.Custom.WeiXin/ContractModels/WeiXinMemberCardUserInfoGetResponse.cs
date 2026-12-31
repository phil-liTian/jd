using Senparc.Weixin.Entities;
using Senparc.Weixin.MP.AdvancedAPIs.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinMemberCardUserInfoGetResponse: UserinfoGetResult
    {
        public bool has_active { get; set; }
    }
}
