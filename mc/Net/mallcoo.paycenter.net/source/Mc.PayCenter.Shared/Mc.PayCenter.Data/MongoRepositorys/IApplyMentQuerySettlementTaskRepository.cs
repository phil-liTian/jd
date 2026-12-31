using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IApplyMentQuerySettlementTaskRepository : IMongoRepository<ApplyMentQuerySettlementTask, long>
    {

        Task<List<ApplyMentQuerySettlementTask>> GetWaittingTask(int pageSize, string lastId);
        Task<ApplyMentQuerySettlementTask> GetOneTask(int timeOfLock);
    }
}
