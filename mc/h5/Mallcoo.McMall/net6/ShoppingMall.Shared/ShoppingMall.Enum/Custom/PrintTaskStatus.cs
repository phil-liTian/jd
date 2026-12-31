using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 打印任务状态
    /// </summary>
    public enum PrintTaskStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 待处理 | 1
        /// </summary>
        Normal = 1,

        /// <summary>
        /// 处理中 | 2
        /// </summary>
        Printing = 2,

        /// <summary>
        /// 处理失败 | 3
        /// </summary>
        Failure = 3,

        /// <summary>
        /// 处理成功 | 4
        /// </summary>
        Success = 4,
    }
}
