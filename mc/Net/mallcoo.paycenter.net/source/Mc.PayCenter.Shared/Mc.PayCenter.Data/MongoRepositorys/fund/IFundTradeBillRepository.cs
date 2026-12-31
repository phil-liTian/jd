using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    /// <summary>
    /// 交易账单
    /// </summary>
    public interface IFundTradeBillRepository : IMongoRepository<FundTradeBill, string>
    {
        Task<long> GetCountAsync(string subMchId, DateTime beginTime, DateTime endTime);


        Task<List<FundTradeBill>> GetBillPage(string subMchId, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex);
    }
}
