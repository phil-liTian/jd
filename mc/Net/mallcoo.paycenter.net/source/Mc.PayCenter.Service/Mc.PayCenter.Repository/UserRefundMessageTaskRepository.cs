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
    [DependencyIoc(typeof(IUserRefundMessageTaskRepository))]
    public class UserRefundMessageTaskRepository : PayCenterBaseRepository<UserRefundMessageTaskModel, String>, IUserRefundMessageTaskRepository
    {
        public async Task<List<UserRefundMessageTaskModel>> GetWaitingTask(int pageSize, string lastId)
        {
            FilterDefinition<UserRefundMessageTaskModel> filter = Filter.Lt(nameof(UserRefundMessageTaskModel.NextRemindTime), DateTime.Now); 
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(UserRefundMessageTaskModel.ID), lastId));
            filter = Filter.And(filter,
                Filter.Gt(nameof(UserRefundMessageTaskModel.NextRemindTime), DateTime.Now.AddHours(-1)));
            var sort = Sort.Ascending(nameof(UserRefundMessageTaskModel.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }

        public Task<UserRefundMessageTaskModel> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(UserRefundMessageTaskModel.NextRemindTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(UserRefundMessageTaskModel.Locked), false),
                Filter.Lte(nameof(UserRefundMessageTaskModel.LockedTime), now),
                Filter.Eq<bool?>(nameof(UserRefundMessageTaskModel.Locked), null),
                Filter.Eq<DateTime?>(nameof(UserRefundMessageTaskModel.LockedTime), null)
                ));
            var update = Update.Set(nameof(UserRefundMessageTaskModel.LockedTime), lockTime).Set(nameof(UserRefundMessageTaskModel.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
