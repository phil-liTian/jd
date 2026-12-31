using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 线下消费退单仓储
    /// </summary>
    public interface IOffLineConsumeRefundOrderRepository : IMongoRepository<OffLineConsumeRefundOrder, long>
    {
        Task<bool> ExistOrder(string refundTradeNo);

        Task<List<OffLineConsumeRefundOrder>> GetOffLineOrderList(string RefundTradeNo);

        /// <summary>
        /// 根据交易单号获取线下消费退单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        Task<List<OffLineConsumeRefundOrder>> GetListByTradeNo(string tradeNo, long mallId);

        /// <summary>
        /// 根据多个交易单号查询消费退单列表
        /// </summary>
        /// <param name="tradeNoList"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<OffLineConsumeRefundOrder>> GetListByTradeNoList(List<string> tradeNoList, long mallId);
        /// <summary>
        /// 根据交易单号和渠道获取线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<OffLineConsumeRefundOrder> GetOrderByRefundTradeNoAndChannel(string RefundTradeNo, OffLinePayChannel channel, long refundOrderId = 0);

        /// <summary>
        ///  插入或者更新消费退订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateRefundOrder(OffLineConsumeRefundOrder refundOrder, bool isUpsert = false);
    }
}
