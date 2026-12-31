using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ICmbUserSyncTaskRepository))]
    public class CmbUserSyncTaskRepository : PayCenterBaseRepository<CmbUserSyncTask, long>, ICmbUserSyncTaskRepository
    {
        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task AddTask(CmbUserSyncTask task)
        {
            await this.InsertAsync(task);
        }

        public Task<CmbUserSyncTask> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(CmbUserSyncTask.NextNotifyTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(CmbUserSyncTask.Locked), false),
                Filter.Lte(nameof(CmbUserSyncTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(CmbUserSyncTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(CmbUserSyncTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(CmbUserSyncTask.LockedTime), lockTime).Set(nameof(CmbUserSyncTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
