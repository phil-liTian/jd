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

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitOrderTaskRepository))]
    public class SharingProfitOrderTaskRepository : PayCenterBaseRepository<SharingProfitOrderTask, string>, ISharingProfitOrderTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingProfitOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingProfitOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingProfitOrderTask.Locked), false),
                Filter.Lte(nameof(SharingProfitOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingProfitOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingProfitOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingProfitOrderTask.LockedTime), lockTime).Set(nameof(SharingProfitOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
