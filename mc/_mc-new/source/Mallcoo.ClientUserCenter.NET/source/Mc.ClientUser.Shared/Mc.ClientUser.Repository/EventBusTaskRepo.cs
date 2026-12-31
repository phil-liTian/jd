using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class EventBusTaskRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<EventBusTask, long>
    {
        public async Task<List<EventBusTask>> GetListAsync(int limit = 1000)
        {
            // TODO: 增加异步任务状态筛选
            var filterList = new List<FilterDefinition<EventBusTask>>();
            filterList.Add(Filter.Eq(t => t.ProcessState, Enum.ProcessState.NotProcess));
            filterList.Add(Filter.Ne(t => t.IsLocked, true));
            filterList.Add(Filter.Lt(t => t.CreateTime, DateTime.Now.AddSeconds(-2)));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(t => t.CreateTime),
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

        public async Task<EventBusTask> DequeueAsync(long id)
        {
            return await FindOneAndUpdateAsync(x => x.ID == id && (x.ProcessState == Enum.ProcessState.NotProcess ||x.ProcessState==Enum.ProcessState.Fail), Update
                .Set(x => x.ProcessState, Enum.ProcessState.Processing)
                .Inc(x => x.RunNumber,1)
                .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueFailedAsync(long id, string message)
        {
            await FindOneAndUpdateAsync(t => t.ID == id, Update
                        //.Inc(t => t.RunNumber, 1)
                        .Set(t => t.ErrMessage, message)
                        .Set(t => t.ProcessState, Enum.ProcessState.Fail)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }

        public async Task UnDequeueAsync(long id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id && t.ProcessState == Enum.ProcessState.Processing, Update
                        .Set(t => t.ProcessState, Enum.ProcessState.NotProcess)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }
    }
}
