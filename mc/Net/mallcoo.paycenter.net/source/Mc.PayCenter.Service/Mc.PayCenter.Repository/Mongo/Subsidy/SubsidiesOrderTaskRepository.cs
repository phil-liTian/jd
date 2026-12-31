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
    [DependencyIoc(typeof(ISubsidyOrderTaskRepository))]
    public class SubsidiesOrderTaskRepository : PayCenterBaseRepository<SubsidyOrderTask, string>, ISubsidyOrderTaskRepository
    {
        public Task AddSubSidyOrders(List<SubsidyOrderTask> orderExtends)
        {
            throw new NotImplementedException();
        }

        public Task AddSubSidyOrders(List<PayOrderExtend> orderExtends)
        {
            throw new NotImplementedException();
        }

        public Task<SubsidyOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubsidyOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubsidyOrderTask.Locked), false),
                Filter.Lte(nameof(SubsidyOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubsidyOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubsidyOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubsidyOrderTask.LockedTime), lockTime).
                Set(nameof(SubsidyOrderTask.Locked), true)
                .Set(nameof(SubsidyOrderTask.NextExeTime), lockTime)
                .Inc(nameof(SubsidyOrderTask.RetryCount), 1);
            var sort = Sort.Ascending(nameof(SubsidyReturnTempOrderTask.LockedTime));
            return FindOneAndUpdateAsync(filter, update, sort: sort);
        }
    }
}
