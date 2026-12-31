using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class GiftOrderRepo : GiftBaseRepository_Mongo<GiftOrder, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftOrderRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 创建自增长ID
        /// </summary>
        /// <param name="inc"></param>
        /// <param name="iteration"></param>
        /// <returns></returns>
        public async Task<long> CreateIncIDAsync(long inc = 1, int iteration = 0)
        {
            return await base.CreateIncIDAsync(inc, iteration);
        }


        /// <summary>
        /// 添加礼品单(若不存在直接插入数据)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateModel(GiftOrder model)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == model.ID), model);
        }

        /// <summary>
        /// 添加礼品单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task AddModel(GiftOrder model)
        {
            await InsertAsync(model);
        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        public async Task<Tuple<long, List<GiftOrder>>> GetOrderList(long mallID, long uid, int pageIndex, int pageSize, long? cid, List<long> cids = null, int? status = null)
        {
            var filter = Filter.Where(e => e.MallID == mallID && e.UID == uid);
            if (cid.HasValue && cid.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == cid));
            }
            if (cids != null && cids.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => cids.Contains(e.GiftCategoryID)));
            }
            if (status.HasValue)
            {
                if (status.Value == 12)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status != OrderStatus.Success && e.Status != OrderStatus.Exchanging));
                }
                else if (status.Value == 22)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == OrderStatus.Success && e.IsHasRefund));
                }
                else if (status.Value == 1) {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == OrderStatus.Success && !e.IsHasRefund));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == (OrderStatus)status));
                }

            }
            var count = await CountAsync(filter);
            var list = await GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<GiftOrder>>(count, list);
        }

        /// <summary>
        /// 查询商场订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="cid"></param>
        /// <param name="cids"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<GiftOrder>>> GetMallOrderList(long mallID, long? uid, string giftName, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize, int? status = null)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (uid.HasValue && uid.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.UID == uid.Value));
            }
            if (!string.IsNullOrWhiteSpace(giftName))
            {
                filter = Filter.And(filter, Filter.Eq(o => o.GiftName, giftName));
            }
            if (startTime != null && endTime != null)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime && e.CreateTime <= endTime));
            }
            if (status.HasValue)
            {
                if (status.Value == 12)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status != OrderStatus.Success && e.Status != OrderStatus.Exchanging));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.Status == (OrderStatus)status));
                }
            }
            var count = await CountAsync(filter);
            var list = await GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<GiftOrder>>(count, list);
        }

        public Tuple<string, string> ExportUtil(long mallID, long? gID, DateTime? startTime, DateTime? endTime, string keyWord, OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, long? GiftCategoryID,bool? IsMPGift)
        {
            // 序列化方式
            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<GiftOrder>();

            // 拼接查询条件
            #region 拼接查询条件
            var filter = Filter.Where(c => c.MallID == mallID);
            if (gID.HasValue && gID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftID == gID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(c => c.OrderNo.Contains(keyWord) || c.CardNo.Contains(keyWord) || c.Mobile.Contains(keyWord) || c.GiftName.Contains(keyWord) || c.UserName.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (GiftCategoryID.HasValue&& GiftCategoryID>0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            #endregion

            return new Tuple<string, string>(filter.Render(documentSerializer, serializerRegistry).ToJson(), Sort.Descending(x => x.ID).Render(documentSerializer, serializerRegistry).ToJson());
        }
        /// <summary>
        /// 查询礼品订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyWord"></param>
        /// <param name="status"></param>
        /// <param name="giftType"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDirection"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<GiftOrder>>> GetList(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, 
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, string sortBy,
            string sortDirection, int pageIndex = 1, int pageSize = 10, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null,long? GiftCategoryID=null, bool? IsMPGift = null,string orderNo="",string cardNo="",string mobile="",List<long> giftIds=null)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (GID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftID == GID));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftIds!=null&& giftIds.Count>0)
            {
                filter = Filter.And(filter, Filter.Where(e => giftIds.Contains(e.GiftID)));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == keyWord || e.CardNo == keyWord || e.Mobile == keyWord || e.GiftName.Contains(keyWord) || e.GiftNo == keyWord));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (couponType == CouponType.KouBeiCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == CouponType.KouBeiCoupon));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType != CouponType.KouBeiCoupon));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == payType));
            }
            if (GiftCategoryID.HasValue&& GiftCategoryID>0) {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            var orderBy = Sort.Descending(c => c.CreateTime);
            var list = await GetListAsync(filter, sort: orderBy, limit: pageSize, skip: (pageSize * (pageIndex - 1)));
            var count = await CountAsync(filter);
            return new Tuple<long, List<GiftOrder>>(count, list);
        }
        /// <summary>
        /// 获取订单列表数据不分页
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long, List<GiftOrder>>> GetListNoPage(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord,
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null, long? GiftCategoryID = null, bool? IsMPGift = null) {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (GID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftID == GID));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo.Contains(keyWord) || e.CardNo.Contains(keyWord) || e.Mobile.Contains(keyWord) || e.GiftName.Contains(keyWord) || e.GiftNo.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (couponType == CouponType.KouBeiCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == CouponType.KouBeiCoupon));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType != CouponType.KouBeiCoupon));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == payType));
            }
            if (GiftCategoryID.HasValue && GiftCategoryID > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            var orderBy = Sort.Descending(c => c.ID);
            var list = await GetListAsync(filter, sort: orderBy);
            var count = await CountAsync(filter);
            return new Tuple<long, List<GiftOrder>>(count, list);

        }
        /// <summary>
        /// 更新订单状态
        /// </summary>
        /// <returns></returns>
        public async Task<GiftOrder> UpdateGiftOrderStatus(GiftOrder order)
        {
            var updator = Builders<GiftOrder>.Update.Set(e => e.Status, order.Status)
                .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus)
                 .Set(e => e.PayStatus, order.PayStatus)
                .Set(e => e.SendCouponStatus, order.SendCouponStatus)
                .Set(e => e.ThirdVCode, order.ThirdVCode).Set(e => e.UpdateTime, DateTime.Now)
                .Set(e => e.CouponList, order.CouponList).Set(e => e.CouponSendList, order.CouponSendList)
                .Set(e=>e.DiscountDeductStatus,order.DiscountDeductStatus);
            if (order.CouponExpiredMaxTime.HasValue) {
                updator = updator.Set(x => x.CouponExpiredMaxTime, order.CouponExpiredMaxTime);
            }
            return await FindOneAndUpdateAsync(Filter.Where(e => e.ID == order.ID), updator);
        }
        /// <summary>
        ///获取订单数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> getGiftOrderCount(long mallId,long userId) {

            return await CountAsync(Filter.Where(e => e.MallID == mallId && e.UID == userId && e.Status == OrderStatus.Success));
        }
        /// <summary>
        /// 获取订单笔数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public async Task<long> GetLimitCount(long id,Tuple<DateTime?, DateTime?> time) {
            return Database.GetCollection<GiftOrder>("GiftOrder").AsQueryable().Where(x => x.GiftID == id &&
                (x.Status == OrderStatus.Success || x.Status == OrderStatus.UnPay || x.Status == OrderStatus.UnPay || x.Status == OrderStatus.Payed) && x.CreateTime >= time.Item1 && x.CreateTime < time.Item2).Sum(x => x.RealCount);
        }

        #region 退款库存
        /// <summary>
        /// 更新退款数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<GiftOrder> UpdateHasRefund(long mallId, long id, bool isHasRefund)
        {
            var updator = Builders<GiftOrder>.Update.Set(e => e.IsHasRefund, isHasRefund);
            return await FindOneAndUpdateAsync(Filter.Where(e => e.MallID == mallId && e.ID == id), updator);
        }
        /// <summary>
        /// 更新退款数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<GiftOrder> UpdateRefundCount(long mallId,long id, int count,bool? isHasRefund) {
            var updator = Builders<GiftOrder>.Update.Inc(e => e.RefundCount, count);
            return await FindOneAndUpdateAsync(Filter.Where(e => e.MallID == mallId && e.ID == id), updator);
        }

        /// <summary>
        /// 更新退款数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<GiftOrder> UpdateRefundAmountAndBonus(long mallId, long id, GiftRefundOrder order)
        {
            var updator = Builders<GiftOrder>.Update.Inc(e => e.RefundBonus, order.RefundBonus).Inc(e => e.RefundAmount, order.RefundAmount).Inc(e=>e.RefundDiscountMoney,order.RefundDiscountMoney);
            return await FindOneAndUpdateAsync(Filter.Where(e => e.MallID == mallId && e.ID == id), updator);
        }
        #endregion

        #region 获取随意退的券
        public async Task<List<GiftOrder>> Automatic()
        {
            var endTime = DateTime.Now;
            var startTime = endTime.AddHours(-24);
            FilterDefinition<GiftOrder> filter = new BsonDocumentFilterDefinition<GiftOrder>(
  new BsonDocument(
    "$expr", new BsonDocument(
      "$gt", new BsonArray
      {
        "$RealCount", "$RefundCount"
      })));
            filter = Filter.And(filter, Filter.Where(e => e.IsRefund && e.RefundInfo != null
            && e.RefundInfo.IsExpireAutoRefund && e.Status == OrderStatus.Success && e.CouponExpiredMaxTime != null && e.CouponExpiredMaxTime > startTime && e.CouponExpiredMaxTime < endTime&&!e.NoExpireAutoRefund));
            var orderBy = Sort.Ascending(c => c.CouponExpiredMaxTime);
            return await GetListAsync(filter, sort: orderBy, limit: 100, skip: 0);
        }


        public async Task<List<GiftOrder>> Automatic(DateTime endTime,long mallId)
        {
            var startTime = endTime.AddHours(-24);
            FilterDefinition<GiftOrder> filter = new BsonDocumentFilterDefinition<GiftOrder>(
  new BsonDocument(
    "$expr", new BsonDocument(
      "$gt", new BsonArray
      {
        "$RealCount", "$RefundCount"
      })));
            filter = Filter.And(filter, Filter.Where(e =>e.MallID== mallId&& e.IsRefund && e.RefundInfo != null
            && e.RefundInfo.IsExpireAutoRefund && e.Status == OrderStatus.Success && e.CouponExpiredMaxTime != null && e.CouponExpiredMaxTime > startTime && e.CouponExpiredMaxTime < endTime && !e.NoExpireAutoRefund));
            var orderBy = Sort.Ascending(c => c.CouponExpiredMaxTime);
            return await GetListAsync(filter, sort: orderBy, limit: 100, skip: 0);
        }
        /// <summary>
        /// 更新不执行过期自动退状态
        /// </summary>
        /// <returns></returns>
        public async Task<GiftOrder> UpdateNoExpireAutoRefund(long mallId,long id,bool noExpireAutoRefund) {
            var updator = Builders<GiftOrder>.Update.Set(e => e.NoExpireAutoRefund, noExpireAutoRefund);
            return await FindOneAndUpdateAsync(Filter.Where(e => e.MallID == mallId && e.ID == id), updator);
        }
        #endregion

        /// <summary>
        /// 更新 快递信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public  async Task<bool> UpdateExpressInfo(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e => e.ShipStatus, order.ShipStatus)
                .Set(e => e.ExpressCompany, order.ExpressCompany).Set(e => e.TrackingNumber, order.TrackingNumber).Set(e => e.ExpressCode, order.ExpressCode)
                .Set(e => e.ExpressTime, order.ExpressTime);
            return await FindOneAndUpdateAsync(filter, updator) != null;
        }


        /// <summary>
        /// 查询礼品订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<GiftOrder>> GetList(long mallID, long? GID, DateTime? startTime, DateTime? endTime,
            int pageSize,long pageingId,long? orderId)
        {
            var filter = Filter.Where(e => e.MallID == mallID&&e.ID> pageingId&&e.Status== OrderStatus.Success);
            if (orderId.HasValue & orderId > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ID == orderId));
            }
            if (GID.HasValue&GID>0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftID == GID));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime));
            }
            var orderBy = Sort.Ascending(c => c.ID);
            var list = await GetListAsync(filter, sort: orderBy, limit: pageSize);
            return list;
        }


        #region 导出
        /// <summary>
        /// 获取订单列表数据不分页
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrder>> GetListByExport(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord,
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null, long? GiftCategoryID = null, bool? IsMPGift = null, string orderNo = "", string cardNo = "", string mobile = "", List<long> giftIds = null, long minId=0,long maxId=0)
        {
            var filter = Filter.Where(e => e.MallID == mallID&& e.ID > minId&&e.ID<=maxId);
            if (GID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftID == GID));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftIds != null && giftIds.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => giftIds.Contains(e.GiftID)));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo==keyWord || e.CardNo==keyWord || e.Mobile==keyWord || e.GiftName.Contains(keyWord) || e.GiftNo==keyWord));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (couponType == CouponType.KouBeiCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == CouponType.KouBeiCoupon));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType != CouponType.KouBeiCoupon));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == payType));
            }
            if (GiftCategoryID.HasValue && GiftCategoryID > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            var orderBy = Sort.Descending(c => c.ID);
            return  await GetListAsync(filter, sort: orderBy);
        }

        /// <summary>
        /// 获取导出的最大id和最小id
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetExportMinIdAndMaxId(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord,
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null, long? GiftCategoryID = null, bool? IsMPGift = null, string orderNo = "", string cardNo = "", string mobile = "", List<long> giftIds = null) {
            var filter = Filter.Where(e => e.MallID == mallID);

            if (GID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftID == GID));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftIds != null && giftIds.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => giftIds.Contains(e.GiftID)));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == keyWord || e.CardNo == keyWord || e.Mobile == keyWord || e.GiftName.Contains(keyWord) || e.GiftNo == keyWord));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (couponType == CouponType.KouBeiCoupon)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == CouponType.KouBeiCoupon));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType != CouponType.KouBeiCoupon));
            }
            if (payType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == payType));
            }
            if (GiftCategoryID.HasValue && GiftCategoryID > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            var maxList=await GetListAsync(filter, sort: Sort.Descending(c => c.CreateTime),limit:50);
            var maxItem= maxList?.OrderByDescending(c => c.ID)?.FirstOrDefault();
            if (maxItem==null) {
                return new Tuple<long, long>(0, 0);
            }
            var minList = await GetListAsync(filter, sort: Sort.Ascending(c => c.CreateTime), limit: 50);
            var minItem = minList?.OrderBy(c => c.ID)?.FirstOrDefault();
            return new Tuple<long, long>(minItem.ID, maxItem.ID);
        }
        #endregion
    }
}
