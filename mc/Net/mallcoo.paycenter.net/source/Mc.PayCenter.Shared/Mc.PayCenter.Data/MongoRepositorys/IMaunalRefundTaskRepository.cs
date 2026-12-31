using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IManualRefundTaskRepository : IMongoRepository<ManualRefundTask, String>
    {
        Task<List<ManualRefundTask>> GetNotifyTask();
        Task CompletedTasks(IEnumerable<string> ids);
        Task FailedTasks(IEnumerable<string> ids, string reson);
    }
}
