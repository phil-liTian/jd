using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销财务类型
    /// </summary>
    public enum DrpFinanceType
    {
        /// <summary>
        /// 收入
        /// </summary>
        Income = 1,

        /// <summary>
        /// 用户退款
        /// </summary>
        Refund = 2,

        /// <summary>
        /// 售后退款
        /// </summary>
        AfterSale = 3,
    }
}
