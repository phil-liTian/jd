using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 订单
    /// </summary>
    public class PromotionOrderRepo : MallSPBaseRepository_Mongo<PromotionOrder, long>
    {

        #region 活动订单修改时配置订单log
        /// <summary>
        /// 活动订单修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；6:修改发券状态以及订单状态)</param>
        /// <param name="bonusStatus">积分状态</param>
        /// <param name="payCenterOrderID">支付订单编号</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payStatus">支付状态</param>
        /// <param name="couponStatus">发券状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <param name="signStatus">报名状态</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionOrderLog, bool>> ModifyOrderStatus(long id, int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            string payCenterOrderID = "", PayType payChannel = PayType.Mobile, PromotionPayState payStatus = PromotionPayState.None,
            PromotionCouponStatus couponStatus = PromotionCouponStatus.None, PromotionOrderStatus orderStatus = PromotionOrderStatus.None,
            PromotionSignStatus signStatus = PromotionSignStatus.None)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            switch (type)
            {
                case 1://积分
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus);
                    break;
                case 2://支付
                    update = update.Set(nameof(PromotionOrder.PayCenterOrderID), payCenterOrderID).Set(nameof(PromotionOrder.PayChannel), payChannel)
                                   .Set(nameof(PromotionOrder.PayStatus), payStatus);
                    if (payStatus == PromotionPayState.PaySuccess || payStatus == PromotionPayState.PayFaile)
                    {
                        update = update.Set(nameof(PromotionOrder.PayTime), DateTime.Now);
                    }
                    break;
                case 3://发券
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus);
                    break;
                case 4://订单状态
                    update = update.Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditFaile || orderStatus == PromotionOrderStatus.Expired)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    }
                    break;
                case 5://报名结果
                    break;
                case 6://发券状态与订单状态
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess).Set(x => x.DealComplateTime, DateTime.Now).Set(x => x.IsSign,true);
                    }
                    break;
                case 7:
                    //发券失败
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess);
                    }
                    break;
            }
            var orderEn = await base.GetAsync(id);
            var logEn = GetData(order: orderEn, type: type, bonusStatus: bonusStatus, payCenterOrderID: payCenterOrderID, payChannel: payChannel, payStatus: payStatus, orderStatus: orderStatus);

            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;

            return new Tuple<PromotionOrderLog, bool>(logEn, isSuccess);
        }

        #endregion

        #region 实体转换
        /// <summary>
        /// 增加订单日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；</param>
        /// <returns></returns>
        private PromotionOrderLog GetData(PromotionOrder order, int type, PromotionBonusStatus bonusStatus,
            string payCenterOrderID, PayType payChannel, PromotionPayState payStatus, PromotionOrderStatus orderStatus)
        {
            #region 
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
            };
            #endregion
            switch (type)
            {
                case 1:
                    orderLog.BonusStatusNew = bonusStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->退积分【{0}】", bonusStatus.Description());
                    break;
                case 2:
                    orderLog.PayStateNew = payStatus;
                    orderLog.PayCenterOrderID = payCenterOrderID;
                    orderLog.OperateDesc = string.Format("系统任务-->退金额【{0}】", payStatus.Description());
                    break;
                case 3:
                    orderLog.OperateDesc = "发券成功";
                    orderLog.OperateDesc = string.Format("系统任务-->发券成功");
                    break;
                case 4:
                    orderLog.OrderStatusNew = orderStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->操作完成,订单状态更改【{0}】", orderStatus.Description());
                    break;
                case 5:
                    break;
                case 6:
                    orderLog.OrderStatusNew = orderStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->发券成功，订单状态更改为交易成功");
                    break;
                case 7:
                    //发券失败
                    orderLog.OrderStatusNew = orderStatus;
                    orderLog.OperateDesc = string.Format("系统任务-->发券失败，订单状态更改为交易成功");
                    break;
            }
            return orderLog;
        }
        #endregion

        #region 活动订单修改

        public async Task<Tuple<PromotionOrderLog, bool>> ModifyStatus(long id, int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None
            , PromotionOrderStatus orderStatus = PromotionOrderStatus.None, PromotionSignStatus signStatus = PromotionSignStatus.None)
        {
            var order = await base.GetAsync(id);

            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            var desc = "";
            switch (type)
            {
                case 1: //积分+订单
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus)
                        .Set(nameof(PromotionOrder.SignStatus), signStatus);
                    desc = string.Format("系统任务-->订单:{0},退积分失败,积分状态更改为:{1},订单状态更改为:{2}", order.OrderNo, bonusStatus.Description(), orderStatus.Description());
                    break;
            }

            #region 日志

            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
                OperateDesc = desc
            };
            #endregion

            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;

            return new Tuple<PromotionOrderLog, bool>(orderLog, isSuccess);
        }

        #endregion

        #region 通过订单号查询订单
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="promotionIdList">通过活动ID集合</param>
        /// <returns></returns>
        public async Task<PromotionOrder> GetOrderByOrderNo(string orderNo)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.OrderNo), orderNo);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 查询退订单的数量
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
            return await base.CountAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 查询过期数据
        /// <summary>
        /// 查询过期数据
        /// </summary>
        /// <returns></returns>
        public async Task<PromotionOrder> GetExpireOrder()
        {
            //订单状态已支付说明 已经只差发券了 不予过期退
            var filter = Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Unpay) & Filter.Eq(nameof(PromotionOrder.RunStatus), 0)
                & Filter.Lt(nameof(PromotionOrder.ExpireTime), DateTime.Now);
            var sort = Sort.Descending(nameof(PromotionOrder.ID));
            var update = Update.Set(nameof(PromotionOrder.RunStatus), 1);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update, sort: sort);
        }

        #endregion

        #region 查询订单
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="promotionIdList">通过活动ID集合</param>
        /// <returns></returns>
        public async Task<List<PromotionOrder>> GetOrderList(List<long> promotionIdList)
        {
            var filter = Filter.In(nameof(PromotionOrder.PromotionID), promotionIdList) &
                Filter.Ne(x => x.IsParentOrder, 1) &
                Filter.Or(Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed),
                Filter.Eq(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.SubmitSuccess));
            return await base.GetListAsync(filter: filter);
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
        public async Task<List<PromotionOrder>> GetOrderListBySignIdList(long mallID, long promotionId, List<long> signIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.PromotionID, promotionId),
                                Filter.In(x => x.SignID, signIdList)
                );
            var projection = Projection.Include(x => x.SignID).Include(x => x.RealName).Include(x => x.IDCard);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion

        #region 更改订单状态
        /// <summary>
        /// 更改订单状态
        /// </summary>
        /// <param name="orderID">订单</param>
        /// <param name="refundTaskNo">任务管理编号</param>
        /// <returns></returns>
        public async Task<PromotionOrder> UpdateRefundOrder(long orderID, string refundTaskNo, bool isSearch = false)
        {
            var filter = Filter.Eq(x => x.ID, orderID);
            if (!isSearch)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.Refunding)
                    );
            }
            var update = Update.Set(x => x.RefundComplateTime, DateTime.Now);
            if (!isSearch)
            {
                update = update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunded)
                               .Set(x => x.RefundEndTime, DateTime.Now);
            }

            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        public async Task<PromotionOrder> UpdateRefundOrderFail(long orderID)
        {
            var filter = Filter.Eq(x => x.ID, orderID);
            var update = Update.Set(x => x.SignStatus, PromotionSignStatus.SignFaile)
                               .Set(x => x.OrderStatus, PromotionOrderStatus.AuditFaile);

            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 更改订单状态
        /// <summary>
        /// 更改订单状态
        /// </summary>
        /// <param name="orderID">订单</param>
        /// <param name="refundTaskNo">任务管理编号</param>
        /// <returns></returns>
        public async Task<PromotionOrder> GetRefundOrder(long orderID, string refundTaskNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderID),
                                Filter.Eq(x => x.RefundStatus, PromotionRefundStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunding)
                               .Set(x => x.RefundTaskNo, refundTaskNo);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 查询是否有可以导出的数据
        public async Task<long> SearchCount(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayType? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null)
        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName, promotionCouponStatus);
            return await base.CountAsync(filter: filter);

        }
        #endregion

        #region 查询可导出的记录数据
        public async Task<List<PromotionOrder>> GetExportOrderList(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
         PayType? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null,
         int pageIndex = 1, int pageSize = 10)

        {
            var filter = GetFilter(mallID, startTime, endTime, orderNo, mobile, promotionPayChanel, promotionOrderStatus, promotionSignStatus, promotionID, promotionName, promotionCouponStatus, promotionRefundStatus: promotionRefundStatus);

            return await base.GetListAsync(filter: filter, sort: Sort.Ascending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        #endregion

        #region 拼接查询条件
        public FilterDefinition<PromotionOrder> GetFilter(long? mallID, DateTime? startTime, DateTime? endTime, string orderNo = "", string mobile = "",
        PayType? promotionPayChanel = null, PromotionOrderStatus? promotionOrderStatus = null, PromotionSignStatus? promotionSignStatus = null,
         long? promotionID = null, string promotionName = "", PromotionCouponStatus? promotionCouponStatus = null, PromotionRefundStatus? promotionRefundStatus = null)

        {
            List<FilterDefinition<PromotionOrder>> filterList = new List<FilterDefinition<PromotionOrder>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID.Value));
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
            if (promotionPayChanel.HasValue && (int)promotionPayChanel.Value > 0)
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
            if (promotionRefundStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.RefundStatus, promotionRefundStatus.Value));
            }
            filterList.Add(Filter.Ne(x => x.IsShow, 2));

            return Filter.And(filterList);
        }
        #endregion

        #region 定制单退 修改订单状态
        /// <summary>
        /// 修改订单状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<PromotionOrder> CustomizedRefundBonusOrder(long orderId)
        {
            var filter = Filter.Eq(x => x.ID, orderId);
            var update = Update.Set(x => x.BonusStatus, PromotionBonusStatus.ReturnSuccess)
                               .Set(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                               .Set(x => x.SignStatus, PromotionSignStatus.SignFaile);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion


        #region 自动过期退款

        #region 查询是否有自动退款数据
        public async Task<bool> IsHasAutoExpiredOrder()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IsAutoExpiredRefund,true),
                                Filter.Eq(x => x.AutoExpiredStatus,0),
                                Filter.Lt(x => x.AutoExpiredTime,DateTime.Now)
                );
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 查询20条待处理的记录
        public async Task<List<PromotionOrder>> GetExpiredOrderList()
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.IsAutoExpiredRefund, true),
                                Filter.Eq(x => x.AutoExpiredStatus, 0),
                                Filter.Lt(x => x.AutoExpiredTime, DateTime.Now)
                );
            return await base.GetListAsync(filter: filter, limit: 20);
        }
        #endregion

        #region 更改
        public async Task<PromotionOrder> ModifyExpired(long orderID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,orderID),
                                Filter.Eq(x => x.AutoExpiredStatus, 0)
                );
            var update = Update.Set(x => x.AutoExpiredStatus, 1);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 更改
        public async Task<PromotionOrder> ModifyExpiredComplete(long orderID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, orderID),
                                Filter.Eq(x => x.AutoExpiredStatus, 1)
                );
            var update = Update.Set(x => x.AutoExpiredStatus, 2);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion
        #region 把待退款状态改为排队中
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
        #endregion

        #region 根据报名记录ID与商场ID查询
        /// <summary>
        /// 根据报名记录ID与商场ID查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="signID">报名ID</param>
        /// <returns></returns>
        public PromotionOrder GetOrderBySignID(long mallId,long signID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.SignID,signID),
                                Filter.Eq(x => x.MallID,mallId)
                );
            var projection = Projection.Include(x => x.SignID)
                                       .Include(x => x.ID)
                                       .Include(x => x.IsAutoExpiredRefund);
            return base.Get(filter:filter,projection:projection);
        }
        #endregion

        #region 修改订单对应的券是否已经核销
        /// <summary>
        /// 是否已核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <param name="signID"></param>
        /// <param name="isConsumed"></param>
        public void ModifyCouponUseState(long mallID,long actID,long signID,bool isConsumed)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.SignID,signID),
                                Filter.Eq(x => x.PromotionID,actID),
                                Filter.Eq(x => x.MallID,mallID)
                );
            if (!isConsumed)
            {
                // 撤销核销
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.IsConsumed,true)
                    );
            }
            var update = Update.Set(x => x.IsConsumed, isConsumed);
            base.UpdateOne(filter:filter,update:update);
        }

        #endregion

        #region 支付回调
        public async Task<PromotionOrder> ModifyOrderPayStatus(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(PromotionOrder.ID), id),
                                   Filter.Eq(nameof(PromotionOrder.RunStatus), 0),
                                   Filter.Eq(nameof(PromotionOrder.PayStatus), PromotionPayState.Watting));
            var update = Update.Set(nameof(PromotionOrder.OrderStatus), PromotionOrderStatus.Payed).Set(x => x.RunStatus, 1);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn;
        }
        #endregion

        #region 活动订单修改时配置订单log
        /// <summary>
        /// 活动订单修改
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；6:修改发券状态以及订单状态)</param>
        /// <param name="bonusStatus">积分状态</param>
        /// <param name="payCenterOrderID">支付订单编号</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payStatus">支付状态</param>
        /// <param name="couponStatus">发券状态</param>
        /// <param name="orderStatus">订单状态</param>
        /// <param name="signStatus">报名状态</param>
        /// <param name="isMultiSession">是否多场次</param>
        /// <returns></returns>
        public async Task<Tuple<PromotionOrderLog, bool>> ModifyOrderStatusByPay(long id, int type, PromotionBonusStatus bonusStatus = PromotionBonusStatus.None,
            string payCenterOrderID = "", PayType payChannel = PayType.NoSelect, PromotionPayState payStatus = PromotionPayState.None,
            PromotionCouponStatus couponStatus = PromotionCouponStatus.None, PromotionOrderStatus orderStatus = PromotionOrderStatus.None,
            PromotionSignStatus signStatus = PromotionSignStatus.None, DateTime? refundTime = null, bool isMultiSession = false, bool isSupportRefund = false)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            var update = Update.Set(nameof(PromotionOrder.UpdateTime), DateTime.Now);
            switch (type)
            {
                case 1://积分
                    update = update.Set(nameof(PromotionOrder.BonusStatus), bonusStatus);
                    break;
                case 2://支付
                    update = update.Set(nameof(PromotionOrder.PayCenterOrderID), payCenterOrderID).Set(nameof(PromotionOrder.PayChannel), payChannel)
                                   .Set(nameof(PromotionOrder.PayStatus), payStatus);
                    if (payStatus == PromotionPayState.PaySuccess || payStatus == PromotionPayState.PayFaile)
                    {
                        update = update.Set(nameof(PromotionOrder.PayTime), DateTime.Now);
                    }
                    if (payStatus == PromotionPayState.RefundFaile || payStatus == PromotionPayState.RefundSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.RefundTime), refundTime.Value);
                    }
                    if (payStatus == PromotionPayState.RefundSuccess)
                    {
                        if (isSupportRefund)
                        {
                            update = update.Set(x => x.RefundStatus, PromotionRefundStatus.Refunded);
                        }
                    }
                    break;
                case 3://发券
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus);
                    break;
                case 4://订单状态
                    update = update.Set(nameof(PromotionOrder.OrderStatus), orderStatus).Set(nameof(PromotionOrder.RunStatus), 0);
                    if (orderStatus == PromotionOrderStatus.AuditFaile)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignFaile);
                    }
                    break;
                case 5://报名结果
                    break;
                case 6://发券状态与订单状态
                    update = update.Set(nameof(PromotionOrder.CouponStatus), couponStatus).Set(nameof(PromotionOrder.OrderStatus), orderStatus);
                    if (orderStatus == PromotionOrderStatus.AuditSuccess)
                    {
                        update = update.Set(nameof(PromotionOrder.SignStatus), PromotionSignStatus.SignSuccess).Set(x => x.DealComplateTime, DateTime.Now).Set(x => x.IsSign,true);
                    }
                    break;
            }
            var orderEn = await base.GetAsync(id);
            bool isSuccess = await base.FindOneAndUpdateAsync(filter: filter, update: update) != null;
            try
            {
                if (orderEn == null || orderEn.ID < 1)
                {
                    orderEn = await base.GetAsync(id);
                }
                var logEn = GetPayData(order: orderEn, type: type, bonusStatus: bonusStatus, payCenterOrderID: payCenterOrderID, payChannel: payChannel, payStatus: payStatus, orderStatus: orderStatus, isMultiSession: isMultiSession);

                return new Tuple<PromotionOrderLog, bool>(logEn, isSuccess);
            }
            catch
            {
                return new Tuple<PromotionOrderLog, bool>(new PromotionOrderLog(), isSuccess);
            }
        }

        #endregion
        #region 支付回调实体转换
        #region 实体转换
        /// <summary>
        /// 增加订单日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="type">修改值(1:积分；2:支付；3:发券；4:订单状态；5:报名结果；</param>
        /// <returns></returns>
        private PromotionOrderLog GetPayData(PromotionOrder order, int type, PromotionBonusStatus bonusStatus,
            string payCenterOrderID, PayType payChannel, PromotionPayState payStatus,
            PromotionOrderStatus orderStatus, bool isMultiSession = false)
        {
            #region 
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = order.OrderNo,
                PayCenterOrderID = order.PayCenterOrderID,
                PromotionID = order.PromotionID,
                PromotionName = order.PromotionName,
                SessionID = order.SessionID,
                PayStateOld = order.PayStatus,
                UserID = order.UserID,
                OrderStatusOld = order.OrderStatus,
                BonusStatusOld = order.BonusStatus,
                CreateTime = DateTime.Now,
            };
            #endregion
            try
            {
                switch (type)
                {
                    case 1:
                        orderLog.BonusStatusNew = bonusStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->积分状态更改为{0}", bonusStatus.Description());
                        break;
                    case 2:
                        orderLog.PayStateNew = payStatus;
                        orderLog.PayCenterOrderID = payCenterOrderID;
                        if (payStatus == PromotionPayState.PaySuccess)
                        {
                            if (isMultiSession)
                            {
                                var _strFormat = string.Format("系统任务-->合单单号为:{0}的订单金额支付成功", order.OrderNo);
                                orderLog.OperateDesc = _strFormat;
                            }
                            else
                            {
                                var _strFormat = string.Format("系统任务-->订单号为:{0}的订单金额支付成功", order.OrderNo);
                                orderLog.OperateDesc = _strFormat;
                            }
                        }
                        else
                        {
                            orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单,支付状态更改为{1}", order.OrderNo, payStatus.Description());
                        }
                        break;
                    case 3:
                        orderLog.OperateDesc = "系统任务-->发券成功";
                        break;
                    case 4:
                        orderLog.OrderStatusNew = orderStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单,订单状态更改为{1}", order.OrderNo, orderStatus.Description());
                        break;
                    case 5:
                        break;
                    case 6:
                        orderLog.OrderStatusNew = orderStatus;
                        orderLog.OperateDesc = string.Format("系统任务-->订单号{0}的订单发券成功,订单状态更改为交易成功", order.OrderNo);
                        break;
                }
            }
            catch
            {

            }
            return orderLog;
        }
        #endregion

        #region 查询订单最新
        /// <summary>
        /// 查询订单最新
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<PromotionOrder> GetOrder(long orderID)
        {
            var filter = Filter.Eq(x => x.ID, orderID);
            var update = Update.Set(x => x.Desc, $"{orderID}");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 更改父类订单状态 改为隐藏
        /// <summary>
        /// 更改父类订单状态 改为隐藏
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <returns></returns>
        public async Task ParentOrderHide(long orderId)
        {
            var filter = Filter.Eq(x => x.ID, orderId);
            var update = Update.Set(x => x.IsShow, 2);
            await base.UpdateOneAsync(filter: filter, update: update);
        }

        #endregion

        #endregion

        #region 查询订单
        /// <summary>
        /// 根据ID查询订单
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Task<PromotionOrder> GetOrderByID(long id)
        {
            var filter = Filter.Eq(nameof(PromotionOrder.ID), id);
            return base.GetAsync(filter: filter);
        }
        #endregion
        public async Task<PromotionOrder> GetOrderByOrderNoByPay(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo, orderNo);
            var update = Update.Set(x => x.Desc, "");
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        /// <summary>
        /// 根据父类订单查询已退订的子订单数量
        /// </summary>
        /// <param name="parentOrderNo">父订单号</param>
        /// <returns></returns>
        public async Task<long> GetResetOrderCountByPay(string parentOrderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ParentOrderNo, parentOrderNo),
                                Filter.Eq(x => x.SignStatus, PromotionSignStatus.SignFaile),
                                Filter.Eq(x => x.OrderStatus, PromotionOrderStatus.AuditFaile)
                );
            return await base.CountAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
