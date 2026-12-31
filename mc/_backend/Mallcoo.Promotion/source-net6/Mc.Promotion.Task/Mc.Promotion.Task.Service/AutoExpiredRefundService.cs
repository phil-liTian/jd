using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 猫管家过期自动退款【暂不支持审核】
    /// </summary>
    public class AutoExpiredRefundService
    {
        #region 仓储
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionSignRepo promotionSignRepo;
        private ActivityRefundTaskRepo refundTaskRepo;
        private PromotionOrderLogRepo orderLogRepo;
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionRefundOrderLogRepo refundOrderLogRepo;
        public AutoExpiredRefundService(PromotionOrderRepo promotionOrderRepo, PromotionSignRepo promotionSignRepo, ActivityRefundTaskRepo refundTaskRepo,
            PromotionOrderLogRepo orderLogRepo, PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo)
        {
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.refundTaskRepo = refundTaskRepo;
            this.orderLogRepo = orderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
        }
        #endregion

        #region 处理

        public async Task Execute()
        {
            var isExists = await promotionOrderRepo.IsHasAutoExpiredOrder();
            if (isExists)
            {
                var list = await promotionOrderRepo.GetExpiredOrderList();
                if(list !=null && list.Count > 0)
                {
                    foreach(var item in list)
                    {
                        await ExecuteOne(item);
                    }
                }
            }
        }

        private async Task ExecuteOne(PromotionOrder order)
        {
            var orderEn = await promotionOrderRepo.ModifyExpired(orderID: order.ID);
            if(orderEn != null && orderEn.ID > 0)
            {
                if (orderEn.RefundStatus != Mall.Enum.PromotionRefundStatus.NotRefund)
                {
                    await promotionOrderRepo.ModifyExpiredComplete(orderID: order.ID);
                }
                else
                {
                    #region 查看报名记录
                    var signEn = await promotionSignRepo.GetSignData(signId: orderEn.SignID);
                    if (signEn != null && signEn.ID > 0)
                    {
                        if (!signEn.IsConsumed)
                        {
                            var couponStatusRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                            {
                                MallID = orderEn.MallID,
                                CouponID = signEn.CouponID
                            };
                            var couponStatusResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(couponStatusRequest);
                            if (couponStatusResult.Code != Coupon.API.ClientCode.APIClientCode.Success || couponStatusResult.Data == null)
                            {
                                await promotionOrderRepo.ModifyExpiredComplete(orderID: order.ID);
                            }
                            else
                            {
                                if (couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Normal && couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Expire)
                                {
                                    await promotionOrderRepo.ModifyExpiredComplete(orderID: order.ID);
                                }
                                else
                                {
                                    var freezeRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.FreezeAndThawParam()
                                    {
                                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                                        ChangePeopleID = 1,
                                        ChangePeople = "系统自动退款【到期自动退】",
                                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                                        CouponID = signEn.CouponID,
                                        IsFreeze = true,
                                        MallID = orderEn.MallID,
                                        //UserID = userID
                                    };
                                    var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
                                    if (freezeResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                    {
                                        long userID = 1;
                                        #region 退单记录、退单日志
                                        var refundTaskNo = IdBuilder.CreateRefundTaskNo(userID);
                                        var refundOrderNo = IdBuilder.CreateRefundOrderId(userID);
                                        var refundOrder = new PromotionRefundOrder()
                                        {
                                            MallID = orderEn.MallID,
                                            OrderID = orderEn.ID,
                                            OrderNo = orderEn.OrderNo,
                                            RefundOrderNo = refundOrderNo,
                                            IsRefundStock = false,
                                            PayCenterRefundOrderID = "",
                                            PromotionID = orderEn.PromotionID,
                                            PromotionName = orderEn.PromotionName,
                                            SessionID = orderEn.SessionID,
                                            UserID = orderEn.UserID,
                                            UserName = orderEn.UserName,
                                            Mobile = orderEn.Mobile,
                                            Bonus = orderEn.Bonus,
                                            Amount = orderEn.IsUseDiscount ? orderEn.ActualPayAmount : orderEn.Amount,
                                            PayType = orderEn.PayType,
                                            Reason = "系统自动退款【到期自动退】",
                                            IsMerchantCreation = orderEn.IsMerchantCreation,
                                            ShopID = orderEn.ShopID,
                                            ShopName = orderEn.ShopName,
                                            MallName = orderEn.MallName
                                        };
                                        var refundOrderLog = new PromotionRefundOrderLog()
                                        {
                                            MallID = orderEn.MallID,
                                            RefundOrderNo = refundOrderNo,
                                            PayCenterRefundOrderID = "",
                                            PromotionID = orderEn.PromotionID,
                                            PromotionName = orderEn.PromotionName,
                                            SessionID = orderEn.SessionID,
                                            UserID = orderEn.UserID,
                                            OperateDesc = "系统操作-->系统自动退款【到期自动退】"
                                        };
                                        #endregion
                                        #region 订单日志记录
                                        var orderLog = new PromotionOrderLog()
                                        {
                                            OrderNo = orderEn.OrderNo,
                                            PayCenterOrderID = orderEn.PayCenterOrderID,
                                            PromotionID = orderEn.PromotionID,
                                            PromotionName = orderEn.PromotionName,
                                            SessionID = orderEn.SessionID,
                                            UserID = userID
                                        };
                                        #endregion
                                        #region 把订单退款状态改为退款中
                                        var orderRefundStatusEn = await promotionOrderRepo.ModifyRefundStatus(orderId: orderEn.ID, refundTaskNo: refundTaskNo);
                                        if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                                        {
                                            await promotionOrderRepo.ModifyExpiredComplete(orderID: order.ID);
                                        }
                                        #endregion
                                        orderLog.OperateDesc = "系统操作-->系统自动退款【到期自动退】";
                                        refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.RefundAuditing;
                                        refundOrder.Reason = "系统自动退款【到期自动退】";
                                        refundOrderLog.OperateDesc = "系统操作-->系统自动退款【到期自动退】";

                                        #region 增加退款任务
                                        var refundTask = new ActivityRefundTask()
                                        {
                                            TaskNo = IdBuilder.CreateInitiativeRefundOrderId(userID),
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
                                        if (orderEn.PayType == PromotionPayType.AllBonus)
                                        {
                                            refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                                            refundTask.ActionTypeDesc = "退券|退积分|退库存";
                                        }
                                        else if (orderEn.PayType == PromotionPayType.AllMoney)
                                        {
                                            refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                                            refundTask.ActionTypeDesc = "退券|退钱|退库存";
                                        }
                                        else if (orderEn.PayType == PromotionPayType.Mixed)
                                        {
                                            refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                                            refundTask.ActionTypeDesc = "退券|退钱|退积分|退库存";
                                        }
                                        else if (orderEn.PayType == PromotionPayType.Free)
                                        {
                                            refundTask.ActionType = ActionType.RefundStock;
                                            refundTask.ActionTypeDesc = "退库存";
                                        }
                                        await refundTaskRepo.InsertAsync(refundTask);
                                        #endregion
                                        #region 增加订单日志
                                        await orderLogRepo.InsertAsync(orderLog);
                                        #endregion
                                        #region 增加退单、以及退单日志
                                        var refundEn = await refundOrderRepo.ModifyRefundOrder(entity: refundOrder);
                                        if (refundEn != null && refundEn.ID > 0)
                                        {
                                            refundOrderLog.RefundOrderID = refundEn.ID;
                                            refundOrderLog.RefundOrderNo = refundEn.RefundOrderNo;
                                            await refundOrderLogRepo.InsertAsync(refundOrderLog);
                                        }
                                        else
                                        {
                                            await refundOrderRepo.InsertAsync(refundOrder);
                                            refundOrderLog.RefundOrderID = refundOrder.ID;
                                            await refundOrderLogRepo.InsertAsync(refundOrderLog);
                                        }

                                        #endregion

                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }

                await promotionOrderRepo.ModifyExpiredComplete(orderID: order.ID);
            }
        }

        #endregion

    }
}
