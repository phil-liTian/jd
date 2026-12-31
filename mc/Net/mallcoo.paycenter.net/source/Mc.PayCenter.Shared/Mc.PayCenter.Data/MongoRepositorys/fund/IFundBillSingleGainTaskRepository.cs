using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 资金账单单次获取任务仓储
    /// </summary>
    public interface IFundBillSingleGainTaskRepository : IMongoRepository<FundBillSingleGainTask, long>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundBillSingleGainTask> GetOneTask(int secons);
    }
}
