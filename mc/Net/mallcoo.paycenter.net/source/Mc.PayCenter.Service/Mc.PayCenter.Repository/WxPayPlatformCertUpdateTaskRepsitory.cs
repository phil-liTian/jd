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
    [DependencyIoc(typeof(IWxPayPlatformCertUpdateTaskRepsitory))]
    public class WxPayPlatformCertUpdateTaskRepsitory : PayCenterBaseRepository<WxPayPlatformCertUpdateTask, long>, IWxPayPlatformCertUpdateTaskRepsitory
    {
        public Task<WxPayPlatformCertUpdateTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(WxPayPlatformCertUpdateTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(WxPayPlatformCertUpdateTask.Locked), false),
                Filter.Lte(nameof(WxPayPlatformCertUpdateTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(WxPayPlatformCertUpdateTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(WxPayPlatformCertUpdateTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(WxPayPlatformCertUpdateTask.LockedTime), lockTime).Set(nameof(WxPayPlatformCertUpdateTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
