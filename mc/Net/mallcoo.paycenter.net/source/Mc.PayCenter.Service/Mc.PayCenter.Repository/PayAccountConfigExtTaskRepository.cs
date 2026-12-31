using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPayAccountConfigExtTaskRepository))]
    public class PayAccountConfigExtTaskRepository : PayCenterBaseRepository<PayAccountConfigExtTask, long>,IPayAccountConfigExtTaskRepository
    {
        public Task<PayAccountConfigExtTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(PayAccountConfigExtTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(PayAccountConfigExtTask.Locked), false),
                Filter.Lte(nameof(PayAccountConfigExtTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(PayAccountConfigExtTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(PayAccountConfigExtTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(PayAccountConfigExtTask.LockedTime), lockTime).Set(nameof(PayAccountConfigExtTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
