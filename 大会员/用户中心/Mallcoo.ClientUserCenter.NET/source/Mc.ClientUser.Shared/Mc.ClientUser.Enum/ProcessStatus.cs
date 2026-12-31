using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    public enum ProcessStatus
    {
        /// <summary>
        /// 未处理
        /// </summary>
        [Description("未处理")]
        Normal = 1,
        /// <summary>
        ///完成
        /// </summary>
        [Description("完成")]
        Complete = 2,
        /// <summary>
        ///失败
        /// </summary>
        [Description("失败")]
        Fail = 3,
    }
}
