using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.XC
{
    public enum NoCarStatus
    {

        [Description("进场")]
        ComeIn = 1,

        [Description("出场")]
        ComeOut = 2
    }


    /// <summary>
    /// 出场状态
    /// </summary>
    public enum NoCarOutStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnow = 0,

        /// <summary>
        /// 未出场
        /// </summary>
        [Description("未出场")]
        In = 1,

        /// <summary>
        /// 已出场
        /// </summary>
        [Description("已出场")]
        Out = 2
    }
}
