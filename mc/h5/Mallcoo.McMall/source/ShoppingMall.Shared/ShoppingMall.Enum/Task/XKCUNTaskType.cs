using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 享库存任务类型
    /// </summary>
    public enum XKCUNTaskType
    {
        /// <summary>
        /// 出券
        /// </summary>
        CouponSend=1,

        /// <summary>
        /// 商品
        /// </summary>
        Product=2,

        /// <summary>
        /// 支付回调
        /// </summary>
        OrderPay=3,

        /// <summary>
        /// 核销
        /// </summary>
        CouponVerify=4,

        /// <summary>
        /// 退款回调
        /// </summary>
        Refund=5,
    }
}
