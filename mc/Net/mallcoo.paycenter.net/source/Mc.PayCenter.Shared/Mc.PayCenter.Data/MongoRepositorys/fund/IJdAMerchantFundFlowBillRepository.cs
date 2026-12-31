using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 聚合商户资金账单
    /// </summary>
    public interface IJdAMerchantFundFlowBillRepository : IMongoRepository<JdAMerchantFundFlowBill, string>
    {
        /// <summary>
        /// 获取商户资金账单数量
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<long> GetCountAsync(string customerNum, DateTime beginTime, DateTime endTime);

        /// <summary>
        /// 获取商户资金账单
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<List<JdAMerchantFundFlowBill>> GetBillPage(string customerNum, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex);
    }
}
