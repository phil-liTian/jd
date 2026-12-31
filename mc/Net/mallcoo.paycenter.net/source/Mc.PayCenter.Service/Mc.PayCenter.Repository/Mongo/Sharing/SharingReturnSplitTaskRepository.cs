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

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账退回拆分任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingReturnSplitTaskRepository))]
    public class SharingReturnSplitTaskRepository : PayCenterBaseRepository<SharingReturnSplitTask, string>, ISharingReturnSplitTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingReturnSplitTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingReturnSplitTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingReturnSplitTask.Locked), false),
                Filter.Lte(nameof(SharingReturnSplitTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingReturnSplitTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingReturnSplitTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingReturnSplitTask.LockedTime), lockTime).Set(nameof(SharingReturnSplitTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
