using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 补差回退任务
    /// </summary>
    public interface ISubsidyReturnOrderTaskRepository : IMongoRepository<SubsidyReturnOrderTask, String>
    {
        Task<SubsidyReturnOrderTask> GetOneTask(int secons);
    }
}
