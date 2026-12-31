using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.PushPlan
{
    public enum MsgType
    {
        /// <summary>
        /// 站内信
        /// </summary>
        [Description("站内信")]
        Message = 1,

        /// <summary>
        /// 模板消息
        /// </summary>
        [Description("模板消息")]
        TemplateMsg = 2
    }
}
