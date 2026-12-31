using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IRefundTaskRepository:IMongoRepository<RefundTask,String>
    {
        Task<List<RefundTask>> GetWattingTask(int pageSize, string lastId);
        Task<RefundTask> GetOneJob(int timeOfLock);
    }
}
