using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Mono.Unix.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 合单分账拆分任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingCombineOrderTaskRepository))]
    public class SharingCombineOrderTaskRepository : PayCenterBaseRepository<SharingCombineOrderTask, string>, ISharingCombineOrderTaskRepository
    {

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SharingCombineOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SharingCombineOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SharingCombineOrderTask.Locked), false),
                Filter.Lte(nameof(SharingCombineOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SharingCombineOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SharingCombineOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SharingCombineOrderTask.LockedTime), lockTime).Set(nameof(SharingCombineOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
