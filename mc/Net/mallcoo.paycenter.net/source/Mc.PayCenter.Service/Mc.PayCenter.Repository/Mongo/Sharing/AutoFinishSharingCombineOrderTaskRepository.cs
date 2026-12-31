using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAutoFinishSharingCombineOrderTaskRepository))]
    public class AutoFinishSharingCombineOrderTaskRepository : PayCenterBaseRepository<AutoFinishSharingCombineOrderTask, string>, IAutoFinishSharingCombineOrderTaskRepository
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<AutoFinishSharingCombineOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(AutoFinishSharingCombineOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(AutoFinishSharingCombineOrderTask.Locked), false),
                Filter.Lte(nameof(AutoFinishSharingCombineOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(AutoFinishSharingCombineOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(AutoFinishSharingCombineOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(AutoFinishSharingCombineOrderTask.LockedTime), lockTime).Set(nameof(AutoFinishSharingCombineOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
