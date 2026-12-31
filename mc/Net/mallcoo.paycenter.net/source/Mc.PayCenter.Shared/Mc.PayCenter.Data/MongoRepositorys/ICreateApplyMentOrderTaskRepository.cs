using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICreateApplyMentOrderTaskRepository : IMongoRepository<CreateApplyMentOrderTask, long>
    {
        Task<List<CreateApplyMentOrderTask>> GetWaittingTask(int pageSize, string lastId);
        Task<CreateApplyMentOrderTask> GetOneTask(int timeOfLock);
    }
}
