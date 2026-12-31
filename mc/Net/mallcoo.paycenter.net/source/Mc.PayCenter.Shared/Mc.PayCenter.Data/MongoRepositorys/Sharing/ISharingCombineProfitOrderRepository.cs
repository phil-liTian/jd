using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Sharing
{
    /// <summary>
    /// 分账合并单仓储
    /// </summary>
    public interface ISharingCombineProfitOrderRepository : IMongoRepository<SharingCombineProfitOrder, String>
    {
        /// <summary>
        /// 查询分账订单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<SharingCombineProfitOrder> FindCombineOrderById(string orderId);

        /// <summary>
        /// 查询分账订单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<SharingCombineProfitOrder> GetNeedCombineOrderById(string orderId);

        /// <summary>
        /// 更新分账订单信息
        /// </summary>
        /// <param name="orgOrder"></param>
        /// <returns></returns>
        Task<bool> UpdateCombineOrder(SharingCombineProfitOrder order, SharingCombineProfitOrder orgOrder);
    }
}
