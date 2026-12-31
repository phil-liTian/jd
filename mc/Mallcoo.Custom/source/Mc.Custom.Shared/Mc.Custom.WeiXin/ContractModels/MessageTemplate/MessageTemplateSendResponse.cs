using Senparc.Weixin.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels.MessageTemplate
{
    public class MessageTemplateSendResponse : WxJsonResult
    {
        public long msgid { get; set; }
    }
}
