using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum
{
    /// <summary>
    /// 清结算中心 TransactionStatus
    /// </summary>
    public enum TransactionStatus
    {
        /// <summary>
        /// 提交
        /// </summary>
        Ensure = 1,

        /// <summary>
        /// 回滚
        /// </summary>
        RollBack = 2,

        /// <summary>
        /// 未确定
        /// </summary>
        UnEnsure = 3
    }
}
