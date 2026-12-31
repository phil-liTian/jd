using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销订单状态
    /// </summary>
    public enum DrpOrderStatus
    {
        /// <summary>
        /// 已创建
        /// </summary>
        Created = 1,

        /// <summary>
        /// 已取消
        /// </summary>
        Cancel = 3,

        /// <summary>
        /// 已支付
        /// </summary>
        Paid = 5,

        /// <summary>
        /// 全部退款
        /// </summary>
        AllRefund=6,

        /// <summary>
        /// 分账失败
        /// </summary>
        SubAmountFail = 7,

        /// <summary>
        /// 解冻
        /// </summary>
        Traw = 8,
    }
}
