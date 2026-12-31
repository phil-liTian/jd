using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ISharingOrderTaskRepository))]
    public class SharingOrderTaskRepository : PayCenterBaseRepository<SharingOrderTask, String>, ISharingOrderTaskRepository
    {

        public Task<SharingOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingOrderTask.Locked), false),
                Filter.Lte(nameof(SharingOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingOrderTask.LockedTime), lockTime).Set(nameof(SharingOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
