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
    /// 查询用户授权任务仓储
    /// </summary>
    [DependencyIoc(typeof(IQueryUserAuthTaskRepository))]
    public class QueryUserAuthTaskRepository : PayCenterBaseRepository<QueryUserAuthTask, String>, IQueryUserAuthTaskRepository
    {

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task AddTask(QueryUserAuthTask task)
        {
            await this.InsertAsync(task);
        }


        public async Task<List<QueryUserAuthTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(QueryUserAuthTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(QueryUserAuthTask.ID), lastId));
            var sort = Sort.Ascending(nameof(QueryUserAuthTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<QueryUserAuthTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(QueryUserAuthTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(QueryUserAuthTask.Locked), false),
                Filter.Lte(nameof(QueryUserAuthTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(QueryUserAuthTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(QueryUserAuthTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(QueryUserAuthTask.LockedTime), lockTime).Set(nameof(QueryUserAuthTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
