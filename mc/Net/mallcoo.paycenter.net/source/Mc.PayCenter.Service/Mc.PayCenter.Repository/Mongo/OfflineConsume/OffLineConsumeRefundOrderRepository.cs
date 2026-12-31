using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 线下消费退单仓储
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeRefundOrderRepository))]
    public class OffLineConsumeRefundOrderRepository : PayCenterBaseRepository<OffLineConsumeRefundOrder, long>, IOffLineConsumeRefundOrderRepository
    {
        /// <summary>
        /// 判断交易是否存在
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<bool> ExistOrder(string refundTradeNo)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeRefundOrder.RefundTradeNo), refundTradeNo);
            return base.ExistsAsync(filter);
        }
        /// <summary>
        /// 根据交易ID查询线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<List<OffLineConsumeRefundOrder>> GetOffLineOrderList(string refundTradeNo)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeRefundOrder.RefundTradeNo), refundTradeNo);
            return base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据交易单号获取线下消费退单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<List<OffLineConsumeRefundOrder>> GetListByTradeNo(string tradeNo,long mallId)
        {
            var filter = Filter.Where(x=>x.TradeNo==tradeNo &&x.MallId==mallId);
            return base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据交易单号列表查询消费退单
        /// </summary>
        /// <param name="tradeNoList"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Task<List<OffLineConsumeRefundOrder>> GetListByTradeNoList(List<string> tradeNoList, long mallId)
        {
            var filter = Filter.Where(x => tradeNoList.Contains(x.TradeNo) && x.MallId == mallId);
            return base.GetListAsync(filter);
        }



        /// <summary>
        /// 根据交易单号和渠道获取线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public Task<OffLineConsumeRefundOrder> GetOrderByRefundTradeNoAndChannel(string refundTradeNo, OffLinePayChannel channel,long refundOrderId=0)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeRefundOrder.RefundTradeNo), refundTradeNo);
            filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeRefundOrder.PayChannel), channel));
            if (refundOrderId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeRefundOrder.ID), refundOrderId));
            }
            return base.GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 插入或者更新消费退单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateRefundOrder(OffLineConsumeRefundOrder refundOrder, bool isUpsert = false)
        {
            var result = false;
            if (refundOrder.ID > 0)
            {
                result = await (UpdateOneAsync(filterExp: x => x.ID == refundOrder.ID, refundOrder, isUpsert)) != null;
            }
            else
            {
                result = await InsertAsync(refundOrder);
            }
            return result;
        }

    }
}
