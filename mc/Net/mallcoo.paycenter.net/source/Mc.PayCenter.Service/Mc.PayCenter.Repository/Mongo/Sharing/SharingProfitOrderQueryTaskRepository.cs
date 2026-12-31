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
    /// 分账结果查询任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitOrderQueryTaskRepository))]
    public class SharingProfitOrderQueryTaskRepository : PayCenterBaseRepository<SharingProfitOrderQueryTask, string>, ISharingProfitOrderQueryTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingProfitOrderQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingProfitOrderQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingProfitOrderQueryTask.Locked), false),
                Filter.Lte(nameof(SharingProfitOrderQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingProfitOrderQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingProfitOrderQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingProfitOrderQueryTask.LockedTime), lockTime).Set(nameof(SharingProfitOrderQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
