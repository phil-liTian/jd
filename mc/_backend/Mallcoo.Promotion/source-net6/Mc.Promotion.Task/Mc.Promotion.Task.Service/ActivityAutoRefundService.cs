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
    /// 活动自动审核退款
    /// </summary>

    public class ActivityAutoRefundService
    {
        #region 仓储与构造
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionRepo promotionRepo;
        private ActivityRefundTaskRepo refundTaskRepo;
        private PromotionOrderLogRepo promotionOrderLogRepo;
        private PromotionRefundOrderLogRepo promotionRefundOrderLogRepo;
        public ActivityAutoRefundService(PromotionRefundOrderRepo refundOrderRepo, PromotionOrderRepo promotionOrderRepo,
            PromotionRepo promotionRepo, ActivityRefundTaskRepo refundTaskRepo, PromotionOrderLogRepo promotionOrderLogRepo, 
            PromotionRefundOrderLogRepo promotionRefundOrderLogRepo)
        {
            this.refundOrderRepo = refundOrderRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionRepo = promotionRepo;
            this.refundTaskRepo = refundTaskRepo;
            this.promotionOrderLogRepo = promotionOrderLogRepo;
            this.promotionRefundOrderLogRepo = promotionRefundOrderLogRepo;
        }
        #endregion

        public async Task Execute()
        {
            #region 查询一条自动待退款的退单  自动通过 
            var refundOrderEn = await refundOrderRepo.AuditSuccess();
            if (refundOrderEn == null || refundOrderEn.ID < 1)
            {
                return;
            }
            #endregion

            #region 查询订单数据 更改订单状态
            var refundTaskNo = IdBuilder.CreateRefundTaskNo(refundOrderEn.UserID);
            var orderEn = await promotionOrderRepo.GetRefundOrder(orderID: refundOrderEn.OrderID, refundTaskNo: refundTaskNo);
            if (orderEn == null || orderEn.ID < 1)
                return;
            #endregion

            #region 查询活动数据
            var promotionEn = await promotionRepo.GetAsync(id: orderEn.PromotionID);
            #endregion
            await AddRefundTask(orderEn: orderEn, refundOrderEn: refundOrderEn, refundTaskNo: refundTaskNo);
            await AddOrderLog(orderEn: orderEn, refundOrderEn: refundOrderEn);
        }

        #region 增加退款单任务
        private async Task AddRefundTask(PromotionOrder orderEn, PromotionRefundOrder refundOrderEn,string refundTaskNo)
        {
            #region 增加退款任务
            var refundTask = new ActivityRefundTask()
            {
                TaskNo = IdBuilder.CreateInitiativeRefundOrderId(refundOrderEn.UserID),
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
        }
        #endregion

        #region 增加日志
        private async Task AddOrderLog(PromotionOrder orderEn, PromotionRefundOrder refundOrderEn)
        {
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
        }
        #endregion
    }
}
