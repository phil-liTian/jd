using Mc.PayCenter.Entity.CustomDeclare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 报关单仓储
    /// </summary>
    public interface ICustomDeclareOrderRepository : IMongoRepository<CustomDeclareOrder, string>
    {
        /// <summary>
        /// 根据支付订单号查询报关单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<CustomDeclareOrder> GetByPayOrderId(long mallId, string orderId);

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<bool> Exists(long mallId, string orderId);
        /// <summary>
        /// 根据业务报关号获取报关单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="customDeclareOrderNo"></param>
        /// <returns></returns>
        Task<CustomDeclareOrder> GetByCustomDeclareOrderNo(long mallId, string customDeclareOrderNo);
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<bool> ExistsByCustomDeclareOrderNo(long mallId, string customDeclareOrderNo);
    }
}
