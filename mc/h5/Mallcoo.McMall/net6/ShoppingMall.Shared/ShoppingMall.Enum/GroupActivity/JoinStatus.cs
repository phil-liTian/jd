using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 拼团参与状态
    /// </summary>
    public enum JoinStatus
    {
        /// <summary>
        /// 待支付
        /// </summary>
        UnPay = 1,

        /// <summary>
        ///参与成功
        /// </summary>
        Success = 2,

        /// <summary>
        ///参与失败
        /// </summary>
        Failed = 3,

        /// <summary>
        /// 已经退款
        /// </summary>
        Returned=4
    }
}
