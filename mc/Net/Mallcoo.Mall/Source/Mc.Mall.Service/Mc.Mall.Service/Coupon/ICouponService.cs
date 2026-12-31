using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Coupon
{
    /// <summary>
    /// 券
    /// </summary>
    public interface ICouponService
    {
        /// <summary>
        /// 获取券详情
        /// </summary>
        /// <returns></returns>
        Task<CouponDetailViewModel> CouponDetail(long mallId,long userId,long couponId);

    }
}
