using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class TaskFailedHistoryRepo : ClientUserConsumeBaseRepository_Mongo<TaskFailedHistory, long>
    {
        public async Task CreateBatchAsync(IEnumerable<TaskFailedHistory> models)
        {
            await InsertBatchAsync(models, WriteConcern.Acknowledged);
        }
    }
}