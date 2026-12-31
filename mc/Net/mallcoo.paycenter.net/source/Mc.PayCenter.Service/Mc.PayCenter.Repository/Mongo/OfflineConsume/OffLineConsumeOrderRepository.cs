using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 线下消费订单仓储
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeOrderRepository))]
    public class OffLineConsumeOrderRepository : PayCenterBaseRepository<OffLineConsumeOrder, long>, IOffLineConsumeOrderRepository
    {
        /// <summary>
        /// 判断交易是否存在
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<bool> ExistOrder(string tradeNo)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo);
            return base.ExistsAsync(filter);
        }
        /// <summary>
        /// 根据交易ID查询线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<List<OffLineConsumeOrder>> GetOffLineOrderList(string tradeNo)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo);
            return base.GetListAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        /// 根据交易单号和渠道获取线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public Task<OffLineConsumeOrder> GetOrderByTradeNoAndChannel(string tradeNo, OffLinePayChannel channel, long orderId = 0)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo);
            filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.PayChannel), channel));
            if (orderId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ID), orderId));
            }
            return base.GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        /// 根据消费项ID获取线下订单
        /// </summary>
        /// <param name="consumeItemId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public Task<OffLineConsumeOrder> GetOrderByConsumeItemId(string consumeItemId, OffLinePayChannel channel)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.ConsumeItemId), consumeItemId);
            filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.PayChannel), channel));
            var sort = Sort.Descending(nameof(OffLineConsumeOrder.TradeTime));
            return base.GetAsync(filter, sort: sort, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        ///  插入或者更新消费订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateConsumeOrder(OffLineConsumeOrder order, bool isUpsert = true)
        {
            var result = false;
            if (order.ID > 0)
            {
                result = await (UpdateOneAsync(filterExp: x => x.ID == order.ID, order, isUpsert)) != null;
            }
            else
            {
                result = await InsertAsync(order);
            }
            return result;
        }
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
        public async Task<Tuple<List<OffLineConsumeOrder>, long>> QueryConsumeOrderList(long mallId, string channelMallId, long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.MallId), mallId);


            if (!string.IsNullOrEmpty(channelMallId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelMallId), channelMallId));
            }
            if (userId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.UserId), userId));
            }
            if (!string.IsNullOrEmpty(channelUserId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelUserId), channelUserId));
            }

            if (!string.IsNullOrWhiteSpace(platformType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.PlatformType == (OffLinePlatformType)int.Parse(platformType)));
            }
            if (!string.IsNullOrWhiteSpace(productType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.ProductType == (OffLineProductType)int.Parse(productType)));
            }

            if (!string.IsNullOrWhiteSpace(tradeNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo));
            }
            if (shopId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ShopId), shopId));
            }
            if (!string.IsNullOrEmpty(channelShopId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelShopId), channelShopId));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (!string.IsNullOrEmpty(status))
            {
                filter = Filter.And(filter, Filter.Where(p => p.Status == (OffLineSyncStatus)int.Parse(status)));
            }

            if (!string.IsNullOrEmpty(commitType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.CommitType == (OffLineCommitType)int.Parse(commitType)));
            }

            if (!string.IsNullOrEmpty(tradeStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(tradeEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime <= endTime));
                }
            }
            if (!string.IsNullOrEmpty(createStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(createStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(createEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(createEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime <= endTime));
                }
            }
            long count = await base.CountAsync(filter);
            var sort = Sort.Descending(nameof(OffLineConsumeOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<OffLineConsumeOrder>, long>(list, count);
        }

        public async Task<long> CountConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.MallId), mallId);

            if (!string.IsNullOrEmpty(channelMallId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelMallId), channelMallId));
            }
            if (userId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.UserId), userId));
            }
            if (!string.IsNullOrEmpty(channelUserId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelUserId), channelUserId));
            }

            if (!string.IsNullOrWhiteSpace(platformType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.PlatformType == (OffLinePlatformType)int.Parse(platformType)));
            }
            if (!string.IsNullOrWhiteSpace(productType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.ProductType == (OffLineProductType)int.Parse(productType)));
            }

            if (!string.IsNullOrWhiteSpace(tradeNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo));
            }
            if (shopId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ShopId), shopId));
            }
            if (!string.IsNullOrEmpty(channelShopId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelShopId), channelShopId));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (!string.IsNullOrEmpty(status))
            {
                filter = Filter.And(filter, Filter.Where(p => p.Status == (OffLineSyncStatus)int.Parse(status)));
            }

            if (!string.IsNullOrEmpty(commitType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.CommitType == (OffLineCommitType)int.Parse(commitType)));
            }

            if (!string.IsNullOrEmpty(tradeStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(tradeEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime <= endTime));
                }
            }
            if (!string.IsNullOrEmpty(createStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(createStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(createEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(createEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime <= endTime));
                }
            }
            return await base.CountAsync(filter);
        }

        public async Task<List<OffLineConsumeOrder>> PageConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId,
          long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType,
            string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.MallId), mallId);

            if (!string.IsNullOrEmpty(channelMallId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelMallId), channelMallId));
            }
            if (userId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.UserId), userId));
            }
            if (!string.IsNullOrEmpty(channelUserId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelUserId), channelUserId));
            }

            if (!string.IsNullOrWhiteSpace(platformType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.PlatformType == (OffLinePlatformType)int.Parse(platformType)));
            }
            if (!string.IsNullOrWhiteSpace(productType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.ProductType == (OffLineProductType)int.Parse(productType)));
            }

            if (!string.IsNullOrWhiteSpace(tradeNo))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.TradeNo), tradeNo));
            }
            if (shopId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ShopId), shopId));
            }
            if (!string.IsNullOrEmpty(channelShopId))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(OffLineConsumeOrder.ChannelShopId), channelShopId));
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            if (!string.IsNullOrEmpty(status))
            {
                filter = Filter.And(filter, Filter.Where(p => p.Status == (OffLineSyncStatus)int.Parse(status)));
            }

            if (!string.IsNullOrEmpty(commitType))
            {
                filter = Filter.And(filter, Filter.Where(p => p.CommitType == (OffLineCommitType)int.Parse(commitType)));
            }

            if (!string.IsNullOrEmpty(tradeStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(tradeEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.TradeTime <= endTime));
                }
            }
            if (!string.IsNullOrEmpty(createStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(createStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(createEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(createEndTime, out endTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.CreateTime <= endTime));
                }
            }
            var sort = Sort.Descending(nameof(OffLineConsumeOrder.ID));
            return await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 验证开启自动积分
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <returns></returns>
        public async Task<bool> CheckOpenAutoBonusPoint(long shopId, int platformType, int productType, DateTime tradeStartTime, DateTime tradeEndTime)
        {
            var filter = Filter.Eq(nameof(OffLineConsumeOrder.ShopId), shopId);
            filter = Filter.And(filter, Filter.Where(p => p.Status == OffLineSyncStatus.Success));

            filter = Filter.And(filter,
                  Filter.Where(x => x.TradeTime >= tradeStartTime));
            filter = Filter.And(filter,Filter.Where(x => x.TradeTime <= tradeEndTime));
            if (platformType > 0)
            {
                filter = Filter.And(filter, Filter.Where(p => p.PlatformType == (OffLinePlatformType)platformType));
            }
            if (productType > 0)
            {
                filter = Filter.And(filter, Filter.Where(p => p.ProductType == (OffLineProductType)productType));
            }
            return await base.ExistsAsync(filter);
        }

        /// <summary>
        /// 获取最新的一条数据 - 监控告警使用
        /// </summary>
        /// <returns></returns>
        public async Task<OffLineConsumeOrder> GetLastUpdateOrder() 
        {
            var projection = Projection.Include(x => x.ID).Include(x => x.UpdateTime);
            var sort = Sort.Descending(x => x.UpdateTime);
            return await GetAsync(null, projection, sort: sort);
        }

    }
}
