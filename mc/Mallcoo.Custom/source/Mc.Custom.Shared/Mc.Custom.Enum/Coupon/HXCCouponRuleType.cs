using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupon
{
    public enum HXCCouponRuleType
    {
        None = 0,
        /// <summary>
        /// 单笔
        /// </summary>
        [Description("单笔")]
        Single = 1,
        /// <summary>
        /// 单日
        /// </summary>
        [Description("单日")]
        SingleDay = 2,
        /// <summary>
        /// 活动期间
        /// </summary>
        [Description("活动期间")]
        Period = 3,

    }

    public enum HXCRefundCouponType
    {
        /// <summary>
        /// 正常退单
        /// </summary>
        [Description("正常退单")]
        Normal = 1,
        /// <summary>
        /// 异常退单
        /// </summary>
        [Description("异常退单")]
        Unusual = 2,

    }

    public enum HXCCouponRecordStatus
    {
        [Description("核销成功")]
        None = 0,
        /// <summary>
        /// 核销成功
        /// </summary>
        [Description("核销成功")]
        Success = 1,
        /// <summary>
        /// 撤销核销成功
        /// </summary>
        [Description("撤销核销成功")]
        RefundSuccess = 2,
        /// <summary>
        /// 撤销核销部分成功
        /// </summary>
        [Description("撤销核销部分成功")]
        RefundPartialSuccess= 3,
        /// <summary>
        /// 撤销核销失败
        /// </summary>
        [Description("撤销核销失败")]
        RefundFail = 4,

    }
    public enum HXCCouponRuleStatus
    {
        None = 0,
        /// <summary>
        /// 使用中
        /// </summary>
        [Description("使用中")]
        Normal = 1,
        /// <summary>
        /// 冻结
        /// </summary>
        [Description("冻结")]
        Freeze = 2,
        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 3,

    }
    public enum HXCCouponType
    {
        /// <summary>
        /// 现金券，代金券
        /// </summary>
        [Description("代金券")]
        Vouchers = 1,
        /// 
        ///  摘要:
        ///      折扣券
        [Description("折扣券")]
        DiscountCoupon = 2,
        ///
        /// 摘要:
        ///     兑换券
        [Description("兑换券")]
        ExchangeVoucher = 3,
        ///
        /// 摘要:
        ///     优惠券
        [Description("优惠券")]
        Coupon = 4,
        ///
        /// 摘要:
        ///     停车券
        [Description("停车券")]
        ParkingTicket = 5,
        ///
        /// 摘要:
        ///     团购券
        [Description("团购券")]
        BuyCoupons = 6,
        ///
        /// 摘要:
        ///     入场券
        [Description("入场券")]
        EntranceVoucher = 7

    }

}
