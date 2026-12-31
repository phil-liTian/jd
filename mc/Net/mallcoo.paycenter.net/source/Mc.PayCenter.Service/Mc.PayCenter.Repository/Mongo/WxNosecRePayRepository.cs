using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IWxNosecRePayTaskRepository))]
    public class WxNosecRePayRepository : PayCenterBaseRepository<WxNosecRePayTask, string>, IWxNosecRePayTaskRepository
    {
        public Task<WxNosecRePayTask> GetOne(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(WxNosecRePayTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(WxNosecRePayTask.Locked), false),
                Filter.Lte(nameof(WxNosecRePayTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(WxNosecRePayTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(WxNosecRePayTask.LockedTime), null)
            ));
            var update = Update.Set(nameof(WxNosecRePayTask.LockedTime), lockTime).Set(nameof(WxNosecRePayTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);

        }
    }
}
