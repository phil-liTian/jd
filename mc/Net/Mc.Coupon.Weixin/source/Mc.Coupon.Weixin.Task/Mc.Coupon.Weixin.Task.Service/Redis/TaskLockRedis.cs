using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.Redis
{
    /// <summary>
    /// 任务锁定
    /// </summary>
    public class TaskLockRedis : CouponBaseRedis
    {
        #region GetInstance

        private static Lazy<TaskLockRedis> _lazy = new Lazy<TaskLockRedis>(() => { return new TaskLockRedis(); });
        public static TaskLockRedis GetInstance => _lazy.Value;
        private TaskLockRedis() { }
        #endregion

        /// <summary>
        /// 锁定Key模板
        /// </summary>
        private const string LOCK_KEY_FROMAT = "CouponWx_Task_{0}";

        /// <summary>
        /// 锁固定值
        /// </summary>
        private const string LOCK_FIXED_VALUE = "1";

        /// <summary>
        /// 获取锁
        /// </summary>
        /// <param name="name">锁名称</param>
        /// <param name="seconds">锁自动过期时间</param>
        /// <returns></returns>
        private async Task<bool> LockTake(string name, int seconds)
        {
            return await Database.LockTakeAsync(GetLockKey(name), LOCK_FIXED_VALUE, new TimeSpan(0, 0, seconds));
        }

        /// <summary>
        /// 释放锁
        /// </summary>
        /// <param name="name">锁名称</param>
        /// <returns></returns>
        private async Task<bool> LockRelease(string name)
        {
            return await Database.LockReleaseAsync(GetLockKey(name), LOCK_FIXED_VALUE);
        }

        /// <summary>
        /// 获取锁键
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private string GetLockKey(string name)
        {
            return string.Format(LOCK_KEY_FROMAT, name);
        }


        /// <summary>
        /// 任务 加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task JobLock(string name, int seconds, Func<System.Threading.Tasks.Task> job)
        {
            bool isLocked = await LockTake(name, seconds);
            if (!isLocked)
            {
                Loger.GetInstance.LogInfo("任务 已被锁定，本次无法执行");
                return;
            }

            try
            {
                await job();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("任务执行报错，错误信息：" + ex.ToString());
            }

            await LockRelease(name);
        }
    }
}
