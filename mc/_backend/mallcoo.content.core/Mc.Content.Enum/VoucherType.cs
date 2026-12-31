using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    public enum VoucherType
    {
        //
        // 摘要:
        //     无意义的，防止某些序列化工具在序列化时报错
        None = 0,
        //
        // 摘要:
        //     代金券
        Vouchers = 1,
        //
        // 摘要:
        //     折扣券
        DiscountCoupon = 2,
        //
        // 摘要:
        //     兑换券
        ExchangeVoucher = 3,
        //
        // 摘要:
        //     优惠券
        Coupon = 4,
        //
        // 摘要:
        //     停车券
        ParkingTicket = 5,
        //
        // 摘要:
        //     团购券
        BuyCoupons = 6
    }
}
