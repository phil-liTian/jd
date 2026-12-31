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
    [DependencyIoc(typeof(ICreateApplyMentOrderTaskRepository))]
    public class CreateApplyMentOrderTaskRepository : PayCenterBaseRepository<CreateApplyMentOrderTask, long>, ICreateApplyMentOrderTaskRepository
    {

        public async Task<List<CreateApplyMentOrderTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(CreateApplyMentOrderTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(CreateApplyMentOrderTask.ID), lastId));
            var sort = Sort.Ascending(nameof(CreateApplyMentOrderTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }


        public Task<CreateApplyMentOrderTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(CreateApplyMentOrderTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(CreateApplyMentOrderTask.Locked), false),
                Filter.Lte(nameof(CreateApplyMentOrderTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(CreateApplyMentOrderTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(CreateApplyMentOrderTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(CreateApplyMentOrderTask.LockedTime), lockTime).Set(nameof(CreateApplyMentOrderTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
