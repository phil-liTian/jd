using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 完结分账检查任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitFinishCheckTaskRepository))]
    public class SharingProfitFinishCheckTaskRepository : PayCenterBaseRepository<SharingProfitFinishCheckTask, string>, ISharingProfitFinishCheckTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingProfitFinishCheckTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingProfitFinishCheckTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingProfitFinishCheckTask.Locked), false),
                Filter.Lte(nameof(SharingProfitFinishCheckTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingProfitFinishCheckTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingProfitFinishCheckTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingProfitFinishCheckTask.LockedTime), lockTime).Set(nameof(SharingProfitFinishCheckTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
        /// <summary>
        /// 判断是否存在任务
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<bool> ExistTaskByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SharingProfitFinishCheckTask.PayOrderId), payOrderId);
            return await base.ExistsAsync(filter);
        }
    }
}
