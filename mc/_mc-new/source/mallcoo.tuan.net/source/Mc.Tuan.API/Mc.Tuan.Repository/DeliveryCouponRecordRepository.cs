using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    /// <summary>
    /// 发券记录
    /// </summary>
    [DependencyIoc(typeof(IDeliveryCouponRecordRepository))]
    public class DeliveryCouponRecordRepository : BaseRepository_Mongo<BatchDeliveryCouponRecord, String>, IDeliveryCouponRecordRepository
    {

        class DeliveryCouponRecordRepositorySync : BaseSyncRepository<BatchDeliveryCouponRecord, string>
        {
            public BatchDeliveryCouponRecord GetByIdSync(string id)
            {
                var filter = Filter.Eq(nameof(BatchDeliveryCouponRecord.ID), id);
                return Get(filter);
            }
            /// <summary>
            /// 根据oid获取批次发券记录
            /// </summary>
            /// <param name="oids"></param>
            /// <returns></returns>
            public List<BatchDeliveryCouponRecord> GetListByOrderIdSync(string orderId)
            {
                var filter = Filter.Eq(nameof(BatchDeliveryCouponRecord.OrderID), orderId);
                return GetList(filter);
            }
            /// <summary>
            /// 获取该订单项下批次发券记录
            /// </summary>
            /// <param name="orderItemId"></param>
            /// <returns></returns>
            public List<BatchDeliveryCouponRecord> GetListByOrderItemIdSync(string orderItemId)
            {
                var filter = Filter.Eq(nameof(BatchDeliveryCouponRecord.OrderItemID), orderItemId);
                return GetList(filter);
            }


            public BatchDeliveryCouponRecord FindOneAndUpdateRecord(BatchDeliveryCouponRecord record)
            {
                return FindOneAndUpdate(p=>p.ID== record.ID,record,true);
            }
        }

        DeliveryCouponRecordRepositorySync _syncRepository = null;
        DeliveryCouponRecordRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new DeliveryCouponRecordRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        /// <summary>
        /// 根据Id获取发券记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BatchDeliveryCouponRecord GetByIdSync(string id)
        {
            return SyncRepository.GetByIdSync(id);
        }

        /// <summary>
        /// 根据订单Id获取批次发券结果记录
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<BatchDeliveryCouponRecord> GetListByOrderIdSync(string orderId)
        {
            return SyncRepository.GetListByOrderIdSync(orderId);
        }

        public List<BatchDeliveryCouponRecord> GetListByOrderItemIdSync(string orderItemId)
        {
            return SyncRepository.GetListByOrderItemIdSync(orderItemId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public BatchDeliveryCouponRecord FindOneAndUpdateRecord(BatchDeliveryCouponRecord record)
        {
            return SyncRepository.FindOneAndUpdateRecord(record);
        }

    }
}
