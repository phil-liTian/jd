using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账回退拆分任务仓储
    /// </summary>
    public interface ISharingReturnSplitTaskRepository : IMongoRepository<SharingReturnSplitTask, String>
    {
        /// <summary>
        /// 获取单个分账请求数据
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingReturnSplitTask> GetOneTask(int timeOfLock);
    }
}
