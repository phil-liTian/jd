using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 进件状态变更通知任务仓储
    /// </summary>
    [DependencyIoc(typeof(IApplyMentStateChangeNotifyTaskRepository))]
    public class ApplyMentStateChangeNotifyTaskRepository : PayCenterBaseRepository<ApplyMentStateChangeNotifyTask, long>, IApplyMentStateChangeNotifyTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<ApplyMentStateChangeNotifyTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(ApplyMentStateChangeNotifyTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(ApplyMentStateChangeNotifyTask.Locked), false),
                Filter.Lte(nameof(ApplyMentStateChangeNotifyTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(ApplyMentStateChangeNotifyTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(ApplyMentStateChangeNotifyTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(ApplyMentStateChangeNotifyTask.LockedTime), lockTime).Set(nameof(ApplyMentStateChangeNotifyTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
