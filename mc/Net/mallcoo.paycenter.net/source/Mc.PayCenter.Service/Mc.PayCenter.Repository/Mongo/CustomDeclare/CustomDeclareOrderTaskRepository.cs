using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 报关单任务仓储
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareOrderTaskRepository))]
    public class CustomDeclareOrderTaskRepository : PayCenterBaseRepository<CustomDeclareOrderTask, string>, ICustomDeclareOrderTaskRepository
    {
        public Task<CustomDeclareOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(CustomDeclareOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(CustomDeclareOrderTask.Locked), false),
                Filter.Lte(nameof(CustomDeclareOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(CustomDeclareOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(CustomDeclareOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(CustomDeclareOrderTask.LockedTime), lockTime).Set(nameof(CustomDeclareOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
