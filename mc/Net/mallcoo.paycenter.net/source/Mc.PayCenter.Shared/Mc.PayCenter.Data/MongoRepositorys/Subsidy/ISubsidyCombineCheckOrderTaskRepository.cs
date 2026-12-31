using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Subsidy
{
    /// <summary>
    /// 合单补差拆分检查任务仓储
    /// </summary>
    public interface ISubsidyCombineCheckOrderTaskRepository : IMongoRepository<SubsidyCombineCheckOrderTask, string>
    {
        /// <summary>
        /// 查询任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubsidyCombineCheckOrderTask> GetOneTask(int timeOfLock);
    }
}
