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
    /// 支付完成发送消息队列任务仓储
    /// </summary>
    [DependencyIoc(typeof(IPayCompletedMQTaskRepository))]
    public class PayCompletedMQTaskRepository : PayCenterBaseRepository<PayCompletedMQTask, String>, IPayCompletedMQTaskRepository
    {
        public async Task<List<PayCompletedMQTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(PayCompletedMQTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(PayCompletedMQTask.ID), lastId));
            var sort = Sort.Ascending(nameof(PayCompletedMQTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<PayCompletedMQTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(PayCompletedMQTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(PayCompletedMQTask.Locked), false),
                Filter.Lte(nameof(PayCompletedMQTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(PayCompletedMQTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(PayCompletedMQTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(PayCompletedMQTask.LockedTime), lockTime)
                    .Set(nameof(PayCompletedMQTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
