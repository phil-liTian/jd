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
    /// 关联商户进件任务仓储
    /// </summary>
    [DependencyIoc(typeof(ISubmitRelateApplyTaskRepository))]
    public class SubmitRelateApplyTaskRepository : PayCenterBaseRepository<SubmitRelateApplyTask, long>, ISubmitRelateApplyTaskRepository
    {
        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        public async Task<List<SubmitRelateApplyTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(SubmitRelateApplyTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(SubmitRelateApplyTask.ID), lastId));
            var sort = Sort.Ascending(nameof(SubmitRelateApplyTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        public Task<SubmitRelateApplyTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SubmitRelateApplyTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SubmitRelateApplyTask.Locked), false),
                Filter.Lte(nameof(SubmitRelateApplyTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SubmitRelateApplyTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SubmitRelateApplyTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SubmitRelateApplyTask.LockedTime), lockTime).Set(nameof(SubmitRelateApplyTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
