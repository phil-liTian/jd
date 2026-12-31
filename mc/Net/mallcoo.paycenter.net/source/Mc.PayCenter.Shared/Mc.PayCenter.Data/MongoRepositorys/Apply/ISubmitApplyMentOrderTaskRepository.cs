using Mc.PayCenter.Entity.TaskModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 提交进件工单仓储
    /// </summary>
    public interface ISubmitApplyMentOrderTaskRepository : IMongoRepository<SubmitApplyMentOrderTask, long>
    {
        /// <summary>
        /// 获取等待的任务列表
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="lastId"></param>
        /// <returns></returns>
        Task<List<SubmitApplyMentOrderTask>> GetWaittingTask(int pageSize, string lastId);
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubmitApplyMentOrderTask> GetOneTask(int timeOfLock);
    }
}
