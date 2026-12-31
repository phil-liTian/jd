using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账结果查询仓储
    /// </summary>
    public interface ISharingProfitOrderQueryTaskRepository : IMongoRepository<SharingProfitOrderQueryTask, string>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingProfitOrderQueryTask> GetOneTask(int timeOfLock);
    }
}
