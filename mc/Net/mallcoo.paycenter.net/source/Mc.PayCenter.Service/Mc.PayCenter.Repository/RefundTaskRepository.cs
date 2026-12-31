using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IRefundTaskRepository))]
    public class RefundTaskRepository : PayCenterBaseRepository<RefundTask, String>, IRefundTaskRepository
    {
        public async Task<List<RefundTask>> GetWattingTask(int pageSize, string lastId)
        {
            FilterDefinition<RefundTask> filter = Filter.Lt(nameof(RefundTask.NextExeTime), DateTime.Now); 
            if (!string.IsNullOrEmpty(lastId))
                filter =Filter.And(filter,Filter.Gt(nameof(RefundTask.ID), lastId));
            filter=Filter.And(filter, Filter.Gt(nameof(RefundTask.NextExeTime), DateTime.Now.AddHours(-1))); 
            var sort = Sort.Ascending(nameof(RefundTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<RefundTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(RefundTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(RefundTask.Locked), false),
                Filter.Lte(nameof(RefundTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(RefundTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(RefundTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(RefundTask.LockedTime), lockTime).Set(nameof(RefundTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
