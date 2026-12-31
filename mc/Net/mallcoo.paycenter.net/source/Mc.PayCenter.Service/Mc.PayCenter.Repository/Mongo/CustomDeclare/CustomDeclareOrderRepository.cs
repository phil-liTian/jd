using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.CustomDeclare
{
    /// <summary>
    /// 报关单仓储
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareOrderRepository))]
    public class CustomDeclareOrderRepository : PayCenterBaseRepository<CustomDeclareOrder, string>, ICustomDeclareOrderRepository
    {
        /// <summary>
        /// 根据支付订单号查询报关单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<CustomDeclareOrder> GetByPayOrderId(long mallId, string orderId)
        {
            var filter = Filter.Eq(nameof(CustomDeclareOrder.MallId), mallId)
                               & Filter.Eq(nameof(CustomDeclareOrder.PayOrderId), orderId);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<bool> Exists(long mallId, string orderId)
        {
            var filter = Filter.Eq(nameof(CustomDeclareOrder.MallId), mallId)
                                       & Filter.Eq(nameof(CustomDeclareOrder.PayOrderId), orderId);
            return await this.ExistsAsync(filter);
        }

        /// <summary>
        /// 根据业务报关号获取报关单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="customDeclareOrderNo"></param>
        /// <returns></returns>
        public async Task<CustomDeclareOrder> GetByCustomDeclareOrderNo(long mallId, string customDeclareOrderNo)
        {
            var filter = Filter.Eq(nameof(CustomDeclareOrder.MallId), mallId)
                               & Filter.Eq(nameof(CustomDeclareOrder.CustomDeclareOrderNo), customDeclareOrderNo);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<bool> ExistsByCustomDeclareOrderNo(long mallId, string customDeclareOrderNo)
        {
            var filter = Filter.Eq(nameof(CustomDeclareOrder.MallId), mallId)
                                       & Filter.Eq(nameof(CustomDeclareOrder.CustomDeclareOrderNo), customDeclareOrderNo);
            return await this.ExistsAsync(filter);
        }

        

    }
}
