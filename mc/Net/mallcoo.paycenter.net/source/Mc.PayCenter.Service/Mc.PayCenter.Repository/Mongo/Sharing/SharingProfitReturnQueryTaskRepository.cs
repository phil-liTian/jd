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
    /// 分账回退查询任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitReturnQueryTaskRepository))]
    public class SharingProfitReturnQueryTaskRepository : PayCenterBaseRepository<SharingProfitReturnQueryTask, string>, ISharingProfitReturnQueryTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingProfitReturnQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingProfitReturnQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingProfitReturnQueryTask.Locked), false),
                Filter.Lte(nameof(SharingProfitReturnQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingProfitReturnQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingProfitReturnQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingProfitReturnQueryTask.LockedTime), lockTime).Set(nameof(SharingProfitReturnQueryTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
