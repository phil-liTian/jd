using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 交易分账表 仓储
    /// </summary>
    public class TradeRebateRepository : ShoppingMallBaseRepository_Mongo<TradeRebate, long>
    {
        /// <summary>
        /// 根据订单交易ID集合获取骑对应的合单交易集合
        /// </summary>
        /// <param name="orderTradeIDs"></param>
        /// <returns></returns>
        public List<TradeRebate> GetListByOrderTradeIDs(IEnumerable<long> orderTradeIDs)
        {
            var filter = Filter.Where(x => orderTradeIDs.Contains(x.OrderTradeID));

            return GetList(filter, GetBaseProjection());
        }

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
        /// 根据交易单编号集合，获取其对应的交易分账单集合
        /// </summary>
        /// <param name="tradeRebateNos"></param>
        /// <returns></returns>
        public List<TradeRebate> GetListByNos(IEnumerable<string> tradeRebateNos)
        {
            var filter = Filter.Where(x => tradeRebateNos.Contains(x.TradeRebateNo));

            return GetList(filter, GetBaseProjection(),readPreference:ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据交易单编号集合，获取其对应的交易分账单集合
        /// </summary>
        /// <param name="tradeRebateNos"></param>
        /// <returns></returns>
        public List<TradeRebate> GetListByIds(IEnumerable<long> tradeRebateIds)
        {
            var filter = Filter.Where(x => tradeRebateIds.Contains(x.ID));

            return GetList(filter, GetBaseProjection(), readPreference: ReadPreference.PrimaryPreferred);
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

        /// <summary>
        /// 变更分账冻结信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sharingOrderNo"></param>
        public void UpdateThawed(long id, string sharingOrderNo)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsThawed, true).Set(x => x.SharingOrderNo, sharingOrderNo)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        /// <summary>
        /// 更新已分账 订单号
        /// </summary>
        /// <param name="tradeRebate"></param>
        public void UpdateProcessOrderNo(TradeRebate tradeRebate)
        {
            var filter = Filter.Where(x => x.ID == tradeRebate.ID);
            var update = Update.Set(x => x.ProcessedOrderNos, tradeRebate.ProcessedOrderNos)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
