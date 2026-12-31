using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Service.Redis
{
    /// <summary>
    /// 订单redis缓存
    /// </summary>
    public class OrderAsync_Redis : MemberProBase_Redis
    {
        #region 锁定/解锁指定用户 提交订单操作
        /// <summary>
        /// 锁定/解锁 提交订单功能 主键模板
        /// </summary>
        private readonly string lockedKeyForamt = "MP_OS_{0}";
        /// <summary>
        /// 锁定/解锁 提交订单功能 值
        /// </summary>
        private readonly int lockeValue = 1;

        /// <summary>
        /// 锁定用户提交订单的操作
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <returns></returns>
        public async Task<bool> LockeTake(long uid)
        {
            string key = string.Format(lockedKeyForamt, uid);
            TimeSpan expiry = new TimeSpan(0, 0, 30);
            return await base.Database.LockTakeAsync(key, lockeValue, expiry);
        }

        /// <summary>
        /// 解锁用户提交订单的操作
        /// </summary>
        /// <param name="uid">UID</param>
        /// <returns></returns>
        public async Task<bool> LockRelease(long uid)
        {
            string key = string.Format(lockedKeyForamt, uid);
            return await base.Database.LockReleaseAsync(key, lockeValue);
        }
        #endregion
    }
}
