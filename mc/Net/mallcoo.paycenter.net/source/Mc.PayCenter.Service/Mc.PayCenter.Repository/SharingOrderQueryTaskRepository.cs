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
    [DependencyIoc(typeof(ISharingOrderQueryTaskRepository))]
    public class SharingOrderQueryTaskRepository : PayCenterBaseRepository<SharingOrderQueryTask, String>, ISharingOrderQueryTaskRepository
    {
        public Task<SharingOrderQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingOrderQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingOrderQueryTask.Locked), false),
                Filter.Lte(nameof(SharingOrderQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingOrderQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingOrderQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingOrderQueryTask.LockedTime), lockTime).Set(nameof(SharingOrderQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
