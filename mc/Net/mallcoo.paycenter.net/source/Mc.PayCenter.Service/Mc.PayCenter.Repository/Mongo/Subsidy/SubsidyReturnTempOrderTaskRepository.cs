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
    [DependencyIoc(typeof(ISubsidyReturnTempOrderTaskRepository))]
    public class SubsidyReturnTempOrderTaskRepository : PayCenterBaseRepository<SubsidyReturnTempOrderTask, string>, ISubsidyReturnTempOrderTaskRepository
    {
        public Task<SubsidyReturnTempOrderTask> GetOneTask(int secons)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(secons);
            var filter = Filter.Lte(nameof(SubsidyReturnTempOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubsidyReturnTempOrderTask.Locked), false),
                Filter.Lte(nameof(SubsidyReturnTempOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubsidyReturnTempOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubsidyReturnTempOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubsidyReturnTempOrderTask.LockedTime), lockTime).
                Set(nameof(SubsidyReturnTempOrderTask.Locked), true)
                .Inc(nameof(SubsidyReturnTempOrderTask.RetryCount), 1);
            var sort = Sort.Ascending(nameof(SubsidyReturnTempOrderTask.LockedTime));
            return FindOneAndUpdateAsync(filter, update, sort: sort);
        }
    }
}
