using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账回退任务仓储
    /// </summary>
    public interface ISharingProfitReturnTaskRepository : IMongoRepository<SharingProfitReturnTask, string>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SharingProfitReturnTask> GetOneTask(int timeOfLock);
    }
}
