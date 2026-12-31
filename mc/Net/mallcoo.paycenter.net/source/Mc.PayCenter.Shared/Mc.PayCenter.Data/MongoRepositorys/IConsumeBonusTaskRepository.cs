using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.TaskModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IConsumeBonusTaskRepository:IMongoRepository<ConsumeBonusTask,String>
    {
        Task<List<ConsumeBonusTask>> GetWattingTask(int pageSize,string lastId);

        Task<ConsumeBonusTask> GetOneJob(int timeOfLock);

        Task<ConsumeBonusTask> GetOtherJobByTradeNo(string tradeNo, string id);
    }
}
