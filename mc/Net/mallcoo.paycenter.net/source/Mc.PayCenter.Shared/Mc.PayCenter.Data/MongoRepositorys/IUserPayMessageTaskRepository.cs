using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IUserPayMessageTaskRepository : IMongoRepository<UserPayMessageTaskModel, String>
    {
        Task<List<UserPayMessageTaskModel>> GetWaitingTask(int pageSize, string lastId);
        Task<UserPayMessageTaskModel> GetOneJob(int timeOfLock);
    }
}
