using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Sharing
{
    /// <summary>
    /// 合单分账拆分检查任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingCombineCheckOrderTaskRepository))]
    public class SharingCombineCheckOrderTaskRepository : PayCenterBaseRepository<SharingCombineCheckOrderTask, string>, ISharingCombineCheckOrderTaskRepository
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingCombineCheckOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingCombineCheckOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingCombineCheckOrderTask.Locked), false),
                Filter.Lte(nameof(SharingCombineCheckOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingCombineCheckOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingCombineCheckOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingCombineCheckOrderTask.LockedTime), lockTime).Set(nameof(SharingCombineCheckOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
