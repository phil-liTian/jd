using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 交易分账表 仓储
    /// </summary>
    public class TradeRebateRepository : ShoppingMallBaseRepository_Mongo<TradeRebate, long>
    {
        /// <summary>
        /// 根据支付中心订单号获取对应的交易单
        /// </summary>
        /// <param name="orderTradeID"></param>
        /// <returns></returns>
        public TradeRebate GetListByPayOrderID(string payOrderId)
        {
            var filter = Filter.Where(x => x.PayOrderId == payOrderId);

            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 根据交易单id获取对应的交易单
        /// </summary>
        /// <param name="orderTradeID"></param>
        /// <returns></returns>
        public TradeRebate GetListByPayOrderTradeID(long orderTradeId)
        {
            var filter = Filter.Where(x => x.OrderTradeID == orderTradeId);

            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 获取基础查询返回字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<TradeRebate> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
