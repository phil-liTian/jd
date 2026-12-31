using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;
using NLog.Filters;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IOrderExtendRepository))]
    public class OrderExtendRepository : BaseRepository_Mongo<OrderExtend, String>, IOrderExtendRepository
    {
        class OrderExtendRepositorySync : BaseSyncRepository<OrderExtend, string>
        {
            public OrderExtend GetByIdSync(string oid)
            {
                var filter = Filter.Eq(nameof(OrderExtend.ID), oid);
                return Get(filter);
            }
            /// <summary>
            /// 根据oids获取订单扩展表列表
            /// </summary>
            /// <param name="oids"></param>
            /// <returns></returns>
            public List<OrderExtend> GetByIdsSync(IEnumerable<string> oids)
            {
                var filter = Filter.In(nameof(OrderExtend.ID), oids);
                return GetList(filter);
            }
        }

        OrderExtendRepositorySync _syncRepository = null;
        OrderExtendRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new OrderExtendRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }


        /// <summary>
        /// 同步设置订单分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public void UpdateOrderShareStatusSync(string orderId, TuanShareStatus status)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderId);
            var update = Update.Set(nameof(OrderExtend.ShareStatus), status);
             UpdateOne(filter, update, false);
        }



        /// <summary>
        /// 根据ids获取订单列表(同步)
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public List<OrderExtend> GetByIdsSync(IEnumerable<string> oids)
        {
            return SyncRepository.GetByIdsSync(oids);
        }

        public OrderExtend GetByIdSync(string oid)
        {
            return SyncRepository.GetByIdSync(oid);
        }

        public Task<OrderExtend> GetById(string oid)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), oid);
            return GetAsync(filter);
        }


        public OrderExtend GetByIdSyncPrimary(string oid)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), oid);
            return base.Get(filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 读取主库订单扩展表
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task<OrderExtend> GetByIdPrimary(string oid)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), oid);
            return await GetAsync(filter, readPreference: ReadPreference.Primary);
        }

        public Task Insert(OrderExtend orderExtend)
        {
            return InsertAsync(orderExtend);
        }

        public Task InsertOrderUpdate(OrderExtend orderExtend)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderExtend.ID);
            var update = Update.Set(nameof(OrderExtend.PayOrderId), orderExtend.PayOrderId)
                               .Set(nameof(OrderExtend.AutoShareHours), orderExtend.AutoShareHours)
                               .Set(nameof(OrderExtend.EnableShareProfit), orderExtend.EnableShareProfit);
            return UpdateOneAsync(filter, update, true);
        }
        /// <summary>
        /// 更新订单扩展表
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public Task UpdateOrderExtend(OrderExtend orderExtend)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderExtend.ID);
            return UpdateOneAsync(filter, orderExtend, false);
        }

        public Task<List<OrderExtend>> GetByIds(IEnumerable<string> oids)
        {
            var filter = Filter.In(nameof(OrderExtend.ID), oids);
            return GetListAsync(filter);
        }

        /// <summary>
        /// 变更解冻信息字段
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public void UpdateUnFreezeInfo(OrderExtend orderExtend)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderExtend.ID);
            var update = Update.Set(nameof(OrderExtend.PayFinishShareOrderId), orderExtend.PayFinishShareOrderId)
                .Set(nameof(OrderExtend.TuanFinishShareOrderId), orderExtend.TuanFinishShareOrderId)
                .Set(nameof(OrderExtend.FreezeStatus), orderExtend.FreezeStatus);
            base.UpdateOne(filter, update, false);
        }
        /// <summary>
        /// 变更解冻成功信息
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public Task UpdateUnFreezeSuccessInfo(OrderExtend orderExtend)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderExtend.ID);
            var update = Update.Set(nameof(OrderExtend.FinishShareTime), orderExtend.FinishShareTime)
                .Set(nameof(OrderExtend.FreezeStatus), orderExtend.FreezeStatus);
            return UpdateOneAsync(filter, update, true);
        }

        /// <summary>
        /// 设置订单分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public Task UpdateOrderShareStatus(string orderId, TuanShareStatus status)
        {
            var filter = Filter.Eq(nameof(OrderExtend.ID), orderId);
            var update = Update.Set(nameof(OrderExtend.ShareStatus), status);
            return UpdateOneAsync(filter, update, false);
        }

    }
}
