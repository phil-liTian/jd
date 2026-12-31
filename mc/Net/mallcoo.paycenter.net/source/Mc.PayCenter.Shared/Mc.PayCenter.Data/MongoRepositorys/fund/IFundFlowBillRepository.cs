using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 资金账单
    /// </summary>
    public interface IFundFlowBillRepository : IMongoRepository<FundFlowBill, string>
    {
        //Task<long> GetCountAsync(string subMchId, DateTime beginTime, DateTime endTime);


        //Task<List<FundFlowBill>> GetBillPage(string subMchId, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex);
    }
}
