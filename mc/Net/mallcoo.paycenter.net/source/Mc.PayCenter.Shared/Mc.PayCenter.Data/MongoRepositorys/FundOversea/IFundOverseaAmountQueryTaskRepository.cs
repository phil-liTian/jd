using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 资金出境余额查询任务仓储
    /// </summary>
    public interface IFundOverseaAmountQueryTaskRepository : IMongoRepository<FundOverseaAmountQueryTask, string>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundOverseaAmountQueryTask> GetOneTask(int timeOfLock);
    }
}
