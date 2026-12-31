using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单日志-状态(已废弃)
    /// </summary>
    public enum GiftOrderLogStatus
    {
        /// <summary>
        /// 创建订单
        /// </summary>
        Create,
        #region 积分
        /// <summary>
        /// 扣积分成功
        /// </summary>
        ReduceSuccess,

        /// <summary>
        /// 扣积分失败
        /// </summary>
        ReduceFail,

        /// <summary>
        /// 扣积分超时
        /// </summary>
        ReduceTimeout,

        /// <summary>
        /// 退还积分成功
        /// </summary>
        ReturnFeeSuccess,

        /// <summary>
        /// 退还积分失败
        /// </summary>
        ReturnFeeFail,
        #endregion
        #region 发券
        /// <summary>
        /// 发券成功
        /// </summary>
        SendCouponSuccess,

        /// <summary>
        /// 发券失败
        /// </summary>
        SendCouponFail,

        /// <summary>
        /// 发券超时
        /// </summary>
        SendCouponTimeout,

        /// <summary>
        /// 补充发券成功
        /// </summary>
        ReSendCouponSuccess,

        /// <summary>
        /// 补充发券失败
        /// </summary>
        ReSendCouponFail,
        #endregion
        #region 库存
        /// <summary>
        /// 退还库存成功
        /// </summary>
        ReturnStockSuccess,

        /// <summary>
        /// 退还库存失败
        /// </summary>
        ReturnStockFail,
        #endregion
        #region 支付

        /// <summary>
        /// 支付中
        /// </summary>
        Paying,

        /// <summary>
        /// 现金支付成功
        /// </summary>
        PaySuccess,

        /// <summary>
        /// 现金支付失败
        /// </summary>
        PayFailed,
        /// <summary>
        /// 现金支付超时
        /// </summary>
        PayTimeout,

        /// <summary>
        /// 退款
        /// </summary>
        PayRefund,
        #endregion
        #region 订单
        /// <summary>
        /// 订单过期
        /// </summary>
        Expired,

        /// <summary>
        /// 已发货
        /// </summary>
        SendOut,
        #endregion
        #region 优惠核心(资格)
        /// <summary>
        ///扣除成功
        /// </summary>
        DiscountCoreDeductSuccess,
        /// <summary>
        /// 扣除失败
        /// </summary>
        DiscountCoreDeductFail,
        /// <summary>
        /// 扣除超时
        /// </summary>
        DiscountCoreDeductTimeout,
        /// <summary>
        /// 归还成功
        /// </summary>
        DiscountCoreReturnSuccess,
        /// <summary>
        /// 归还失败
        /// </summary>
        DiscountCoreReturnFail,
        /// <summary>
        /// 归还超时
        /// </summary>
        DiscountCoreReturnTimeout,
        #endregion
        #region  客服台核销券
        /// <summary>
        /// 客服台核销券
        /// </summary>
        MPCouponUse,
        #endregion
        #region 优惠核心（价格）
        /// <summary>
        ///扣除成功
        /// </summary>
        DiscountDeductSuccess,
        /// <summary>
        /// 扣除失败
        /// </summary>
        DiscountDeductFail,
        /// <summary>
        /// 扣除超时
        /// </summary>
        DiscountDeductTimeout,
        /// <summary>
        /// 归还成功
        /// </summary>
        DiscountReturnSuccess,
        /// <summary>
        /// 归还失败
        /// </summary>
        DiscountReturnFail,
        /// <summary>
        /// 归还超时
        /// </summary>
        DiscountReturnTimeout,
        #endregion

        #region 后台调整
        /// <summary>
        /// 后台操作
        /// </summary>
        MpOperate
        #endregion
    }
}
