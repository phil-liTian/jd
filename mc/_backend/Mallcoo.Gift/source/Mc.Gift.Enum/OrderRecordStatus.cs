using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单记录状态(已废弃)
    /// </summary>
    public enum OrderRecordStatus
    {
        /// <summary>
        /// 兑换成功
        /// </summary>
        [Description("库存扣减成功，且发券成功")]
        ExchangeSuccess = 1,

        /// <summary>
        /// 兑换失败(废弃)
        /// </summary>
        [Description("兑换失败")]
        ExchangeFailed = -1,

        /// <summary>
        /// 兑换失败,积分扣减失败
        /// </summary>
        [Description("兑换失败,积分扣减失败")]
        BonusReduceFailed = -3,

        /// <summary>
        /// 兑换失败,库存扣减失败
        /// </summary>
        [Description("兑换失败,库存扣减失败")]
        StockReduceFailed = -4,

        /// <summary>
        /// 库存扣减成功，发券失败
        /// </summary>
        [Description("库存扣减成功,发券失败")]
        SendCouponFailed = -5,

        /// <summary>
        /// 库存退还成功
        /// </summary>
        [Description("库存退还成功")]
        RefundSuccess = 2,

        /// <summary>
        /// 库存退还失败
        /// </summary>
        [Description("库存退还失败")]
        RefundFailed = -2,
    }
}
