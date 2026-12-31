using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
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
    /// 提交进件工单任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISubmitApplyMentOrderTaskRepository))]
    public class SubmitApplyMentOrderTaskRepository : PayCenterBaseRepository<SubmitApplyMentOrderTask, long>, ISubmitApplyMentOrderTaskRepository
    {
        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        public async Task<List<SubmitApplyMentOrderTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(SubmitApplyMentOrderTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(SubmitApplyMentOrderTask.ID), lastId));
            var sort = Sort.Ascending(nameof(SubmitApplyMentOrderTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SubmitApplyMentOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubmitApplyMentOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubmitApplyMentOrderTask.Locked), false),
                Filter.Lte(nameof(SubmitApplyMentOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubmitApplyMentOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubmitApplyMentOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubmitApplyMentOrderTask.LockedTime), lockTime).Set(nameof(SubmitApplyMentOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
