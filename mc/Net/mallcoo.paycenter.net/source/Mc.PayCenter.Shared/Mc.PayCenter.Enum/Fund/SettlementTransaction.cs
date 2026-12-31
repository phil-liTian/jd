using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 结算中心结果处理
    /// </summary>
    public enum SettlementTransaction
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
        Unkonw = 3
    }
}
