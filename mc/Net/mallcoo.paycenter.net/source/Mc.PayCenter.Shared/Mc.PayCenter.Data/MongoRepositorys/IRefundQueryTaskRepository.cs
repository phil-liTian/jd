using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IRefundQueryTaskRepository:IMongoRepository<RefundQueryTask,String>
    {
        Task<List<RefundQueryTask>> GetWattingTask(int pageSize, string lastId);
        Task<RefundQueryTask> GetOneJob(int timeOfLock);
    }
}
