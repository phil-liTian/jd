using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IUserRefundMessageTaskRepository : IMongoRepository<UserRefundMessageTaskModel, String>
    {
         Task<List<UserRefundMessageTaskModel>> GetWaitingTask(int pageSize, string lastId);
        Task<UserRefundMessageTaskModel> GetOneJob(int timeOfLock);
    }
}
