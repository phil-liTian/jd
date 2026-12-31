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
    [DependencyIoc(typeof(IOrderQueryTaskRepository))]
    public class OrderQueryTaskRepository : PayCenterBaseRepository<OrderQueryTask, String>, IOrderQueryTaskRepository
    {
        public async Task RemoveTaskByOrderNo(string orderNo)
        {
            await base.DeleteManyAsync(a => a.OrderId == orderNo);
        }

        public async Task<List<OrderQueryTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(OrderQueryTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(OrderQueryTask.ID), lastId));
            var sort = Sort.Ascending(nameof(OrderQueryTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<OrderQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(OrderQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter,Filter.Or(
                Filter.Eq(nameof(OrderQueryTask.Locked),false),
                Filter.Lte(nameof(OrderQueryTask.LockedTime),now),
                Filter.Eq<bool?>(nameof(OrderQueryTask.Locked),null),
                Filter.Eq<DateTime?>(nameof(OrderQueryTask.LockedTime),null)
                ));
            var update = Update.Set(nameof(OrderQueryTask.LockedTime), lockTime).Set(nameof(OrderQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
