using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Sharing
{
    /// <summary>
    /// 合单分账拆分检查任务仓储
    /// </summary>
    public interface ISharingCombineCheckOrderTaskRepository : IMongoRepository<SharingCombineCheckOrderTask, string>
    {
        /// <summary>
        /// 查询任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingCombineCheckOrderTask> GetOneTask(int timeOfLock);
    }
}
