using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    /// <summary>
    /// 券过期后通知相关业务系统任务 - 异步仓储
    /// </summary>
    public class CouponExpiredNoticeTaskRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponExpiredNoticeTask, string>
    {
        /// <summary>
        /// 分批次获取待处理的任务
        /// </summary>
        /// <param name="executeCount">最多重试次数</param>
        /// <param name="limit">每批次获取的任务数</param>
        /// <returns></returns>
        public async Task<List<CouponExpiredNoticeTask>> GetWait(int executeCount, int limit)
        {
            var nowTime = DateTime.Now;
            //任务重试间隔
            var retryMinutes = 5;
            var filter = Filter.Where(x => !x.IsProcess && x.ExecuteCount < executeCount && x.UpdateTime <= nowTime.AddMinutes(-retryMinutes));
            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 批量新增待处理的任务
        /// </summary>
        /// <param name="list">待处理的任务实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponExpiredNoticeTask> list)
        {
            await InsertBatchAsync(list);
        }

        /// <summary>
        /// 完成指定任务
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <returns></returns>
        public async Task FinishTask(CouponExpiredNoticeTask task)
        {
            var filter = Filter.Where(x => x.ID == task.ID);
            var update = Update.Set(x => x.ExecuteCount, task.ExecuteCount)
                .Set(x => x.IsProcess, task.IsProcess)
                .Set(x => x.RequestResult, task.RequestResult)
                .Set(x => x.Request, task.Request)
                .Set(x => x.Response, task.Response)
                .Set(x => x.UpdateTime, task.UpdateTime);
            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 删除指定的一条任务（通常在任务执行完成且不会再次执行时）
        /// </summary>
        /// <param name="taskID"></param>
        /// <returns></returns>
        public async Task DeleteTask(string taskID)
        {
            await DeleteOneAsync(x => x.ID == taskID);
        }
    }
}
