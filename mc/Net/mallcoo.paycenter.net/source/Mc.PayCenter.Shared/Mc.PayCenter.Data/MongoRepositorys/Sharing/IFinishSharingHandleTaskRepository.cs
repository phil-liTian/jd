using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账完结处理任务仓储
    /// </summary>
    public interface IFinishSharingHandleTaskRepository : IMongoRepository<FinishSharingHandleTask, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="secons"></param>
        /// <returns></returns>
        Task<FinishSharingHandleTask> GetOneTask(int secons);
    }
}
