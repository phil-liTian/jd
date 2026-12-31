using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.fund
{
    [DependencyIoc(typeof(IMerchantFundFlowBillRepository))]
    public class MerchantFundFlowBillRepository : PayCenterBaseRepository<MerchantFundFlowBill, string>, IMerchantFundFlowBillRepository
    {
        /// <summary>
        /// 获取资金账单个数
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsync(string subMchId, DateTime beginTime, DateTime endTime)
        {
            var filter = Filter.Eq(nameof(MerchantFundFlowBill.MchId), subMchId)
                         & Filter.Gte(nameof(MerchantFundFlowBill.TradeTime), DateTime.Parse(beginTime.ToString("yyyy-MM-dd") + " 00:00:00"))
                         & Filter.Lte(nameof(MerchantFundFlowBill.TradeTime), DateTime.Parse(endTime.ToString("yyyy-MM-dd") + " 23:59:59"));

            return await base.GetCollection().CountAsync(filter: filter);
        }
        /// <summary>
        /// 获取资金账单列表
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<MerchantFundFlowBill>> GetBillPage(string subMchId, DateTime beginTime, DateTime endTime, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(MerchantFundFlowBill.MchId), subMchId)
                         & Filter.Gte(nameof(MerchantFundFlowBill.TradeTime), DateTime.Parse(beginTime.ToString("yyyy-MM-dd") + " 00:00:00"))
                         & Filter.Lte(nameof(MerchantFundFlowBill.TradeTime), DateTime.Parse(endTime.ToString("yyyy-MM-dd") + " 23:59:59"));
            return await GetListAsync(filter: filter);
        }
    }
}
