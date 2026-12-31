using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 同步增开工单任务仓储
    /// </summary>
    public interface ISyncAddtionalOpenOrderTaskRepository : IMongoRepository<SyncAddtionalOpenOrderTask, long>
    {
        /// <summary>
        /// 获取等待的任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        Task<List<SyncAddtionalOpenOrderTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SyncAddtionalOpenOrderTask> GetOneTask(int timeOfLock);
    }
}
