using Mc.PayCenter.Entity.OffLineModels;

namespace Mc.PayCenter.Data.DorisRepositorys
{
    public interface IOffLineConsumeOrderDorisRepository
    {
        /// <summary>
        /// 获取最新的一条数据 - 监控告警使用
        /// </summary>
        /// <returns></returns>
        Task<OffLineConsumeOrder> GetLastUpdateOrder();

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
        Task<Tuple<List<OffLineConsumeOrder>, long>> QueryConsumeOrderList(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex);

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
        long CountConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType);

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
        Task<List<OffLineConsumeOrder>> PageConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex);
    }
}
