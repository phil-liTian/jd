using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 渠道商户状态更新任务仓储
    /// </summary>
    public interface IChannelMerchantStateRenewTaskRepository : IMongoRepository<ChannelMerchantStateRenewTask, long>
    {
        /// <summary>
        /// 获取执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<ChannelMerchantStateRenewTask>> GetPreTasks(int limit);
        /// <summary>
        /// 更新语句
        /// </summary>
        /// <param name="task"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task ExecuteInsertOrUpdateAsync(ChannelMerchantStateRenewTask task, bool isUpsert = true);
    }
}
