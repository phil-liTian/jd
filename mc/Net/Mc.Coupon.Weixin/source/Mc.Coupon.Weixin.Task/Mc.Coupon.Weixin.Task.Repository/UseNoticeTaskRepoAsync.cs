using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.Weixin.Task.Repository
{
    /// <summary>
    /// 券核销通知任务
    /// </summary>
    public class UseNoticeTaskRepoAsync : WxCouponBaseRepository_MongoAsync<UseNoticeTask, string>
    {
        #region 获取一批需要处理的任务
        /// <summary>
        /// 获取一批需要处理的任务
        /// </summary>
        /// <param name="limit">每批次获取数量</param>
        /// <param name="maxCount">任务最大执行次数</param>
        /// <returns></returns>
        public async Task<List<UseNoticeTask>> GetBatchWating(int limit, int maxCount)
        {
            //未执行成功、且未达到执行次数、且未锁定、或者锁定但超时（5分钟）
            var filter = Filter.Where(x => x.CreateTime >= DateTime.Now.AddDays(-1) && !x.IsSuccess && x.Count < maxCount
            && (!x.IsLock || (x.IsLock && x.LockTime <= DateTime.Now.AddMinutes(-5))));

            return await GetListAsync(filter, limit: limit);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Finish(UseNoticeTask task)
        {
            var filter = Filter.Where(x => x.ID == task.ID);
            var update = Update.Set(x => x.IsLock, task.IsLock)
                .Set(x => x.LockTime, task.LockTime)
                .Set(x => x.Count, task.Count)
                .Set(x => x.SuccessResults, task.SuccessResults)
                .Set(x => x.IsSuccess, task.IsSuccess)
                .Set(x => x.Response, task.Response);

            await UpdateOneAsync(filter, update);
        }
        #endregion
    }
}
