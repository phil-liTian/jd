using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 卡券类型
    /// </summary>
    [Description("卡券类型")]
    public enum CardVoucherType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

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
        EntranceVoucher=7,
    }
}
