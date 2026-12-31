using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 续费单状态
    /// </summary>
    public enum ReOrderStatus
    {

        /// <summary>
        /// 未支付
        /// </summary>
        UnPay=1,

        /// <summary>
        /// 已支付
        /// </summary>
        Paid=2,

        /// <summary>
        /// 已寄存
        /// </summary>
        Complete = 5,

        /// <summary>
        /// 取消
        /// </summary>
        Canceled =99,
    }
}
