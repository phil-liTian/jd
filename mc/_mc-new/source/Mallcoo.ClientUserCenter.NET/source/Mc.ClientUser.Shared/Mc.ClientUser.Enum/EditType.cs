using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 修改方式
    /// </summary>
   public enum EditType:int
    {
        /// <summary>
        /// 编辑修改|1
        /// </summary>
        [Description("编辑修改")]
        Edit = 1,
        /// <summary>
        /// 批量导入|2
        /// </summary>
        [Description("批量导入")]
        Import = 2,
        /// <summary>
        /// 自动初始化|3
        /// </summary>
        [Description("自动初始化")]
        AutoInit = 3,
        /// <summary>
        /// 自动归档|4
        /// </summary>
        [Description("自动归档")]
        AutoArchiv = 4,
        /// <summary>
        /// 自动运维|5
        /// </summary>
        [Description("自动运维")]
        AutoDevOpe = 5,
        /// <summary>
        /// 每日自动归档|6
        /// </summary>
        [Description("每日自动归档")]
        DayAutoArchiv = 6,
    }
}
