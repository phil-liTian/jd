using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    public enum CheckInActivityStatus
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Deleted = -1,

        /// <summary>
        /// 过期|0
        /// </summary>
        [Description("过期")]
        Expire = 0,

        /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常")]
        Normal = 1
    }
}
