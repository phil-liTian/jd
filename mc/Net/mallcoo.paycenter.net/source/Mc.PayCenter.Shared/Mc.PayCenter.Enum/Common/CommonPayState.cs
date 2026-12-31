using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 通用支付状态
    /// </summary>
    public enum CommonPayState
    {
        /// <summary>
        /// 等待支付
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
