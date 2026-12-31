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
    [DependencyIoc(typeof(ISharingOrderReturnTaskRepository))]
    public class SharingOrderReturnTaskRepository : PayCenterBaseRepository<SharingOrderReturnTask, String>, ISharingOrderReturnTaskRepository
    {
        public Task<SharingOrderReturnTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingOrderReturnTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingOrderReturnTask.Locked), false),
                Filter.Lte(nameof(SharingOrderReturnTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingOrderReturnTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingOrderReturnTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingOrderReturnTask.LockedTime), lockTime).Set(nameof(SharingOrderReturnTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
