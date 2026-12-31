using Mc.PayCenter.Entity.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IFundOverseaOrderQueryTaskRepository : IMongoRepository<FundOverseaOrderQueryTask, string>
    {
        /// <summary>
        /// 获取一个任务
        /// </summary>
        /// <param name="timeOfLock"></param>
        /// <returns></returns>
        Task<FundOverseaOrderQueryTask> GetOneTask(int timeOfLock);
    }
}
