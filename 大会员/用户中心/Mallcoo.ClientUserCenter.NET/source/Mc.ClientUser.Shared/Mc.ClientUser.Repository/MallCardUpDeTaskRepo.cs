using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class MallCardUpDeTaskRepo : ClientUserConsumeBaseRepository_Mongo<MallCardUpDeTask, long>
    {
        public async Task<List<MallCardUpDeTask>> GetList()
        {
            List<FilterDefinition<MallCardUpDeTask>> filterList = new List<FilterDefinition<MallCardUpDeTask>>();
            //filterList.Add(Filter.Gt(t => t.ID, 0));
            //filterList.Add(Filter.Eq(t => t.UpDeTaskType, Enum.UpDeTaskType.Recalculate));
            filterList.Add(Filter.Eq(t => t.Status, Mc.Mall.Enum.Status.Normal));
            filterList.Add(Filter.Eq(t => t.SyncState, Mc.ClientUser.Enum.SyncState.Processing));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.CreateTime).Descending(t => t.UpDeTaskType), readPreference: ReadPreference.PrimaryPreferred, limit: 1000, skip: 0);
            return list;
        }

        public async Task<List<MallCardUpDeTask>> GetListAsync(int limit = 1000)
        {
            // TODO: 增加异步任务状态筛选
            var filterList = new List<FilterDefinition<MallCardUpDeTask>>();
            filterList.Add(Filter.Eq(t => t.Status, Mall.Enum.Status.Normal));
            filterList.Add(Filter.Eq(t => t.SyncState, SyncState.Processing));
            filterList.Add(Filter.Ne(t => t.IsLocked, true));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.CreateTime).Descending(t => t.UpDeTaskType),
                readPreference: ReadPreference.PrimaryPreferred,
                limit: limit, skip: 0);
            return list;
        }

        public async Task EnqueueFailAsync(List<long> ids) => await EnqueueAsync(ids, false);

        public async Task EnqueueSuccessAsync(List<long> ids) => await EnqueueAsync(ids, true);

        private async Task EnqueueAsync(List<long> ids, bool isLocked)
        {
            // TODO: 增加异步任务状态变更
            await UpdateManyAsync(x => ids.Contains(x.ID), Update
                    .Set(x => x.IsLocked, isLocked)
                    .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task<MallCardUpDeTask> DequeueAsync(long id)
        {
            return await FindOneAndUpdateAsync(x => x.ID == id && x.IsDequeued != true, Update
                    .Inc(t => t.RunNumber, 1)
                    .Set(x => x.IsDequeued, true)
                    .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueSuccessAsync(long id)
            => await DeleteOneAsync(t => t.ID == id && t.IsDequeued, writeConcern: WriteConcern.Acknowledged);

        public async Task DequeueFailedAsync(long id, string message)
        {
            await FindOneAndUpdateAsync(t => t.ID == id, Update
                    .Set(t => t.IsDequeued, false)
                    .Set(t => t.ErrMessage, message)
                    .Set(t => t.SyncState, SyncState.Fail)
                    .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task UnDequeueAsync(long id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id && t.IsDequeued, Update
                    .Set(t => t.IsDequeued, false)
                    .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }
    }
}