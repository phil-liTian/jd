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

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IApplyMentQuerySettlementTaskRepository))]
    public class ApplyMentQuerySettlementTaskRepository : PayCenterBaseRepository<ApplyMentQuerySettlementTask, long>, IApplyMentQuerySettlementTaskRepository
    {

        public async Task<List<ApplyMentQuerySettlementTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(ApplyMentQuerySettlementTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(ApplyMentQuerySettlementTask.ID), lastId));
            var sort = Sort.Ascending(nameof(ApplyMentQuerySettlementTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }


        public Task<ApplyMentQuerySettlementTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(ApplyMentQuerySettlementTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(ApplyMentQuerySettlementTask.Locked), false),
                Filter.Lte(nameof(ApplyMentQuerySettlementTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(ApplyMentQuerySettlementTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(ApplyMentQuerySettlementTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(ApplyMentQuerySettlementTask.LockedTime), lockTime).Set(nameof(ApplyMentQuerySettlementTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
