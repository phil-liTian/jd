using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.ClientApp.Repository.Record
{
    /// <summary>
    /// 订单子项表-异步仓储
    /// </summary>
    public class IncentiveOrderItemRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrderItem, long>
    {
        /// <summary>
        /// 根据订单ID获取其对应的所有订单子项集合
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetList(long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            return await GetListAsync(filter: filter);
        }

    }
}
