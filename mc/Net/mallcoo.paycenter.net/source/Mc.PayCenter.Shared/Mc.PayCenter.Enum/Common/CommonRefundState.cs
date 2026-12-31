using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{

    /// <summary>
    /// 通用退款状态
    /// </summary>
    public enum CommonRefundState
    {
        /// <summary>
        /// 等待处理
        /// </summary>
        Waiting = 1,
        /// <summary>
        /// 成功
        /// </summary>
        Success = 2,
        /// <summary>
        /// 失败
        /// </summary>
        Failed = 3,
    }
}
