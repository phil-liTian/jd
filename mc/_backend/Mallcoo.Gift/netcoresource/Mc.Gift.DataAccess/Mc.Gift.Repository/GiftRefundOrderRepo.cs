using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using MongoDB.Driver;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class GiftRefundOrderRepo : GiftBaseRepository_Mongo<GiftRefundOrder, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftRefundOrderRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="Status"></param>
        /// <returns></returns>
        public async Task<GiftRefundOrder> UpdateStatus(long mallId, long id, RefundOrderStatus status, string refundReason = "",OperateInfo auditInfo=null, OperateInfo operateInfo = null,DateTime? refundTime=null)
        {
            var updator = Builders<GiftRefundOrder>.Update.Set(e => e.Status, status).Set(e => e.UpdateTime, DateTime.Now);
            if (!string.IsNullOrEmpty(refundReason))
            {
                updator = updator.Set(e => e.RefundReason, refundReason);
            }
            if (auditInfo!=null) {
                updator = updator.Set(e => e.AuditInfo, auditInfo);
            }
            if (auditInfo != null)
            {
                updator = updator.Set(e => e.OperateInfo, operateInfo);
            }
            if (refundTime!=null) {
                updator = updator.Set(e => e.RefundTime, refundTime);
            }
            updator = updator.Set(e => e.ExecuteRefundTime, DateTime.Now);
            return await FindOneAndUpdateAsync(Filter.Where(e => e.MallID == mallId && e.ID == id), updator);
        }
        /// <summary>
        /// 根据订单id获取退单
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftRefundOrder>> GetRefundOrders(long mallId, List<long> orderIds)
        {
            return await GetListAsync(Filter.Where(e => e.MallID == mallId
            && orderIds.Contains(e.OrderId) && (e.Status == RefundOrderStatus.Auditing || e.Status == RefundOrderStatus.AuditReject || e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed)));
        }
        /// <summary>
        /// 获取待审核的退单数量
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetAuditingRefundOrderCount(long mallId)
        {
            var filter = Filter.Where(e => e.MallID == mallId && e.Status == RefundOrderStatus.Auditing);
            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 根据订单id获取退单
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftRefundOrder>> GetRefundOrders(long mallId, long orderId)
        {
            return await GetListAsync(Filter.Where(e => e.MallID == mallId
            &&e.OrderId== orderId && (e.Status == RefundOrderStatus.Auditing || e.Status == RefundOrderStatus.AuditReject || e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed)));
        }

        #region 后台接口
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
        public async Task<Tuple<long, List<GiftRefundOrder>>> GetList(long mallID,  DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e => e.MallID == mallID);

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
            if (refundStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime >= refundStartTime));
            }
            if (refundEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime < refundEndTime));
            }
            if (!string.IsNullOrEmpty(refundNo)) {
                filter = Filter.And(filter, Filter.Where(e => e.RefundNo == refundNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile)) {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftPayType.HasValue) {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == giftPayType));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            var orderBy = Sort.Descending(c => c.CreateTime);
            var list = await GetListAsync(filter, sort: orderBy, limit: pageSize, skip: (pageSize * (pageIndex - 1)));
            var count = await CountAsync(filter);
            return new Tuple<long, List<GiftRefundOrder>>(count, list);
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
        public async Task<List<GiftRefundOrder>> GetListNoPage(long mallID, DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status)
        {
            var filter = Filter.Where(e => e.MallID == mallID);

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
            if (refundStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime >= refundStartTime));
            }
            if (refundEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime < refundEndTime));
            }
            if (!string.IsNullOrEmpty(refundNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundNo == refundNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftPayType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == giftPayType));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            var orderBy = Sort.Descending(c => c.CreateTime);
            var list = await GetListAsync(filter, sort: orderBy);
            return list;
        }
        #endregion

        /// <summary>
        /// 根据订单id获取退单
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsHasRefund(long mallId, long orderId, long? ignoreId=null)
        {
            var filter = Filter.Where(e => e.MallID == mallId
            && orderId == e.OrderId && (e.Status == RefundOrderStatus.Auditing || e.Status == RefundOrderStatus.AuditReject || e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed));
            if (ignoreId.HasValue && ignoreId > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ID != ignoreId));
            }
            return await ExistsAsync(filter);
        }

        /// <summary>
        /// 需要执行退款的退单
        /// </summary>
        /// <returns></returns>
        public async Task<GiftRefundOrder> ExecuteRefundInfo()
        {
            var filter = Filter.Where(e => e.Status == RefundOrderStatus.WaitRefund&&(e.ReturnAmountStatus != ReturnStatus.CreateRefundOrder && e.ReturnAmountStatus != ReturnStatus.CreateRefundOrderFail));
            var orderBy = Sort.Ascending(c => c.ExecuteRefundTime);
            return await GetAsync(filter, sort: orderBy);
        }

        /// <summary>
        /// 根据订单id判断有没有退款单
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ExistsRefundOrders(long mallId, long  orderId)
        {
            return await ExistsAsync(Filter.Where(e => e.MallID == mallId
            && e.OrderId== orderId && (e.Status == RefundOrderStatus.Auditing || e.Status == RefundOrderStatus.AuditReject || e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed)));
        }

        /// <summary>
        /// 根据订单id获取退款成功的退单
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftRefundOrder>> GetRefundSuccessOrders(long mallId, List<long> orderIds)
        {
            return await GetListAsync(Filter.Where(e => e.MallID == mallId
            && orderIds.Contains(e.OrderId) && (e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed)));
        }

        #region 导出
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
        public async Task<List<GiftRefundOrder>> GetListByExport(long mallID, DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status, long minId = 0, long maxId = 0)
        {
            var filter = Filter.Where(e => e.MallID == mallID && e.ID > minId && e.ID <= maxId);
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
            if (refundStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime >= refundStartTime));
            }
            if (refundEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime < refundEndTime));
            }
            if (!string.IsNullOrEmpty(refundNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundNo == refundNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftPayType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == giftPayType));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            var orderBy = Sort.Descending(c => c.ID);
            return await GetListAsync(filter, sort: orderBy);
        }


        public async Task<Tuple<long, long>> GetExportMinIdAndMaxId(long mallID, DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status) {
            var filter = Filter.Where(e => e.MallID == mallID);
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
            if (refundStartTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime >= refundStartTime));
            }
            if (refundEndTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundTime < refundEndTime));
            }
            if (!string.IsNullOrEmpty(refundNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.RefundNo == refundNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (giftPayType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.GiftPayType == giftPayType));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status));
            }
            var maxList = await GetListAsync(filter, sort: Sort.Descending(c => c.CreateTime), limit: 50);
            var maxItem = maxList?.OrderByDescending(c => c.ID)?.FirstOrDefault();
            if (maxItem == null)
            {
                return new Tuple<long, long>(0, 0);
            }
            var minList = await GetListAsync(filter, sort: Sort.Ascending(c => c.CreateTime), limit: 50);
            var minItem = minList?.OrderBy(c => c.ID)?.FirstOrDefault();
            return new Tuple<long, long>(minItem.ID, maxItem.ID);
        }
        #endregion
    }
}
