using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户资金账单
    /// </summary>
    public interface IMerchantFundFlowBillRepository : IMongoRepository<MerchantFundFlowBill, string>
    {
        /// <summary>
        /// 获取商户资金账单数量
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<long> GetCountAsync(string subMchId, DateTime beginTime, DateTime endTime);

        /// <summary>
        /// 获取商户资金账单
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<List<MerchantFundFlowBill>> GetBillPage(string subMchId, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex);
    }
}
