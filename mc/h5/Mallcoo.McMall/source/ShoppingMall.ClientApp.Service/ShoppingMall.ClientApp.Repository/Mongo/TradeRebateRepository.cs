using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using MongoDB.Driver;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 交易分账 
    /// </summary>
    public class TradeRebateRepository : ShoppingMallBaseRepository_Mongo<TradeRebate, long>
    {
        /// <summary>
        /// 根据订单交易ID获取对应的合单交易集合
        /// </summary>
        /// <param name="orderTradeID"></param>
        /// <returns></returns>
        public List<TradeRebate> GetListByOrderTradeID(long orderTradeID)
        {
            var filter = Filter.Where(x => x.OrderTradeID == orderTradeID);

            return GetList(filter, GetBaseProjection());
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
