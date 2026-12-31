using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IManualProcessTaskRepository))]
    public class ManualProcessTaskRepository: PayCenterBaseRepository<ManualRefundProcessTask,long>,IManualProcessTaskRepository
    {
        public async Task<List<ManualRefundProcessTask>> GetWattingTasks(int pageSize, long lastId)
        {
            var filter = Filter.Gt(nameof(ManualRefundProcessTask.ID), lastId);
            filter = Filter.And(filter, Filter.Eq(nameof(ManualRefundProcessTask.State), ManualRefundState.Processing));
            var sort = Sort.Ascending(nameof(ManualRefundProcessTask.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }
    }
}
