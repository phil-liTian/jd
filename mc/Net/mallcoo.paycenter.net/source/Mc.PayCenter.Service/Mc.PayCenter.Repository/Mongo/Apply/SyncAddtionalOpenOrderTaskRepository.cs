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

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 同步增开工单任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISyncAddtionalOpenOrderTaskRepository))]
    public class SyncAddtionalOpenOrderTaskRepository : PayCenterBaseRepository<SyncAddtionalOpenOrderTask, long>, ISyncAddtionalOpenOrderTaskRepository
    {
        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        public async Task<List<SyncAddtionalOpenOrderTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(SyncAddtionalOpenOrderTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(SyncAddtionalOpenOrderTask.ID), lastId));
            var sort = Sort.Ascending(nameof(SyncAddtionalOpenOrderTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SyncAddtionalOpenOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SyncAddtionalOpenOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SyncAddtionalOpenOrderTask.Locked), false),
                Filter.Lte(nameof(SyncAddtionalOpenOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SyncAddtionalOpenOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SyncAddtionalOpenOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SyncAddtionalOpenOrderTask.LockedTime), lockTime).Set(nameof(SyncAddtionalOpenOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
