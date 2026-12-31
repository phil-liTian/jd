using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Repository.Record
{
    /// <summary>
    /// 参与记录详细
    /// </summary>
    public class IncentiveOrderItemRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrderItem, long>
    {
        //public async Task<IncentiveOrderItem> GetList_Async(long orderId)
        //{
        //    var filter = Filter.Eq(nameof(IncentiveOrderItem.OrderID), orderId);
        //}
    }
}
