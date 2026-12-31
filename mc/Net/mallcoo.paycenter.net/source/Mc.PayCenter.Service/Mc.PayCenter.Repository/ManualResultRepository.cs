using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IManualResultRepository))]
    public class ManualResultRepository: PayCenterBaseRepository<ManualResult,long>,IManualResultRepository
    {
        public async Task<List<ManualResult>> GetResultsByTaskId(int pageSize, long lastId, long taskId)
        {
            var filter = Filter.Eq(nameof(ManualResult.TaskId), taskId);
            filter = Filter.And(filter, Filter.Gt(nameof(ManualResult.ID), lastId));
            var sort = Sort.Ascending(nameof(ManualResult.ID));
            return await GetListAsync(filter, null, sort, pageSize);
        }
    }
}
