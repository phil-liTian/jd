using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 执行状态
    /// </summary>
    public enum CustomOrderStatusTaskStatus
    {
        /// <summary>
        /// 排队中
        /// </summary>
        Queue=1,
        /// <summary>
        /// 执行中
        /// </summary>
        Executing = 5,
        /// <summary>
        /// 处理成功
        /// </summary>
        Success = 10,
        /// <summary>
        /// 处理失败
        /// </summary>
        Failure = 15,
        /// <summary>
        /// 执行完成
        /// </summary>
        Complete = 20,
    }
}
