using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAppRefundNotifyTaskRepository:IMongoRepository<AppRefundNotifyTaskModel,String>
    {
        Task<List<AppRefundNotifyTaskModel>> GetWaitingTask(int pageSize, string lastId);
        Task<List<AppRefundNotifyTaskModel>> GetTaskByRefundNo(string refundNo);
        Task<AppRefundNotifyTaskModel> GetOneJob(int timeOfLock);
    }
}
