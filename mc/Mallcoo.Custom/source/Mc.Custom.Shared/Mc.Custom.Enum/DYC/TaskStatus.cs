using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.DYC
{
    /// <summary>
    /// 任务完成状态
    /// </summary>
    public enum TaskStatus
    {
        /// <summary>
        /// 未开始
        /// </summary> 
        /// 
        [Description("去完成")]
        NotStarted,
        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        InProgress,
        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Completed
    }
}
