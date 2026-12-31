
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Enum
{
    /// <summary>
    /// 事务操作
    /// </summary>
    public enum TransactionStatus
    {
        /// <summary>
        /// 提交
        /// </summary>
        Commit = 1,
        /// <summary>
        /// 回滚
        /// </summary>
        RollBack = 2,
        /// <summary>
        /// 未确定
        /// </summary>
        Unkonw=3

    }
}
