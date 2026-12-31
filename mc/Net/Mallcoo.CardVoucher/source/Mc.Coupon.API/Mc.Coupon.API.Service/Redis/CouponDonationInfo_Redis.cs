using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Redis
{
    public class CouponDonationInfo_Redis : CardVoucherBase_Redis
    {
        #region GetInstance
        private static Lazy<CouponDonationInfo_Redis> _lazy = new Lazy<CouponDonationInfo_Redis>(() => { return new CouponDonationInfo_Redis(); });
        public static CouponDonationInfo_Redis GetInstance => _lazy.Value;
        private CouponDonationInfo_Redis() { }
        #endregion

        #region 锁定/解锁 指定用户 对指定券的创建转赠操作
        /// <summary>
        /// 主键模板（{0}：UserID，{1}：CouponID）
        /// </summary>
        private const string LOCKED_KEY_FORMAT = "Coupon_Donation_{0}_{1}";

        /// <summary>
        /// 主键过期时间
        /// </summary>
        private readonly TimeSpan expire = new TimeSpan(0, 0, 30);

        /// <summary>
        /// 锁定用户对指定券的创建转赠操作
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task<bool> LockeTake(long userID, long couponID)
        {
            return await Database.LockTakeAsync(GetLockKey(userID, couponID), userID, expire);
        }

        /// <summary>
        /// 解锁用户对指定券的创建转赠操作
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        public async Task<bool> LockRelease(long userID, long couponID)
        {
            return await Database.LockReleaseAsync(GetLockKey(userID, couponID), userID);
        }

        #region 获取锁主键
        /// <summary>
        /// 获取锁主键
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="couponID">券ID</param>
        /// <returns></returns>
        private string GetLockKey(long userID, long couponID)
        {
            return string.Format(LOCKED_KEY_FORMAT, userID, couponID);
        }
        #endregion

        #endregion
    }
}
