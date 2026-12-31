using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 聚合商户资金流水账单仓储
    /// </summary>
    [DependencyIoc(typeof(IJdAMerchantFundFlowBillRepository))]
    public class JdAMerchantFundFlowBillRepository : PayCenterBaseRepository<JdAMerchantFundFlowBill, string>, IJdAMerchantFundFlowBillRepository
    {
        /// <summary>
        /// 获取资金账单个数
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsync(string customerNum, DateTime beginTime, DateTime endTime)
        {
            var filter = Filter.Eq(nameof(JdAMerchantFundFlowBill.CustomerNum), customerNum)
                         & Filter.Gte(nameof(JdAMerchantFundFlowBill.CompleteTime), DateTime.Parse(beginTime.ToString("yyyy-MM-dd") + " 00:00:00"))
                         & Filter.Lte(nameof(JdAMerchantFundFlowBill.CompleteTime), DateTime.Parse(endTime.ToString("yyyy-MM-dd") + " 23:59:59"));

            return await base.GetCollection().CountAsync(filter: filter);
        }
        /// <summary>
        /// 获取资金账单列表
        /// </summary>
        /// <param name="customerNum"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<List<JdAMerchantFundFlowBill>> GetBillPage(string customerNum, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(JdAMerchantFundFlowBill.CustomerNum), customerNum)
                         & Filter.Gte(nameof(JdAMerchantFundFlowBill.CompleteTime), DateTime.Parse(beginTime.ToString("yyyy-MM-dd") + " 00:00:00"))
                         & Filter.Lte(nameof(JdAMerchantFundFlowBill.CompleteTime), DateTime.Parse(endTime.ToString("yyyy-MM-dd") + " 23:59:59"));
            var sort = Sort.Ascending(nameof(JdAMerchantFundFlowBill.CompleteTime));
            return await GetListAsync(filter: filter, null, sort);
        }
    }
}
