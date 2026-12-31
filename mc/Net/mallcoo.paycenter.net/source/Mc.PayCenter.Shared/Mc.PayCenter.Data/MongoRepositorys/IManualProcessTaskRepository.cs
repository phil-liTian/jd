using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IManualProcessTaskRepository:IMongoRepository<ManualRefundProcessTask,long>
    {
        Task<List<ManualRefundProcessTask>> GetWattingTasks(int pageSize, long lastId);
    }
}
