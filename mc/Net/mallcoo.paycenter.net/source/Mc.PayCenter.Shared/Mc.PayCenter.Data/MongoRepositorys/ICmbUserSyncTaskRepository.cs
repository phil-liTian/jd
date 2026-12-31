using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICmbUserSyncTaskRepository : IMongoRepository<CmbUserSyncTask, long>
    {
        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task AddTask(CmbUserSyncTask task);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<CmbUserSyncTask> GetOneJob(int timeOfLock);
    }
}
