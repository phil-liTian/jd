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
    [DependencyIoc(typeof(ISubsidyCombineOrderTaskRepository))]
    public class SubsidyCombineOrderTaskRepository : PayCenterBaseRepository<SubsidyCombineOrderTask, string>, ISubsidyCombineOrderTaskRepository
    {

        public Task<SubsidyCombineOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubsidyCombineOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubsidyCombineOrderTask.Locked), false),
                Filter.Lte(nameof(SubsidyCombineOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubsidyCombineOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubsidyCombineOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubsidyCombineOrderTask.LockedTime), lockTime).
                Set(nameof(SubsidyCombineOrderTask.Locked), true)
                .Set(nameof(SubsidyCombineOrderTask.NextExeTime), lockTime)
                .Inc(nameof(SubsidyCombineOrderTask.RetryCount), 1);
            var sort = Sort.Ascending(l => l.LockedTime);
            return FindOneAndUpdateAsync(filter, update, sort: sort);
        }
    }
}
