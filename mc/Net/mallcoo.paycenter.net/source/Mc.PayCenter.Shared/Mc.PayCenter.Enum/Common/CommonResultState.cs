using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 通用结果状态
    /// </summary>
    public enum CommonResultState : int
    {
        /// <summary>
        /// 等待处理
        /// </summary>
        Waiting = 0,
        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 2,
        /// <summary>
        /// 已受理
        /// </summary>
        ACCEPT=3,
    }
}
