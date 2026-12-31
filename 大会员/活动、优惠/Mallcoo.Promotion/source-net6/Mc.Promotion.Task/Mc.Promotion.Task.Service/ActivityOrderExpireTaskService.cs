using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 过期退
    /// </summary>
    public class ActivityOrderExpireTaskService
    {
        #region 仓储与构造

        private PromotionOrderRepo orderRepo;
        private PromotionRepo promotionRepo;
        private PromotionRefundOrderLogRepo refundOrderLogRepo;
        private PromotionOrderLogRepo orderlogRepo;
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionTaskRepo taskRepo;
        public ActivityOrderExpireTaskService(PromotionOrderRepo orderRepo, PromotionRepo promotionRepo,
            PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionOrderLogRepo orderlogRepo, PromotionRefundOrderRepo refundOrderRepo, PromotionTaskRepo taskRepo)
        {
            this.orderRepo = orderRepo;
            this.promotionRepo = promotionRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.orderlogRepo = orderlogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.taskRepo = taskRepo;
        }
        #endregion

        #region 执行过期退方法
        /// <summary>
        /// 执行过期退
        /// </summary>
        /// <returns></returns>
        public async Task ExcuteExpireJob()
        {
            var orderEn = await orderRepo.GetExpireOrder();
            if (orderEn != null)
            {
                var promotionEn = await promotionRepo.GetAsync(id: orderEn.PromotionID);
                if (promotionEn != null)
                {
                    var refundOrderNo = IdBuilder.CreateRefundOrderId(orderEn.UserID);
                    #region  增加任务以及退单
                    await RefundLog(promotion: promotionEn, order: orderEn, refundOrderNo: refundOrderNo);
                    await InsertOrderLog(order: orderEn);
                    await InsertTask(promotion: promotionEn, order: orderEn, refundOrderNo: refundOrderNo, tryCount: 3, isRefundStockPlusCoupon: orderEn.IsRefundStock);
                    #endregion
                }
            }
        }
        #endregion

        #region 插入任务
        /// <summary>
        /// 插入任务
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        private async Task InsertTask(Mc.Mall.Entity.Promotion promotion, PromotionOrder order, string refundOrderNo, int tryCount = 3,bool isRefundStockPlusCoupon = false)
        {
            PromotionTask proTask = new PromotionTask();
            proTask.TaskNo = refundOrderNo;
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = order.SignID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.IsExpire = true;
            proTask.RetryOverCount = tryCount;
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.ActionType = ActionType.None;
            proTask.IsRefundStock = isRefundStockPlusCoupon;
            proTask.Desc = "自动过期";
            if (order.PayType == PromotionPayType.AllBonus)
            {
                proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退积分+退库存";
            }
            else if (order.PayType == PromotionPayType.AllMoney)
            {
                if (order.PayStatus == PromotionPayState.PaySuccess)
                {
                    proTask.ActionType = ActionType.RefundAmount | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退钱+退库存";
                }
                else
                {
                    //进入这里表示没有支付过，需要订单的支付状态更改为已退款
                    proTask.ActionType = ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退库存"; await orderRepo.ModifyOrderStatus(id: order.ID, type: 2, payCenterOrderID: order.PayCenterOrderID, payChannel: order.PayChannel, payStatus: PromotionPayState.IsCancel);
                }
            }
            else if (order.PayType == PromotionPayType.Mixed)
            {
                if (order.PayStatus == PromotionPayState.PaySuccess)
                {
                    proTask.ActionType = ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退钱+退积分+退库存";
                }
                else
                {
                    //进入这里表示没有支付过，需要订单的支付状态更改为已退款
                    await orderRepo.ModifyOrderStatus(id: order.ID, type: 2, payCenterOrderID: order.PayCenterOrderID, payChannel: order.PayChannel, payStatus: PromotionPayState.IsCancel);
                    proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退积分+退库存";
                }
            }
            else
            {
                proTask.ActionType = ActionType.RefundStock;
                proTask.ActionTypeDesc = "退库存";
            }

            await taskRepo.InsertAsync(proTask);

        }
        #endregion

        #region 增加订单日志
        /// <summary>
        /// 超时
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task InsertOrderLog(PromotionOrder order)
        {
            PromotionOrderLog orderLog = new PromotionOrderLog();
            orderLog.BonusStatusNew = order.BonusStatus;
            orderLog.BonusStatusOld = order.BonusStatus;
            orderLog.OperateDesc = "系统任务-->用户支付超时";
            orderLog.OrderNo = order.OrderNo;
            orderLog.OrderStatusNew = order.OrderStatus;
            orderLog.OrderStatusOld = order.OrderStatus;
            orderLog.PayCenterOrderID = order.PayCenterOrderID;
            orderLog.PayStateNew = order.PayStatus;
            orderLog.PayStateOld = order.PayStatus;
            orderLog.PromotionID = order.PromotionID;
            orderLog.PromotionName = order.PromotionName;
            orderLog.SessionID = order.SessionID;
            orderLog.UserID = order.UserID;
            await orderlogRepo.InsertAsync(orderLog);
        }
        #endregion

        #region 增加退单日志
        /// <summary>
        /// 增加退单日志
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task RefundLog(Mc.Mall.Entity.Promotion promotion, PromotionOrder order, string refundOrderNo)
        {
            //超时退 增加订单日志

            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
            refundOrder.UserName = order.UserName;
            refundOrder.Mobile = order.Mobile;
            refundOrder.Bonus = order.Bonus;
            refundOrder.Amount = order.Amount;
            refundOrder.PayType = order.PayType;
            refundOrder.Updator = "系统任务";
            refundOrder.Reason = "订单超时";
            refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.BonusStatus = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.RefundStatus = PromotionPayState.Refunding;
            }

            if ((order.PayType == PromotionPayType.AllMoney && order.PayStatus != PromotionPayState.PaySuccess) || order.PayType == PromotionPayType.Free)
            {
                refundOrder.IsRefundStock = true;
            }
            else
            {
                refundOrder.IsRefundStock = false;
            }

            await refundOrderRepo.InsertAsync(refundOrder);

            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.OperateDesc = "系统任务-->订单超时开始退还操作";
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.BonusStatusNew = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrderLog.RefundStatusNew = PromotionPayState.Refunding;
            }
            await refundOrderLogRepo.InsertAsync(refundOrderLog);
        }

        #endregion

    }
}
