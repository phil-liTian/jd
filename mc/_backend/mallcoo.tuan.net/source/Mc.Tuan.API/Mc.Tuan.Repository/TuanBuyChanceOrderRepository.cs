using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    /// <summary>
    /// 团购购买机会订单仓储
    /// </summary>
    [DependencyIoc(typeof(ITuanBuyChanceOrderRepository))]
    public class TuanBuyChanceOrderRepository : BaseRepository_Mongo<TuanBuyChanceOrder, string>, ITuanBuyChanceOrderRepository
    {

        class TuanBuyChanceOrderRepositorySync : BaseSyncRepository<TuanBuyChanceOrder, string>
        {
            public bool ExistOrder(string orderId)
            {
                var filter = Filter.Eq(t => t.BusinessOrderId, orderId);
                return base.Exists(filter);
            }

            /// <summary>
            /// 同步新增数据
            /// </summary>
            /// <param name="record"></param>
            public void InsertOrdersync(TuanBuyChanceOrder record)
            {
                base.Insert(record);
            }

            /// <summary>
            /// 同步获取订单
            /// </summary>
            /// <param name="mallId"></param>
            /// <param name="activityId"></param>
            /// <param name="userId"></param>
            /// <returns></returns>
            public List<TuanBuyChanceOrder> GetOrderListSync(long mallId, long activityId, long userId)
            {
                if (mallId < 0 || activityId <= 0 || userId <= 0)
                    return null;
                var filter = Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.UserId, userId)
                    & Filter.Eq(t => t.ActivityId, activityId)
                    & Filter.Gt(t => t.RemainCount, 0);

                var sort = Sort.Ascending(x => x.ID);

                return base.GetList(filter,sort: sort);
            }
            /// <summary>
            /// 同步更新机会订单次数
            /// </summary>
            /// <param name="order"></param>
            /// <param name="count"></param>
            /// <returns></returns>
            public bool UpdateBuyChanceOrderCountSync(TuanBuyChanceOrder order, int count)
            {
                var filter = Filter.And(Filter.Eq(t => t.ID, order.ID), Filter.Gte(t => t.RemainCount, count));
                var update = Update.Set(nameof(TuanBuyChanceOrder.MallId), order.MallId)
                    .Inc(nameof(TuanBuyChanceOrder.RemainCount), -count)
                    .Set(nameof(TuanBuyChanceOrder.UpdateTime), DateTime.Now);
                return base.FindOneAndUpdate(filter, update) != null;
            }
        }

        TuanBuyChanceOrderRepositorySync _syncRepository = null;
        TuanBuyChanceOrderRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanBuyChanceOrderRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }


        #region 同步方法

        /// <summary>
        /// 验证是否重复
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public bool ExistOrdersync(string orderId)
        {
            return SyncRepository.ExistOrder(orderId);
        }

        /// <summary>
        /// 同步插入数据
        /// </summary>
        /// <param name="record"></param>
        public void InsertOrdersync(TuanBuyChanceOrder record)
        {
            SyncRepository.InsertOrdersync(record);
        }

        /// <summary>
        /// 同步获取团购购买机会订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<TuanBuyChanceOrder> GetOrderListSync(long mallId, long activityId, long userId)
        {
            return SyncRepository.GetOrderListSync(mallId, activityId, userId);
        }

        /// <summary>
        /// 同步更新机会订单次数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public bool UpdateBuyChanceOrderCountSync(TuanBuyChanceOrder order, int count)
        {
            return SyncRepository.UpdateBuyChanceOrderCountSync(order,count);
        }

        #endregion



        /// <summary>
        /// 验重
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Task<bool> ExistOrderAsync(string orderId)
        {
            var filter = Filter.Eq(nameof(TuanBuyChanceOrder.BusinessOrderId), orderId);
            return base.ExistsAsync(filter);
        }

        /// <summary>
        /// 插入记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public Task Insert(TuanBuyChanceOrder record)
        {
            return base.InsertAsync(record);
        }
    }
}
