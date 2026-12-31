using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 增开进件工单任务仓储
    /// </summary>
    public interface IAddtionalOpenApplyMentTaskRepository : IMongoRepository<AddtionalOpenApplyMentTask, long>
    {
        /// <summary>
        /// 获取等待的任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        Task<List<AddtionalOpenApplyMentTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<AddtionalOpenApplyMentTask> GetOneTask(int timeOfLock);
    }
}
