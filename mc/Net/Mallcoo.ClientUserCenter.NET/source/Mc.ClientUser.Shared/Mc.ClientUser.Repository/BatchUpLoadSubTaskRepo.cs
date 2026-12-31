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
    /// <summary>
    /// 批量上传异步子任务Task仓储
    /// </summary>
    public class BatchUpLoadSubTaskRepo : BaseRepository.Mongo.ClientUserBaseRepository_Mongo<BatchUploadSubTask, long>
    {
        public async Task<List<BatchUploadSubTask>> GetListAsync(int limit = 10)
        {
            // TODO: 增加异步任务状态筛选
            var filterList = new List<FilterDefinition<BatchUploadSubTask>>();
            filterList.Add(Filter.Eq(t => t.ProcessState, Enum.BatchUploadProcessState.NotProcess));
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

        public async Task<BatchUploadSubTask> DequeueAsync(long id)
        {
            return await FindOneAndUpdateAsync(x => x.ID == id && x.ProcessState == Enum.BatchUploadProcessState.NotProcess, Update
                .Set(x => x.ProcessState, Enum.BatchUploadProcessState.Processing)
                .Inc(x => x.RunNumber, 1)
                .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueFailedAsync(long id, string message)
        {
            await FindOneAndUpdateAsync(t => t.ID == id, Update
                        .Inc(t => t.RunNumber, 1)
                        .Set(t => t.ErrMessage, message)
                        .Set(t => t.ProcessState, Enum.BatchUploadProcessState.Fail)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }

        public async Task UnDequeueAsync(long id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id && t.ProcessState == Enum.BatchUploadProcessState.Processing, Update
                        .Set(t => t.ProcessState, Enum.BatchUploadProcessState.NotProcess)
                        .Set(t => t.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
        }
    }
}
