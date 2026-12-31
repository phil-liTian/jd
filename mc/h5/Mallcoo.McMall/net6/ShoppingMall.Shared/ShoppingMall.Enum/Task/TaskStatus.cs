using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Task
{
    /// <summary>
    /// 通用任务状态枚举
    /// </summary>
    public enum TaskStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None = 0,

        /// <summary>
        /// 等待执行
        /// </summary>
        Wait = 1,

        /// <summary>
        /// 执行中
        /// </summary>
        Process = 2,

        /// <summary>
        /// 执行成功
        /// </summary>
        Success = 3,

        /// <summary>
        /// 执行失败
        /// </summary>
        Fail = 4,

        /// <summary>
        /// 失败不重试
        /// </summary>
        FailNotRetry=5,
    }
}
