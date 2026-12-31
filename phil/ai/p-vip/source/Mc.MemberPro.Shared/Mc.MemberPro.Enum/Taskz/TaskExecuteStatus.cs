using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 任务执行状态枚举
    /// </summary>
    public enum TaskExecuteStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 待执行 | 1
        /// </summary>
        [Description("待执行")]
        Waiting = 1,

        /// <summary>
        /// 处理成功 | 2
        /// </summary>
        [Description("处理成功")]
        Success = 2,

        /// <summary>
        /// 处理失败 | 3
        /// </summary>
        [Description("处理失败")]
        Fail = 3,
    }
}
