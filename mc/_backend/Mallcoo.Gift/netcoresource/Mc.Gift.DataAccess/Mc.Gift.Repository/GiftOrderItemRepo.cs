using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public  class GiftOrderItemRepo : GiftBaseRepository_Mongo<GiftOrderItem, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftOrderItemRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <returns></returns>
        public async Task UpdateStatus(long mallId,long orderId,List<long> ids, GiftOrderItemStatus status,long  refundId,string refundNo)
        {
            var updator = Builders<GiftOrderItem>.Update.Set(e => e.Status, status).Set(e=>e.RefundId, refundId).Set(e=>e.RefundNo, refundNo).Set(e=>e.UpdateTime,DateTime.Now);
            await UpdateManyAsync(Filter.Where(e => e.MallID == mallId&&e.OrderId==orderId && ids.Contains(e.ID)), updator);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <returns></returns>
        public async Task UpdateStatus(long mallId, long orderId, long refundId, GiftOrderItemStatus status) 
        {
            var updator = Builders<GiftOrderItem>.Update.Set(e => e.Status, status).Set(e => e.UpdateTime, DateTime.Now);
            if (status == GiftOrderItemStatus.Normal)
            {
                //正常可以不调整RefundId，可能存在审核不通过，但是券正常了，可以重新提交
                updator = updator.Set(e => e.RefundId, 0).Set(e => e.RefundNo, "");
            }
            await UpdateManyAsync(Filter.Where(e => e.MallID == mallId && e.OrderId == orderId&&e.RefundId==refundId), updator);
        }

        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderNormalItems(long mallId,long orderId,bool isSplitOrder, int count) {
            var filter = Filter.Where(c => c.MallID == mallId && c.OrderId == orderId);
            if (isSplitOrder) {
                filter = Filter.And(filter, Filter.Where(c => c.Status == GiftOrderItemStatus.Normal));
            }
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort, limit: count, skip: 0);
        }

        /// <summary>
        /// 根据退单id获取订单项
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <param name="refundId"></param>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderItemByRefundId(long mallId, long orderId, long refundId) 
        {
            var filter = Filter.Where(c => c.MallID == mallId && c.OrderId == orderId&&c.RefundId==refundId);
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort);
        }

        /// <summary>
        /// 根据退单id获取订单项
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <param name="refundId"></param>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderItemByRefundId(long mallId,long refundId)
        {
            var filter = Filter.Where(c => c.MallID == mallId && c.RefundId == refundId);
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort);
        }


        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderItems(long mallId, long orderId)
        {
            var filter = Filter.Where(c => c.MallID == mallId && c.OrderId == orderId);
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort);
        }

        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderItems(long mallId, List<long> orderIds)
        {
            var filter = Filter.Where(c => c.MallID == mallId && orderIds.Contains(c.OrderId));
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort);
        }
        /// <summary>
        /// 批量更新券
        /// </summary>
        /// <param name="orderItems"></param>
        /// <returns></returns>
        public async Task BatchUpdateCoupon(List<GiftOrderItem> orderItems) {

            var listWrites = new List<WriteModel<GiftOrderItem>>();
            foreach (var item in orderItems)
            {
                var filterDefinition = Builders<GiftOrderItem>.Filter.Where(p => p.ID==item.ID);
                var updateDefinition = Builders<GiftOrderItem>.Update.Set(p => p.CouponList, item.CouponList);
                listWrites.Add(new UpdateOneModel<GiftOrderItem>(filterDefinition, updateDefinition));
            }
           // 批量执行
            await Database.GetCollection<GiftOrderItem>("GiftOrderItem").BulkWriteAsync(listWrites);
        }

        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> GetGiftOrderNormalItems(long mallId, long orderId, bool isSplitOrder)
        {
            var filter = Filter.Where(c => c.MallID == mallId && c.OrderId == orderId);
            if (isSplitOrder)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == GiftOrderItemStatus.Normal));
            }
            var sort = Sort.Ascending(e => e.ID);
            return await GetListAsync(filter, sort: sort);
        }
    }
}
