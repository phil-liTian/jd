using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 卡券类型
    /// </summary>
    public enum VCodeType
    {
        #region 券 1~30
        /// <summary>
        /// 代金券
        /// </summary>
        [Description("代金券")]
        Vouchers = 1,

        /// <summary>
        /// 折扣券
        /// </summary>
        [Description("折扣券")]
        DiscountCoupon = 2,

        /// <summary>
        /// 兑换券
        /// </summary>
        [Description("兑换券")]
        ExchangeVoucher = 3,

        /// <summary>
        /// 优惠券
        /// </summary>
        [Description("优惠券")]
        Coupon = 4,

        /// <summary>
        /// 停车券
        /// </summary>
        [Description("停车券")]
        ParkingTicket = 5,

        /// <summary>
        /// 团购券
        /// </summary>
        [Description("团购券")]
        BuyCoupons = 6,

        /// <summary>
        /// 入场券
        /// </summary>
        [Description("入场券")]
        EntranceVoucher = 7,

        #endregion

        #region 游戏 31~40

        #endregion
    }
}
