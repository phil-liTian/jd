using Mc.PayCenter.Entity.Fund;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Fund
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFundDetailExportTaskRepository : IMongoRepository<FundDetailExportTask, long>
    {
        /// <summary>
        /// 获取交易账单列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<List<FundDetailExportTask>> GetTradeBillAcquireRecord(long shopId, long mallId, int channel, int pageSize, int pageIndex);
    }
}
