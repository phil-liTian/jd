using Senparc.Weixin.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class WeiXinGetMemberCardActivateUrlResult : WxJsonResult
    {
        public string url { get; set; }
    }
}
