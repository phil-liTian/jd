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
    /// 支付完成处理任务仓储
    /// </summary>
    [DependencyIoc(typeof(IPayCompletedHandleTaskRepository))]
    public class PayCompletedHandleTaskRepository : PayCenterBaseRepository<PayCompletedHandleTask, String>, IPayCompletedHandleTaskRepository
    {

        public async Task<List<PayCompletedHandleTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(PayCompletedHandleTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(PayCompletedHandleTask.ID), lastId));
            var sort = Sort.Ascending(nameof(PayCompletedHandleTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<PayCompletedHandleTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(PayCompletedHandleTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(PayCompletedHandleTask.Locked), false),
                Filter.Lte(nameof(PayCompletedHandleTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(PayCompletedHandleTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(PayCompletedHandleTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(PayCompletedHandleTask.LockedTime), lockTime)
                    .Set(nameof(PayCompletedHandleTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
