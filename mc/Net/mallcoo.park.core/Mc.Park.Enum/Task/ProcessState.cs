using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum.Task
{
    /// <summary>
    ///  任务状态
    /// </summary>
    public enum ProcessState
    {
        /// <summary>
        /// 待执行0
        /// </summary>
        [Description("待执行")]
        Wait = 0,
        /// <summary>
        /// 执行中1
        /// </summary>
        [Description("执行中")]
        Running = 1,
        /// <summary>
        /// 需要重试2
        /// </summary>
        [Description("需要重试")]
        NeedRetry = 2,
        /// <summary>
        /// 已完成3
        /// </summary>
        [Description("已完成")]
        Completed = 3
    }
}
