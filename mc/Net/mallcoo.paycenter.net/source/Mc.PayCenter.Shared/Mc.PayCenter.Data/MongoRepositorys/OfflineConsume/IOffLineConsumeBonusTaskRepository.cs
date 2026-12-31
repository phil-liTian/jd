using Mc.PayCenter.Entity.OffLineModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 线下消费积分任务仓储
    /// </summary>
    public interface IOffLineConsumeBonusTaskRepository : IMongoRepository<OffLineConsumeBonusTask, long>
    {
        Task<List<OffLineConsumeBonusTask>> GetWattingTask(int pageSize, string lastId);

        Task<OffLineConsumeBonusTask> GetOneJob(int timeOfLock);

        Task<OffLineConsumeBonusTask> GetOtherJobByTradeNo(string tradeNo, long id);
    }
}
