using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Subsidy
{
    [DependencyIoc(typeof(ISubsidyOrderQueryTaskRepository))]
    public class SubsidyOrderQueryTaskRepository : PayCenterBaseRepository<SubsidyOrderQueryTask, string>, ISubsidyOrderQueryTaskRepository
    {
        public Task<SubsidyOrderQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubsidyOrderQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubsidyOrderQueryTask.Locked), false),
                Filter.Lte(nameof(SubsidyOrderQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubsidyOrderQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubsidyOrderQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubsidyOrderQueryTask.LockedTime), lockTime).
                Set(nameof(SubsidyOrderQueryTask.Locked), true)
                .Set(nameof(SubsidyOrderQueryTask.NextExeTime), lockTime)
                .Inc(nameof(SubsidyOrderQueryTask.RetryCount), 1);
            var sort = Sort.Ascending(nameof(SubsidyOrderQueryTask.LockedTime));
            return FindOneAndUpdateAsync(filter, update, sort: sort);
        }
    }
}
