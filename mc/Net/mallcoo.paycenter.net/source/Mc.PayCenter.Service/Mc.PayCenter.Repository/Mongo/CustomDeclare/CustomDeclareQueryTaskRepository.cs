using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{

    /// <summary>
    /// 报关查询任务仓储
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareQueryTaskRepository))]
    public class CustomDeclareQueryTaskRepository : PayCenterBaseRepository<CustomDeclareQueryTask, string>, ICustomDeclareQueryTaskRepository
    {
        public Task<CustomDeclareQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(CustomDeclareQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(CustomDeclareQueryTask.Locked), false),
                Filter.Lte(nameof(CustomDeclareQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(CustomDeclareQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(CustomDeclareQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(CustomDeclareQueryTask.LockedTime), lockTime).Set(nameof(CustomDeclareQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
