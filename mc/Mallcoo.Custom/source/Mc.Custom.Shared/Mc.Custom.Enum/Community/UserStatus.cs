using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Community
{
    /// <summary>
    /// 社群用户状态
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// 冻结或禁用|0
        /// </summary>
        [Description("禁用")]
        Freezed = 0,

        /// <summary>
        /// 正常或启用|1
        /// </summary>
        [Description("启用")]
        Normal = 1,
    }
}
