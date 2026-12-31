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

namespace Mc.PayCenter.Repository.Mongo.Sharing
{
    [DependencyIoc(typeof(IFinishSharingOrderTaskRepository))]
    public class FinishSharingOrderTaskRepository : PayCenterBaseRepository<FinishSharingOrderTask, string>, IFinishSharingOrderTaskRepository
    {
        /// <summary>
        /// 新增完结查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task Add(FinishSharingOrderTask task)
        {
            await this.InsertAsync(task);
        }

        /// <summary>
        /// 获取单条数据
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        public async Task<FinishSharingOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(FinishSharingOrderTask.NextExeTime), DateTime.Now);

            filter = Filter.And(filter, Filter.Or(
               Filter.Eq(nameof(FinishSharingOrderTask.Locked), false),
               Filter.Lte(nameof(FinishSharingOrderTask.LockedTime), now),
               Filter.Eq<bool?>(nameof(FinishSharingOrderTask.Locked), null),
               Filter.Eq<DateTime?>(nameof(FinishSharingOrderTask.LockedTime), null)
               ));
            var update = Update.Set(nameof(FinishSharingOrderTask.LockedTime), lockTime)
                .Set(nameof(FinishSharingOrderTask.NextExeTime), lockTime)
                .Set(nameof(FinishSharingOrderTask.Locked), true);
            var sort = Sort.Ascending(nameof(FinishSharingOrderTask.LockedTime));
            return await FindOneAndUpdateAsync(filter, update, false, sort);
        }
    }
}
