using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class PromotionTaskRepo : MallSPBaseRepository_Mongo<PromotionTask, long>
    {
        /// <summary>
        /// 插入任务（发券）
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        public async Task InsertSendCouponTask(Promotion promotion, PromotionOrder order, long signID, int tryCount = 3)
        {
            PromotionTask proTask = new PromotionTask();
            proTask.TaskNo = Mc.Util.GUDIHelper.GetBy32();
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = signID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.SendCoupon;
            proTask.ActionTypeDesc = "发券";
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.Desc = "报名记录后台审核通过";
            proTask.IsEmpower = order.IsEmpower;

            await InsertAsync(proTask);
        }

        /// <summary>
        /// 插入任务(退)
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        public async Task InsertRefundTask(Promotion promotion, PromotionOrder order, long signID,string refundOrderNo, int tryCount = 3)
        {
            PromotionTask proTask = new PromotionTask();
            proTask.TaskNo = refundOrderNo;// Mc.Util.GUDIHelper.GetBy32();
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = signID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.None;
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.Desc = "报名记录后台审核不通过";
            proTask.IsEmpower = order.IsEmpower;

            if (order.PayType == PromotionPayType.AllBonus)
            {
                proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退积分+退库存";
            }
            else if (order.PayType == PromotionPayType.AllMoney)
            {
                if (order.ActualPayAmount > 0)
                {
                    proTask.ActionType = ActionType.RefundAmount | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退钱+退库存";
                }
                else
                {
                    proTask.ActionType = ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退库存";
                }
            }
            else if (order.PayType == PromotionPayType.Mixed)
            {
                if (order.ActualPayAmount > 0)
                {
                    proTask.ActionType = ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退钱+退积分+退库存";
                }
                else
                {
                    proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                    proTask.ActionTypeDesc = "退积分+退库存";
                }                    
            }
            else
            {
                proTask.ActionType = ActionType.RefundStock;
                proTask.ActionTypeDesc = "退库存";
            }

            await InsertAsync(proTask);
        }

        /// <summary>
        /// 插入任务（发券）
        /// </summary>
        /// <param name="promotionID">活动ID</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        public async Task ReplenishCouponTask(long promotionID, PromotionOrder order, long signID, int tryCount = 3)
        {
            PromotionTask proTask = new PromotionTask();
            proTask.TaskNo = Mc.Util.GUDIHelper.GetBy32();
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotionID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = signID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.SendCoupon;
            proTask.ActionTypeDesc = "发券";
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.Desc = "手动补券";

            await InsertAsync(proTask);
        }

        /// <summary>
        /// 插入任务(退)
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        public async Task RefundTask(Promotion promotion, PromotionOrder order, long signID, string refundOrderNo, int tryCount = 3)
        {
            PromotionTask proTask = new PromotionTask();
            proTask.TaskNo = refundOrderNo;// Mc.Util.GUDIHelper.GetBy32();
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = signID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.None;
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.Desc = "手动取消订单";

            if (order.PayType == PromotionPayType.AllBonus)
            {
                proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退积分+退库存";
            }
            else if (order.PayType == PromotionPayType.AllMoney)
            {
                proTask.ActionType = ActionType.RefundAmount | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退钱+退库存";
            }
            else if (order.PayType == PromotionPayType.Mixed)
            {
                proTask.ActionType = ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退钱+退积分+退库存";
            }
            else
            {
                proTask.ActionType = ActionType.RefundStock;
                proTask.ActionTypeDesc = "退库存";
            }

            await InsertAsync(proTask);
        }

    }
}
