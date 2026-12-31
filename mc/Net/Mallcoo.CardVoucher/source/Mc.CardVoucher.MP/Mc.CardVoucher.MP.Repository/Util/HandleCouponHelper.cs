using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券表处理帮助类
    /// </summary>
    public static class HandleCouponHelper
    {
        #region 券表通用的使用状态处理
        /// <summary>
        /// 券表通用的使用状态处理【单条】
        /// </summary>
        /// <param name="coupon"></param>
        /// <returns></returns>
        internal static CardVoucherInfo HandleCoupon(CardVoucherInfo coupon)
        {
            if (coupon == null)
            {
                return coupon;
            }

            coupon.UseState = CouponBusiness.GetExpireState(coupon.UseState, coupon.OverdueTime);
            return coupon;
        }

        /// <summary>
        /// 券表通用的使用状态处理【多条】
        /// </summary>
        /// <param name="couponList">券实体集合</param>
        /// <returns></returns>
        internal static List<CardVoucherInfo> HandleCouponList(List<CardVoucherInfo> couponList)
        {
            if (couponList == null || couponList.Count == 0)
            {
                return couponList;
            }

            foreach (var coupon in couponList)
            {
                coupon.UseState = CouponBusiness.GetExpireState(coupon.UseState, coupon.OverdueTime);
            }

            return couponList;
        }
        #endregion
    }
}
