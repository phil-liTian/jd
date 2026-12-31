using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账完结处理任务仓储
    /// </summary>
    [DependencyIoc(typeof(IFinishSharingHandleTaskRepository))]
    public class FinishSharingHandleTaskRepository : PayCenterBaseRepository<FinishSharingHandleTask, string>, IFinishSharingHandleTaskRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FinishSharingHandleTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FinishSharingHandleTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FinishSharingHandleTask.Locked), false),
                Filter.Lte(nameof(FinishSharingHandleTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FinishSharingHandleTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FinishSharingHandleTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FinishSharingHandleTask.LockedTime), lockTime).Set(nameof(FinishSharingHandleTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
