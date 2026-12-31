using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAliNoSecPayTaskRepository : IMongoRepository<AliNoSecPayTask, String>
    {
        Task<AliNoSecPayTask> GetOneJob(int timeOfLock);
    }
}
