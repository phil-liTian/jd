using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    public enum WxCouponStatus
    {
        /// <summary>
        /// 已使用
        /// </summary>
        USED = 1,
        /// <summary>
        /// 已过期
        /// </summary>
        EXPIRED=2,
        /// <summary>
        /// 可用
        /// </summary>
        SENDED = 3,
    }
}
