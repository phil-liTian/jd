using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 支付完成发送消息队列任务
    /// </summary>
    public interface IPayCompletedMQTaskRepository : IMongoRepository<PayCompletedMQTask, string>
    {
        /// <summary>
        /// 获取待处理任务
        /// </summary>
        /// <param name="pageSize">条数</param>
        /// <param name="lastId">上次取出最后一条ID</param>
        /// <returns></returns>
        Task<List<PayCompletedMQTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<PayCompletedMQTask> GetOneTask(int timeOfLock);
    }
}
