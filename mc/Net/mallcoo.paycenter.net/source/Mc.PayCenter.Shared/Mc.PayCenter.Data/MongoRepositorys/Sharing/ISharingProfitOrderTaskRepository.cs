using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账任务仓储
    /// </summary>
    public interface ISharingProfitOrderTaskRepository : IMongoRepository<SharingProfitOrderTask, String>
    {
        /// <summary>
        /// 获取单个分账请求数据
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingProfitOrderTask> GetOneTask(int timeOfLock);
    }
}
