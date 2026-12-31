using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 完结分账检查任务仓储
    /// </summary>
    public interface ISharingProfitFinishCheckTaskRepository : IMongoRepository<SharingProfitFinishCheckTask, string>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingProfitFinishCheckTask> GetOneTask(int timeOfLock);

        /// <summary>
        /// 任务判重
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<bool> ExistTaskByPayOrderId(string payOrderId);
    }
}
