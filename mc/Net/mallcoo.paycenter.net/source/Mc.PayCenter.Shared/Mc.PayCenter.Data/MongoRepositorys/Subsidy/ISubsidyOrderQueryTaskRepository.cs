using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Subsidies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Subsidy
{
    public interface ISubsidyOrderQueryTaskRepository : IMongoRepository<SubsidyOrderQueryTask, String>
    {
        /// <summary>
        /// 选取可以执行的任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<SubsidyOrderQueryTask> GetOneTask(int timeOfLock);
    }
}
