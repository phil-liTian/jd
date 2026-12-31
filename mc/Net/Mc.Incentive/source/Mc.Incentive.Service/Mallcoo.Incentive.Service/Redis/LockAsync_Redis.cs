using Raven.CacheClient;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Redis
{
    public class LockAsync_Redis : IncentiveBase_Redis
    {
        #region 锁定/解锁指定用户 提交订单操作
        /// <summary>
        /// 锁定/解锁 提交订单功能 主键模板
        /// </summary>
        private readonly string lockedKeyForamt = "McMall_{0}_{1}";

        /// <summary>
        /// 锁超时时间
        /// </summary>
        private readonly TimeSpan lockeExpire = new TimeSpan(0, 0, 20);

        /// <summary>
        /// 锁定用户当前操作
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="lockType">并发锁业务类别</param>
        /// <returns></returns>
        public async Task<bool> LockeTake(long userID, LockType lockType)
        {
            string key = string.Format(lockedKeyForamt, (int)lockType, userID);
            return await base.Database.LockTakeAsync(key, userID, lockeExpire);
        }

        /// <summary>
        /// 解锁用户当前操作
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="lockType">并发锁业务类别</param>
        /// <returns></returns>
        public async Task<bool> LockRelease(long userID, LockType lockType)
        {
            string key = string.Format(lockedKeyForamt, (int)lockType, userID);
            return await base.Database.LockReleaseAsync(key, userID);
        }
        #endregion
    }

    /// <summary>
    /// 并发锁类别
    /// </summary>
    public enum LockType : int
    {
        /// <summary>
        /// 提交订单
        /// </summary>
        SubmitOrder = 1,

        /// <summary>
        /// 领取单份赠品
        /// </summary>
        SendOneGift = 2,

        /// <summary>
        /// 领取所有赠品
        /// </summary>
        SendAllGift = 3,
    }
}
