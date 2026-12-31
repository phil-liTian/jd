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
    /// 线下消费发送消息队列任务仓储
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeMQTaskRepository))]
    public class OffLineConsumeMQTaskRepository : PayCenterBaseRepository<OffLineConsumeMQTask, long>, IOffLineConsumeMQTaskRepository
    {

        public async Task<List<OffLineConsumeMQTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(OffLineConsumeMQTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(OffLineConsumeMQTask.ID), lastId));
            var sort = Sort.Ascending(nameof(OffLineConsumeMQTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<OffLineConsumeMQTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(OffLineConsumeMQTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(OffLineConsumeMQTask.Locked), false),
                Filter.Lte(nameof(OffLineConsumeMQTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(OffLineConsumeMQTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(OffLineConsumeMQTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(OffLineConsumeMQTask.LockedTime), lockTime)
                    .Set(nameof(OffLineConsumeMQTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
