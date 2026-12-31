using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupon
{
    /// <summary>
    /// 券通知类型
    /// </summary>
    public enum CouponNotifyType
    {
        /// <summary>
        /// 发券
        /// </summary>
        [Description("发券")]
        Send = 0,
        /// <summary>
        /// 核销
        /// </summary>
        [Description("核销")]
        Use = 1,
        /// <summary>
        /// 过期
        /// </summary>
        [Description("过期")]
        Expire = 2,
        /// <summary>
        /// 作废
        /// </summary>
        [Description("作废")]
        Invalid = 3,
        /// <summary>
        /// 撤销核销
        /// </summary>
        [Description("撤销核销")]
        CancelUse = 3,
    }
}
