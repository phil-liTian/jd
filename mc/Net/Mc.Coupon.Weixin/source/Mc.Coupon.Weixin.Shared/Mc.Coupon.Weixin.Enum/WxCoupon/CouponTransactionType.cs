using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 明细类型
    /// </summary>
    public enum CouponTransactionType
    {
        /// <summary>
        /// 支付
        /// </summary>
        Pay = 1,
        /// <summary>
        /// 退款
        /// </summary>
        Refund = 2
    }
}