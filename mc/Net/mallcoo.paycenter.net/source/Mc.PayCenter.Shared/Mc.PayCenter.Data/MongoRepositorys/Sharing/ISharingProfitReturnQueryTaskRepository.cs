using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账回退查询任务仓储
    /// </summary>
    public interface ISharingProfitReturnQueryTaskRepository : IMongoRepository<SharingProfitReturnQueryTask, string>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingProfitReturnQueryTask> GetOneTask(int timeOfLock);
    }
}
