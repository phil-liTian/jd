using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 执行进件数据任务仓储
    /// </summary>
    public interface ITransferApplyDataTaskRepository : IMongoRepository<TransferApplyDataTask, long>
    {
        /// <summary>
        /// 获取执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<TransferApplyDataTask>> GetPreTasks(int limit);
        /// <summary>
        /// 更新语句
        /// </summary>
        /// <param name="task"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task ExecuteInsertOrUpdateAsync(TransferApplyDataTask task, bool isUpsert = true);
    }
}
