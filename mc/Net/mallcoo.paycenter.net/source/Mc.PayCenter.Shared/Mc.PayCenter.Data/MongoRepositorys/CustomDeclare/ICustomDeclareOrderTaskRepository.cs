using Mc.PayCenter.Entity.CustomDeclare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 报关单任务仓储
    /// </summary>
    public interface ICustomDeclareOrderTaskRepository : IMongoRepository<CustomDeclareOrderTask, string>
    {
        Task<CustomDeclareOrderTask> GetOneTask(int timeOfLock);
    }
}
