using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 查询用户授权任务仓储
    /// </summary>
    public interface IQueryUserAuthTaskRepository : IMongoRepository<QueryUserAuthTask, string>
    {

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task AddTask(QueryUserAuthTask task);

        /// <summary>
        /// 获取待处理任务
        /// </summary>
        /// <param name="pageSize">条数</param>
        /// <param name="lastId">上次取出最后一条ID</param>
        /// <returns></returns>
        Task<List<QueryUserAuthTask>> GetWaittingTask(int pageSize, string lastId);

        Task<QueryUserAuthTask> GetOneTask(int timeOfLock);
    }
}
