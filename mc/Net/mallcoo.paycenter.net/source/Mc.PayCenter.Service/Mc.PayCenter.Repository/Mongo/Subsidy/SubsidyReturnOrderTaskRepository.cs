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
    [DependencyIoc(typeof(ISubsidyReturnOrderTaskRepository))]
    public class SubsidyReturnOrderTaskRepository : PayCenterBaseRepository<SubsidyReturnOrderTask, string>, ISubsidyReturnOrderTaskRepository
    {
        public Task<SubsidyReturnOrderTask> GetOneTask(int secons)
        {
            {
                var now = DateTime.Now;
                var lockTime = now.AddSeconds(secons);
                var filter = Filter.Lte(nameof(SubsidyReturnOrderTask.NextExeTime), DateTime.Now);
                filter = Filter.And(filter, Filter.Or(
                    Filter.Eq(nameof(SubsidyReturnOrderTask.Locked), false),
                    Filter.Lte(nameof(SubsidyReturnOrderTask.LockedTime), now),
                    Filter.Eq<bool?>(nameof(SubsidyReturnOrderTask.Locked), null),
                    Filter.Eq<DateTime?>(nameof(SubsidyReturnOrderTask.LockedTime), null)
                    ));
                var update = Update.Set(nameof(SubsidyReturnOrderTask.LockedTime), lockTime)
                    .Set(nameof(SubsidyReturnOrderTask.Locked), true)
                    .Inc(nameof(SubsidyReturnOrderTask.RetryCount), 1)
                    .Set(nameof(SubsidyReturnOrderTask.NextExeTime), lockTime);
                var sort = Sort.Ascending(nameof(SubsidyReturnOrderTask.LockedTime));
                return FindOneAndUpdateAsync(filter, update, sort: sort);
            }
        }
    }
}
