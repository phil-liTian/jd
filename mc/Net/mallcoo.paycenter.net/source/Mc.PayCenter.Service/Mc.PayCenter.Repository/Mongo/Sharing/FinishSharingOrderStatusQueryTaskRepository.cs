using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository.Mongo.Sharing;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Sharing
{
    [DependencyIoc(typeof(IFinishSharingOrderStatusQueryTaskRepository))]
    public class FinishSharingOrderStatusQueryTaskRepository : PayCenterBaseRepository<FinishSharingOrderStatusQueryTask, string>, IFinishSharingOrderStatusQueryTaskRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<FinishSharingOrderStatusQueryTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FinishSharingOrderStatusQueryTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(FinishSharingOrderStatusQueryTask.Locked), false),
                Filter.Lte(nameof(FinishSharingOrderStatusQueryTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(FinishSharingOrderStatusQueryTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(FinishSharingOrderStatusQueryTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(FinishSharingOrderStatusQueryTask.LockedTime), lockTime).
                Set(nameof(FinishSharingOrderStatusQueryTask.Locked), true).
                Set(nameof(FinishSharingOrderStatusQueryTask.NextExeTime), lockTime);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
