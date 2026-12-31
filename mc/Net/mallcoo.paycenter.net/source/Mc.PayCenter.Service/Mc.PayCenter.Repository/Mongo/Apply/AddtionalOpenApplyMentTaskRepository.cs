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

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 增开进件工单任务仓储
    /// </summary>
    [DependencyIoc(typeof(IAddtionalOpenApplyMentTaskRepository))]
    public class AddtionalOpenApplyMentTaskRepository : PayCenterBaseRepository<AddtionalOpenApplyMentTask, long>, IAddtionalOpenApplyMentTaskRepository
    {
        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        public async Task<List<AddtionalOpenApplyMentTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(AddtionalOpenApplyMentTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(AddtionalOpenApplyMentTask.ID), lastId));
            var sort = Sort.Ascending(nameof(AddtionalOpenApplyMentTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<AddtionalOpenApplyMentTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(AddtionalOpenApplyMentTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(AddtionalOpenApplyMentTask.Locked), false),
                Filter.Lte(nameof(AddtionalOpenApplyMentTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(AddtionalOpenApplyMentTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(AddtionalOpenApplyMentTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(AddtionalOpenApplyMentTask.LockedTime), lockTime).Set(nameof(AddtionalOpenApplyMentTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
