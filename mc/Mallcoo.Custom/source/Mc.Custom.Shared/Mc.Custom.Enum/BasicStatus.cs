using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 常用的禁用/激活状态枚举
    /// </summary>
    public enum BasicStatus
    {
        /// <summary>
        /// 禁用
        /// </summary>
        [Description("禁用")]
        Disabled = 0,
        /// <summary>
        /// 激活
        /// </summary>
        [Description("激活")]
        Active = 1,
    }
}
