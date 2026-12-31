using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IUserPayMessageTaskRepository))]
    public class UserPayMessageTaskRepository : PayCenterBaseRepository<UserPayMessageTaskModel, String>, IUserPayMessageTaskRepository
    {
        public async Task<List<UserPayMessageTaskModel>> GetWaitingTask(int pageSize, string lastId)
        {
            FilterDefinition<UserPayMessageTaskModel> filter = Filter.Lt(nameof(UserPayMessageTaskModel.NextRemindTime), DateTime.Now); 
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(UserPayMessageTaskModel.ID), lastId));
            filter = Filter.And(filter,
                Filter.Gt(nameof(UserPayMessageTaskModel.NextRemindTime), DateTime.Now.AddHours(-1)));
            var sort = Sort.Ascending(nameof(UserPayMessageTaskModel.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<UserPayMessageTaskModel> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(UserPayMessageTaskModel.NextRemindTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(UserPayMessageTaskModel.Locked), false),
                Filter.Lte(nameof(UserPayMessageTaskModel.LockedTime), now),
                Filter.Eq<bool?>(nameof(UserPayMessageTaskModel.Locked), null),
                Filter.Eq<DateTime?>(nameof(UserPayMessageTaskModel.LockedTime), null)
                ));
            var update = Update.Set(nameof(UserPayMessageTaskModel.LockedTime), lockTime).Set(nameof(UserPayMessageTaskModel.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
