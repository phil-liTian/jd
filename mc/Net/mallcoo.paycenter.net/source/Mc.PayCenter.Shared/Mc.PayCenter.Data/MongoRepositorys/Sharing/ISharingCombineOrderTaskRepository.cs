using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 合单分账拆分任务仓储
    /// </summary>
    public interface ISharingCombineOrderTaskRepository : IMongoRepository<SharingCombineOrderTask, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingCombineOrderTask> GetOneTask(int timeOfLock);
    }
}
