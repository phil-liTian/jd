using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 合单补差业务
    /// </summary>
    public interface ISubsidyCombineOrderTaskRepository : IMongoRepository<SubsidyCombineOrderTask, String>
    {
        /// <summary>
        /// 选取可以执行的任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubsidyCombineOrderTask> GetOneTask(int timeOfLock);
    }
}
