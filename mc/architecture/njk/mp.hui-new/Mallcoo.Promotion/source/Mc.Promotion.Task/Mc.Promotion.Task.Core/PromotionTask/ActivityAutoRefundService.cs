using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 活动自动审核退款
    /// </summary>
    public class ActivityAutoRefundService
    {
        #region 仓储
        /// <summary>
        /// 退款任务
        /// </summary>
        private static ActivityRefundTaskRepo activityTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRefundTaskRepo>();
            }
        }
        /// <summary>
        /// 活动仓储
        /// </summary>
        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        /// <summary>
        /// 订单
        /// </summary>
        private static PromotionOrderRepo promotionOrderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderRepo>();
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
        #endregion

        /// <summary>
        /// 退款任务
        /// </summary>
        private static ActivityRefundTaskRepo refundTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRefundTaskRepo>();
            }
        }
        /// <summary>
        /// 订单日志
        /// </summary>
        private static PromotionOrderLogRepo promotionOrderLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderLogRepo>();
            }
        }
        /// <summary>
        /// 退单日志
        /// </summary>
        private static PromotionRefundOrderLogRepo promotionRefundOrderLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRefundOrderLogRepo>();
            }
        }
        #region 执行任务
        public static async System.Threading.Tasks.Task ExcuteJob()
        {
            #region 查询一条自动待退款的退单  自动通过 
            var refundOrderEn = await refundOrderRepo.AuditSuccess();
            if (refundOrderEn == null || refundOrderEn.ID < 1)
            {
                return;
            }
            #endregion

            #region 查询订单数据 更改订单状态
            var refundTaskNo = Service.PromotionTask.IdBuilder.CreateRefundTaskNo(refundOrderEn.UserID);
            var orderEn = await promotionOrderRepo.GetRefundOrder(orderID: refundOrderEn.OrderID, refundTaskNo: refundTaskNo);
            if (orderEn == null || orderEn.ID < 1)
                return;
            #endregion

            #region 查询活动数据
            var promotionEn = await promotionRepo.GetAsync(id: orderEn.PromotionID);
            #endregion

            #region 增加退款任务
            var refundTask = new ActivityRefundTask()
            {
                TaskNo = Service.PromotionTask.IdBuilder.CreateInitiativeRefundOrderId(refundOrderEn.UserID),
                OrderID = orderEn.ID,
                PromotionID = orderEn.PromotionID,
                SessionID = orderEn.SessionID,
                SignID = orderEn.SignID,
                UserID = orderEn.UserID,
                IsExpire = false,
                RefundTaskNo = refundTaskNo,
                TryCount = 3,
                RetryOverCount = 3,
                Status = PromotionTaskStatus.Queue,
                IsEmpower = orderEn.IsEmpower
            };
            if (refundOrderEn.PayType == PromotionPayType.AllBonus)
            {
                refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退券|退积分|退库存";
            }
            else if (refundOrderEn.PayType == PromotionPayType.AllMoney)
            {
                if (orderEn.ActualPayAmount > 0)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱|退库存";
                }
                else
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退库存";
                }
            }
            else if (refundOrderEn.PayType == PromotionPayType.Mixed)
            {
                if (orderEn.ActualPayAmount > 0)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱|退积分|退库存";
                }
                else
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退积分|退库存";
                }
                    
            }
            else if (refundOrderEn.PayType == PromotionPayType.Free)
            {
                refundTask.ActionType = ActionType.RefundStock;
                refundTask.ActionTypeDesc = "退库存";
            }
            await refundTaskRepo.InsertAsync(refundTask);
            #endregion

            #region 增加日志

            #region 订单日志记录
            var orderLog = new PromotionOrderLog()
            {
                OrderNo = orderEn.OrderNo,
                PayCenterOrderID = orderEn.PayCenterOrderID,
                PromotionID = orderEn.PromotionID,
                PromotionName = orderEn.PromotionName,
                SessionID = orderEn.SessionID,
                UserID = orderEn.UserID,
                OperateDesc = "自动操作-->到期自动审核通过"
            };
            await promotionOrderLogRepo.InsertAsync(orderLog);
            #endregion

            #region 退单处理、订单状态变更
            var refundOrderLog = new PromotionRefundOrderLog()
            {
                MallID = refundOrderEn.MallID,
                RefundOrderNo = refundOrderEn.RefundOrderNo,
                PayCenterRefundOrderID = refundOrderEn.PayCenterRefundOrderID,
                PromotionID = refundOrderEn.PromotionID,
                PromotionName = refundOrderEn.PromotionName,
                SessionID = refundOrderEn.SessionID,
                UserID = refundOrderEn.UserID,
                OperateDesc = "自动操作-->到期自动审核通过"
            };
            await promotionRefundOrderLogRepo.InsertAsync(refundOrderLog);
            #endregion

            #endregion

        }
        #endregion
    }
}
