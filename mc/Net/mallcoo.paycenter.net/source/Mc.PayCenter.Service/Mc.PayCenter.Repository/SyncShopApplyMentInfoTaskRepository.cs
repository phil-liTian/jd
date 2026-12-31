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

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(ISyncShopApplyMentInfoTaskRepository))]
    public class SyncShopApplyMentInfoTaskRepository : PayCenterBaseRepository<SyncShopApplyMentInfoTask, long>, ISyncShopApplyMentInfoTaskRepository
    {
        public async Task<List<SyncShopApplyMentInfoTask>> GetWaittingTask(int pageSize, string lastId)
        {
            var filter = Filter.Lt(nameof(SyncShopApplyMentInfoTask.NextExeTime), DateTime.Now);
            if (!string.IsNullOrEmpty(lastId))
                filter = Filter.And(filter, Filter.Gt(nameof(SyncShopApplyMentInfoTask.ID), lastId));
            var sort = Sort.Ascending(nameof(SyncShopApplyMentInfoTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }


        public Task<SyncShopApplyMentInfoTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(SyncShopApplyMentInfoTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(SyncShopApplyMentInfoTask.Locked), false),
                Filter.Lte(nameof(SyncShopApplyMentInfoTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(SyncShopApplyMentInfoTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(SyncShopApplyMentInfoTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(SyncShopApplyMentInfoTask.LockedTime), lockTime).Set(nameof(SyncShopApplyMentInfoTask.Locked), true);

            var result = FindOneAndUpdateAsync(filter, update);


            return result;
        }
    }
}