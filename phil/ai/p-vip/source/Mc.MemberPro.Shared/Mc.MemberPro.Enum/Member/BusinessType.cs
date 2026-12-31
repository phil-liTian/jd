using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 付费会员权益发放业务类别枚举
    /// </summary>
    [Description("奖励类型")]
    public enum BusinessType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// IMS | 1
        /// </summary>
        [Description("IMS")]
        IMS = 1,
    }
}
