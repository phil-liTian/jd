using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAliNoSecPayTaskRepository))]
    public class AliNoSecPayTaskRepository : PayCenterBaseRepository<AliNoSecPayTask, String>, IAliNoSecPayTaskRepository
    {
        public Task<AliNoSecPayTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(AliNoSecPayTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(AliNoSecPayTask.Locked), false),
                Filter.Lte(nameof(AliNoSecPayTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(AliNoSecPayTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(AliNoSecPayTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(AliNoSecPayTask.LockedTime), lockTime).Set(nameof(ConsumeBonusTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
