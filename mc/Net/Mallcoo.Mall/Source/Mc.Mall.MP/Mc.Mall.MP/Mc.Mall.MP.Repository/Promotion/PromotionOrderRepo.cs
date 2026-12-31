using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.PayCenter.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PromotionOrderRepo : MallSPBaseRepository_Mongo<PromotionOrder, long>
    {

        public async Task<List<PromotionOrder>> GetList(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, 
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null,
          string jsFunc = "", int pageIndex = 1, int pageSize = 10, PromotionRefundStatus? promotionRefundStatus =null, int organizer = 0, string organizerName = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName,promotionCouponStatus,promotionRefundStatus: promotionRefundStatus,organizer:organizer,organizerName:organizerName);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return list;
        }

        
        public async Task<long> GetCount(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, 
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null, int organizer = 0, string organizerName = "")

        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName, promotionCouponStatus,promotionRefundStatus:promotionRefundStatus, organizer: organizer, organizerName: organizerName);
            long count = await CountAsync(filter);

            return count;
        }


       
        public FilterDefinition<PromotionOrder> GetFilter(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, 
         long? promotionID =null , string promotionName = "",PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null, 
         int organizer = 0, string organizerName = "")

        {
            List<FilterDefinition<PromotionOrder>> filterList = new List<FilterDefinition<PromotionOrder>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID==mallID.Value));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filterList.Add(Filter.Where(x => x.OrderNo == orderNo || x.ParentOrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            if (promotionPayChanel.HasValue)
            {
                filterList.Add(Filter.Where(x => x.PayChannel == promotionPayChanel.Value));
            }
            if (promotionOrderStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.OrderStatus == promotionOrderStatus.Value));
            }
            if (promotionSignStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.SignStatus == promotionSignStatus.Value));
            }
            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.PromotionID == promotionID.Value));
            }
            if (!string.IsNullOrEmpty(promotionName))
            {
                filterList.Add(Filter.Where(x => x.PromotionName == promotionName));
            }
            if (promotionCouponStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CouponStatus == promotionCouponStatus.Value));
            }
            if(promotionRefundStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.RefundStatus, promotionRefundStatus.Value));
            }
            if(organizer > 0)
            {
                if(organizer == 1)
                {
                    // 商场
                    filterList.Add(Filter.Ne(x => x.IsMerchantCreation, true));
                }
                else if(organizer == 2)
                {
                    //商户
                    filterList.Add(Filter.Eq(x => x.IsMerchantCreation, true));
                }
            }
            if (!string.IsNullOrEmpty(organizerName))
            {
                filterList.Add(Filter.Where(x => x.ShopName.Contains(organizerName) || x.MallName.Contains(organizerName)));
            }
            filterList.Add(Filter.Ne(x => x.IsShow, 2));

            return Filter.And(filterList);
        }

        #region 订单操作(补券、退钱、退积分、退库存)
        /// <summary>
        /// 订单操作(补券、退钱、退积分、退库存)
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="type">什么情况下的退钱退积分(1:发券失败；2:其他情况(退钱退积分3次都失败))</param>
        /// <param name="modifies">修改项（1:发券；2:退钱；3:退积分；4:退库存）</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionOrder, PromotionOrderLog>> RetreatOrReplenishOrder(long orderID, int type,int modifies)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), orderID) ;
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            var operateDesc = string.Empty;

            #region 什么情况下发生的事件
            switch (type)
            {
                case 1:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.OrderStatus),PromotionOrderStatus.Payed) & Filter.Eq(nameof(PromotionOrder.CouponStatus), PromotionCouponStatus.SendFaile);                    
                    break;
                default:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.AuditFaile);
                    break;
            }
            #endregion

            #region 判断修改项
            switch (modifies)
            {
                case 1:
                    //update = update.Set(nameof(PromotionOrder.CouponStatus), PromotionCouponStatus.None);
                    //发券失败   不管是发券还是退钱退积分退库存  都需要把发券状态改为发券中防止多次执行
                    update = update.Set(nameof(PromotionOrder.CouponStatus), PromotionCouponStatus.Sending);
                    operateDesc = "补券-->发券状态【发券中】";
                    break;
                case 2:                    
                    update = update.Set(nameof(PromotionOrder.PayStatus), PromotionPayState.Refunding);
                    operateDesc = "退钱-->支付状态【退款中】";
                    if (type == 1)
                    {
                        update = update.Set(nameof(PromotionOrder.CouponStatus), PromotionCouponStatus.None);
                        filter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.PaySuccess);
                        operateDesc = operateDesc+ "，发券状态【待发券】";
                    }
                    else
                    {
                        filter = filter & Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.RefundFaile);
                    }
                    break;
                case 3:
                    update = update.Set(nameof(PromotionOrder.BonusStatus),PromotionBonusStatus.None);
                    operateDesc = "退钱-->积分状态【待退积分】";
                    if (type == 1)
                    {
                        update = update.Set(nameof(PromotionOrder.CouponStatus), PromotionCouponStatus.None);
                        filter = filter & Filter.Eq(nameof(PromotionOrder.BonusStatus), PromotionBonusStatus.DeductingSuccess);
                        operateDesc = operateDesc + "，发券状态【待发券】";
                    }
                    else
                    {
                        filter = filter & Filter.Eq(nameof(PromotionOrder.BonusStatus), PromotionBonusStatus.ReturnFaile);
                    }
                    break;
                case 4:
                    filter = filter & Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.AuditFaile);
                    //退库存只有在免费且发券失败的情况下出现
                    operateDesc = "退库存-->待退库存";
                    break;
                default:
                    break;
            }
            #endregion

            var promotionOrderEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (promotionOrderEn != null && promotionOrderEn.ID > 0)
            {
                //修改成功
                var orderLog = GetOrderLogData(order: promotionOrderEn, operateDesc: operateDesc);
                return new Tuple<PromotionOrder, PromotionOrderLog>(promotionOrderEn, orderLog);
            }
            else
            {
                //修改失败
                return new Tuple<PromotionOrder, PromotionOrderLog>(null, null);
            }
        }
        #endregion

        #region 订单log包装
        /// <summary>
        /// 订单日志
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <param name="operateDesc">修改描述</param>
        /// <returns></returns>
        private PromotionOrderLog GetOrderLogData(PromotionOrder order,string operateDesc)
        {
            return new PromotionOrderLog() {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                OrderStatusNew = order.OrderStatus,
                PayStateOld = order.PayStatus,
                PayStateNew = order.PayStatus,
                BonusStatusOld = order.BonusStatus,
                BonusStatusNew = order.BonusStatus,
                OperateDesc = operateDesc
            };
        }
        #endregion

        #region 根据父类单号查询已退订的子订单数量
        /// <summary>
        /// 根据父类订单查询已退订的子订单数量
        /// </summary>
        /// <param name="parentOrderNo">父订单号</param>
        /// <returns></returns>
        public async Task<long> GetResetOrderCount(string parentOrderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ParentOrderNo, parentOrderNo),
                                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignFaile),
                                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                );
            return await base.CountAsync(filter: filter);
        }
        /// <summary>
        /// 根据订单号查询数据
        /// </summary>
        /// <param name="orderNo">订单号</param>
        /// <returns></returns>
        public async Task<PromotionOrder> GetOrderByOrderNo(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo, orderNo);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 获取订单数据
        /// <summary>
        /// 获取订单数据
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="activityId">活动ID</param>
        /// <returns></returns>
        public Task<PromotionOrder> GetOrderData(long orderId, long activityId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.PromotionID, activityId)
                );
            var projection = Projection.Include(x => x.SessionID)
                                       .Include(x => x.OrderStatus)
                                       .Include(x => x.ID)
                                       .Include(x => x.RefundStatus)
                                       .Include(x => x.OrderNo)
                                       .Include(x => x.PayCenterOrderID)
                                       .Include(x => x.PromotionID)
                                       .Include(x => x.SignID)
                                       .Include(x => x.OrderNo)
                                       .Include(x => x.UserID)
                                       .Include(x => x.UserName)
                                       .Include(x => x.Mobile)
                                       .Include(x => x.Bonus)
                                       .Include(x => x.MallID)
                                       .Include(x => x.RefundTaskNo)
                                       .Include(x => x.Amount)
                                       .Include(x => x.PayType);
            return base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 把待审核状态改为未退款
        /// <summary>
        /// 把待审核状态改为未退款
        /// </summary>
        /// <param name="orderId">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyAuditRefundStatus(long orderId,string reason)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                               .Set(x => x.IsRefundRejection, true)
                               .Set(x => x.RefundReason, reason);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 把待审核状改为退款中
        /// <summary>
        /// 把待审核状态改为退款中
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task<PromotionOrder> AuditSuccess(long orderId, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunding)
                               .Set(x => x.RefundTaskNo, refundTaskNo);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 查询是否有可以导出的数据
        public async Task<bool> IsExists(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null,
          string jsFunc = "", PromotionRefundStatus? promotionRefundStatus = null)
        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName, promotionCouponStatus, promotionRefundStatus: promotionRefundStatus);
            return await base.ExistsAsync(filter: filter);

        }
        public async Task<long> IsExistsCount(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null,
          string jsFunc = "", PromotionRefundStatus? promotionRefundStatus = null)
        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName, promotionCouponStatus,promotionRefundStatus: promotionRefundStatus);
            return await base.CountAsync(filter: filter);

        }
        #endregion

        #region  修改订单的手动审核通过时间
        /// <summary>
        /// 修改订单的手动审核通过时间
        /// </summary>
        /// <param name="orderID">编号</param>
        /// <returns></returns>
        public async Task ModifyOrderAuditTime(long orderID)
        {
            var filter = Filter.Eq(x => x.ID,orderID);
            var update = Update.Set(x => x.SignAuditPassTime,DateTime.Now);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询订单数据
        /// <summary>
        /// 查询订单数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionId">活动ID</param>
        /// <param name="signIdList">报名ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderListBySignIdList(long mallID,long promotionId,List<long> signIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PromotionID,promotionId),
                                Filter.In(x => x.SignID,signIdList)
                );
            var projection = Projection.Include(x => x.SignID).Include(x => x.RealName).Include(x => x.IDCard);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 根据订单编号查询
        public async Task<PromotionOrder> GetByOrderNo(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo,orderNo);
            return await base.GetAsync(filter);
        }
        #endregion


        #region 把待退款状态改为退款中
        /// <summary>
        /// 把待退款状态改为排队中
        /// </summary>
        /// <param name="orderId">订单状态</param>
        /// <returns></returns>
        public async Task<PromotionOrder> ModifyRefundStatus(long orderId, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderId),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.NotRefund)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunding)
                               .Set(x => x.RefundTaskNo, refundTaskNo)
                               .Set(x => x.RefundApplyTime, DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 修改用户数据 -- 恒隆集团刷数据
        public async Task UpdateUserID(long oldUserID, long newUserID)
        {
            var filter = Filter.Eq(x => x.UserID, oldUserID);
            var update = Update.Set(x => x.UserID, newUserID);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 审核驳回增加驳回原因
        /// <summary>
        /// 审核驳回增加驳回原因
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="actID">活动ID</param>
        /// <param name="remark">驳回原因</param>
        /// <returns></returns>
        public async Task SetRefundRemark(long orderId,long mallID,long actID,string remark)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,orderId),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Eq(x => x.MallID,mallID)
                );
            var update = Update.Set(x => x.AuditRefundRemark, remark);
            await base.UpdateOneAsync(filter:filter,update:update);
        }
        #endregion
    }
}
