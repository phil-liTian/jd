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
    [DependencyIoc(typeof(ISharingOrderReturnQueryTaskRepository))]
    public class SharingOrderReturnQueryTaskRepository : PayCenterBaseRepository<SharingOrderReturnQueryTask, String>, ISharingOrderReturnQueryTaskRepository
    {
        public Task<SharingOrderReturnQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingOrderReturnQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingOrderReturnQueryTask.Locked), false),
                Filter.Lte(nameof(SharingOrderReturnQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingOrderReturnQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingOrderReturnQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingOrderReturnQueryTask.LockedTime), lockTime).Set(nameof(SharingOrderReturnQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
