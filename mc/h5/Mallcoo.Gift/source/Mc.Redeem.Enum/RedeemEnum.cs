using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.Enum
{
    public enum RedeemEnum
    {

    }

    public enum RedeemType
    {
        /// <summary>
        /// 券
        /// </summary>
        Coupon = 1,
        /// <summary>
        /// 游戏
        /// </summary>
        Game = 2,
        /// <summary>
        /// 积分
        /// </summary>
        Bonus = 3,
        /// <summary>
        /// 跳转链接   //2020-11-24新增需求  禅道：7451
        /// </summary>
        Link = 4,
    }

    /// <summary>
    ///  卡券类型
    /// </summary>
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

    /// <summary>
    ///  卡券类型
    /// </summary>
    public enum CodeStatus
    {
        /// <summary>
        /// 未发放
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 已发放
        /// </summary>
        Used = 2,
    }

    /// <summary>
    ///  兑换码兑换状态
    /// </summary>
    public enum RedeemStatus
    {
        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,
        /// <summary>
        /// 失败
        /// </summary>
        Fail = -1,
    }

    public enum ExportCodeStatus
    {
        /// <summary>
        ///  未生成
        /// </summary>
        NotGenerat = 0,

        /// <summary>
        /// 未导出
        /// </summary>
        NotExport = 1,

        /// <summary>
        /// 已导出
        /// </summary>
        Exported = 2,
    }

}
