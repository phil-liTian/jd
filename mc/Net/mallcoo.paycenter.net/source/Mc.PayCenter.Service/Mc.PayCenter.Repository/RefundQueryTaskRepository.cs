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
    [DependencyIoc(typeof(IRefundQueryTaskRepository))]
    public class RefundQueryTaskRepository : PayCenterBaseRepository<RefundQueryTask, String>, IRefundQueryTaskRepository
    {
        public async Task<List<RefundQueryTask>> GetWattingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(RefundQueryTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(RefundQueryTask.ID), lastId));
            var sort = Sort.Ascending(nameof(RefundQueryTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<RefundQueryTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(RefundQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(RefundQueryTask.Locked), false),
                Filter.Lte(nameof(RefundQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(RefundQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(RefundQueryTask.LockedTime), null)
                //Filter.Lte<long>(nameof(RefundQueryTask.ErrorCount),720)
                ));
            var update = Update.Set(nameof(RefundQueryTask.LockedTime), lockTime).Set(nameof(RefundQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
