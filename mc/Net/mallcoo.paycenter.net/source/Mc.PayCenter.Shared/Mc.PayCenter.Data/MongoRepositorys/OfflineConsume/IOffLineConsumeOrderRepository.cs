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
    /// 线下消费订单仓储
    /// </summary>
    public interface IOffLineConsumeOrderRepository:IMongoRepository<OffLineConsumeOrder, long>
    {
        Task<bool> ExistOrder(string tradeNo);

        Task<List<OffLineConsumeOrder>> GetOffLineOrderList(string tradeNo);

        /// <summary>
        /// 根据交易单号和渠道获取线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<OffLineConsumeOrder> GetOrderByTradeNoAndChannel(string tradeNo, OffLinePayChannel channel, long orderId = 0);
        /// <summary>
        /// 根据消费项ID获取线下订单
        /// </summary>
        /// <param name="consumeItemId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<OffLineConsumeOrder> GetOrderByConsumeItemId(string consumeItemId, OffLinePayChannel channel);

        /// <summary>
        ///  插入或者更新消费订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateConsumeOrder(OffLineConsumeOrder order, bool isUpsert = true);

        /// <summary>
        /// 查询线下消费订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<Tuple<List<OffLineConsumeOrder>, long>> QueryConsumeOrderList(long mallId,string channelMallId ,long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex);

        /// <summary>
        /// 汇总线下消费订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <returns></returns>
        Task<long> CountConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType);

        /// <summary>
        /// 分页查询线下消费订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<List<OffLineConsumeOrder>> PageConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex);

        /// <summary>
        /// 验证开启自动积分
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <returns></returns>
        Task<bool> CheckOpenAutoBonusPoint(long shopId, int platformType, int productType,DateTime tradeStartTime, DateTime tradeEndTime);

        /// <summary>
        /// 获取最新的一条数据 - 监控告警使用
        /// </summary>
        /// <returns></returns>
        Task<OffLineConsumeOrder> GetLastUpdateOrder();
    }
}
