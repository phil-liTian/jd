using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayAccountConfigExtTaskRepository: IMongoRepository<PayAccountConfigExtTask, long>
    {
        Task<PayAccountConfigExtTask> GetOneJob(int timeOfLock);
    }
}
