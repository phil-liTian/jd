using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XYTGH
{
    /// <summary>
    /// 使用状态
    /// </summary>
    public enum UseStatus
    {
        /// <summary>
        /// 待使用
        /// </summary>
        [Description("待使用")]
        WaitUse =0,
        /// <summary>
        /// 已使用
        /// </summary>
        [Description("已使用")]
        Used =1,
        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expiry = -1
    }
}
