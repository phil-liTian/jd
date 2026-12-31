using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 数据状态
    /// </summary>
    public enum DataStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 正常|0
        /// </summary>
        [Description("正常")]
        Normal = 1,
        /// <summary>
        /// 已作废|2
        /// </summary>
        [Description("已作废")]
        Invalid = 2
    }
}
