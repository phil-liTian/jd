using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    /// <summary>
    /// 订单过期
    /// </summary>
    class ActivityOrderExpireTaskService
    {

        #region 仓储
        /// <summary>
        /// 活动
        /// </summary>
        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        /// <summary>
        /// 报名
        /// </summary>
        private static PromotionSignRepo promotionSignRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }
        /// <summary>
        /// 任务
        /// </summary>
        private static PromotionTaskRepo taskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionTaskRepo>();
            }
        }

        /// <summary>
        /// 退单
        /// </summary>
        private static PromotionRefundOrderRepo refundOrderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRefundOrderRepo>();
            }
        }

        /// <summary>
        /// 退单Log
        /// </summary>
        private static PromotionRefundOrderLogRepo refundOrderLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRefundOrderLogRepo>();
            }
        }

        /// <summary>
        /// 订单
        /// </summary>
        private static PromotionOrderRepo orderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderRepo>();
            }
        }

        /// <summary>
        /// 订单日志
        /// </summary>
        private static PromotionOrderLogRepo orderlogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderLogRepo>();
            }
        }
        #endregion

        #region 执行订单过期Job
        /// <summary>
        /// 执行订单过期Job
        /// </summary>
        /// <returns></returns>
        public static async Task ExcuteExpireJob()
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
                    await InsertTask(promotion: promotionEn, order: orderEn, refundOrderNo:refundOrderNo, tryCount: 3);
                    #endregion
                }
            }
        }
        #endregion


        #region 任务，日志

        #region 插入任务
        /// <summary>
        /// 插入任务
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        private static async Task InsertTask(Promotion promotion, PromotionOrder order,string refundOrderNo, int tryCount = 3)
        {
            Entity.PromotionTask proTask = new Entity.PromotionTask();
            proTask.TaskNo = refundOrderNo;// Mc.Util.GUDIHelper.GetBy32();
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
            if (promotion.PayType == PromotionPayType.AllBonus)
            {
                proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退积分+退库存";
            }
            else if (promotion.PayType == PromotionPayType.AllMoney)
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
            else if (promotion.PayType == PromotionPayType.Mixed)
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
                    proTask.ActionType =  ActionType.RefundBonus | ActionType.RefundStock;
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
        private static async Task InsertOrderLog(PromotionOrder order)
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
        private static async Task RefundLog(Promotion promotion, PromotionOrder order,string refundOrderNo)
        {
            //超时退 增加订单日志

            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;// IdBuilder.CreateRefundOrderId(order.UserID);// Mc.Util.GUDIHelper.GetBy32();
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
            
            if ((promotion.PayType == PromotionPayType.AllMoney && order.PayStatus != PromotionPayState.PaySuccess) || promotion.PayType == PromotionPayType.Free)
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

        #endregion

    }
}
