using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 线下消费发送消息队列任务仓储
    /// </summary>
    public interface IOffLineConsumeMQTaskRepository : IMongoRepository<OffLineConsumeMQTask, long>
    {

        /// <summary>
        /// 获取待处理任务
        /// </summary>
        /// <param name="pageSize">条数</param>
        /// <param name="lastId">上次取出最后一条ID</param>
        /// <returns></returns>
        Task<List<OffLineConsumeMQTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<OffLineConsumeMQTask> GetOneTask(int timeOfLock);
    }
}
