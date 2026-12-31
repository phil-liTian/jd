using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 外部调用状态
    /// </summary>
    public enum ExternCallStatus
    {
        /// <summary>
        /// 未调用
        /// </summary>
        NotCall = -1,

        /// <summary>
        /// 失败
        /// </summary>
        Fail = 0,

        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        Calling = 2,
    }
}
