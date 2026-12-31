using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data
{
    public interface IFundWithDrawTaskRepository : IMongoRepository<FundWithDrawTask, string>
    {
        Task Add(FundWithDrawTask task);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundWithDrawTask> GetOneTask(int timeOfLock);
    }
}
