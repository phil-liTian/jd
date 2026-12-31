using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 任务状态
    /// </summary>
    [Description("任务状态")]
    public enum TaskStatusEnum
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 待执行 | 1
        /// </summary>
        [Description("待执行")]
        Wait = 1,

        /// <summary>
        /// 执行中 | 2
        /// </summary>
        [Description("执行中")]
        Handling = 2,

        /// <summary>
        /// 执行成功 | 3
        /// </summary>
        [Description("执行成功")]
        Success = 3,

        /// <summary>
        /// 执行失败 | 4
        /// </summary>
        [Description("执行失败")]
        Fail = 4,

        /// <summary>
        /// 无需执行
        /// </summary>
        [Description("无需执行")]
        NeedNotHandle = 5,
    }
}
