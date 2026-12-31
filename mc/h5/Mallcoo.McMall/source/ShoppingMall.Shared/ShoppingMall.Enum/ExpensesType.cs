using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 计费方式
    /// </summary>
    [Flags]
    public enum ExpensesType : int
    {
        /// <summary>
        /// 现金 | 1
        /// </summary>
        Cash = 1,
        /// <summary>
        /// 积分 | 2
        /// </summary>
        Points = 2,

        /*
         * 现金或积分的类别将Cash和Points做位运算（指的是全额现金支付或全额积分支付） | 3
         */

        /// <summary>
        /// 现金+积分 | 4 （xx元+xx积分）
        /// </summary>
        CashAndPoints = 4
    }
}
