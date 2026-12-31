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
    /// 分账回退任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitReturnTaskRepository))]
    public class SharingProfitReturnTaskRepository : PayCenterBaseRepository<SharingProfitReturnTask, string>, ISharingProfitReturnTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingProfitReturnTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingProfitReturnTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingProfitReturnTask.Locked), false),
                Filter.Lte(nameof(SharingProfitReturnTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingProfitReturnTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingProfitReturnTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingProfitReturnTask.LockedTime), lockTime).Set(nameof(SharingProfitReturnTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
