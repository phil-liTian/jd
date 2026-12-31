using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 定制退款单
    /// </summary>
    public class CustomizedRefundService
    {
        #region 仓储
        /// <summary>
        /// 退款任务
        /// </summary>
        private static ActivityCustomizedRefundTaskRepo refundTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityCustomizedRefundTaskRepo>();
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
        /// 订单日志
        /// </summary>
        private static PromotionSignRepo signRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }
        #endregion

        #region 执行
        public static async System.Threading.Tasks.Task ExcuteJob()
        {
            var taskCount = await refundTaskRepo.IsExists();
            if (taskCount < 1)
            {
                return;
            }
            var promotionTaskEn = await refundTaskRepo.GetQueueTask();
            if (promotionTaskEn == null || promotionTaskEn.ID < 1)
            {
                return;
            }

            #region 通过订单id查询数据
            var orderEn = await promotionOrderRepo.Get(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                await refundTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "找不到订单");
                return;
            }
            #endregion

            #region 退钱
            if ((promotionTaskEn.ActionType & ActionType.RefundAmount) == ActionType.RefundAmount)
            {
                #region 创建退款单
                var refundParam = new PayCenter.Protocol.RefundRequest();
                refundParam.RefundNo = promotionTaskEn.TaskNo;
                refundParam.OrderNo = orderEn.PayCenterOrderID;
                // 多场次多人次时 使用订单金额
                if (!orderEn.IsUseDiscount)
                {
                    refundParam.Amount = Convert.ToDecimal(orderEn.Amount);
                }
                else
                {
                    refundParam.Amount = orderEn.ActualPayAmount;
                }
                refundParam.OperatorUserId = promotionTaskEn.OperaterID;
                refundParam.OperatorName = promotionTaskEn.Operater;
                refundParam.RefundDes = "定制后台退款";
                try
                {
                    var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(request: refundParam);
                    if (refundResult.Code == 1)
                    {
                        //退款回调里面再去执行之后的任务数据

                        return;
                    }
                    else
                    {
                        //如果退款单创建失败  则重启任务
                        await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", refundResult.Message));
                    }
                }
                catch (Exception ex)
                {
                    //如果退款单创建失败  则重启任务
                    await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", ex.Message));
                    return;
                }

                #endregion

                //不管成功Or失败都退出 待任务重启或退款回调
                return;
            }
            #endregion

            #region 退积分
            // 积分是否退成功
            if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                #region 退积分

                #region 调用接口参数
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    UserID = orderEn.UserID,
                    MallID = orderEn.MallID,
                    Bonus = orderEn.Bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu_Return,
                    //退积分不能与之前订单号重复，故在此加上特殊标记
                    RefID = "T" + orderEn.OrderNo,
                    Reason = "积分参加活动（退积分）"
                };
                #endregion

                #region 调用退积分接口
                try
                {
                    var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                    if (bonusResponse.Code != CodeEnum.Success.GetValue() && bonusResponse.Code != CodeEnum.RepeatSubmit.GetValue())
                    {
                        if (promotionTaskEn.RetryOverCount <= 0)
                        {
                            //任务执行完成
                            await refundTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
                            return;
                        }
                        //失败
                        await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("{0}", bonusResponse.Message));
                        return;
                    }
                    //积分退还成功
                    #region 积分退还成功
                    //更改订单状态
                    var order = await promotionOrderRepo.CustomizedRefundBonusOrder(orderId:orderEn.ID);
                    
                    //增加订单日志
                    await promotionOrderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog {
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
                        BonusStatusNew = PromotionBonusStatus.ReturnSuccess,
                        OperateDesc = $"退积分成功{order.Bonus}"
                    });

                    #region 报名记录更改为报名失败
                    var signEn = await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Deleted);
                    if (signEn != null && signEn.AuditStatus.HasValue && (signEn.AuditStatus.Value == AuditStatus.AuditYes || signEn.AuditStatus.Value == AuditStatus.NotAudit))
                    {
                        await signRepo.ModifySignStatusErr(id: promotionTaskEn.SignID);
                    }
                    #endregion
                    #endregion
                }
                catch (Exception ex)
                {
                    if (promotionTaskEn.RetryOverCount == 0)
                    {
                        //任务执行完成
                        await refundTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
                        return;
                    }
                    await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: $"调用积分接口错误C{ex.Message}");
                    return;
                }
                #endregion

                #endregion
            }
            #endregion

            #region 券作废
            try
            {
                if ((promotionTaskEn.ActionType & ActionType.RefundCoupon) == ActionType.RefundCoupon)
                {
                    await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam
                    {
                        MallID = orderEn.MallID,
                        UID = promotionTaskEn.UserID,
                        VCodes=new List<string>() { promotionTaskEn.VCode },
                        ChangeChannel=CouponCenter.Enum.CouponChangeChannelV2.Activity,
                        ChangePeopleID = promotionTaskEn.OperaterID,
                        ChangePeople = promotionTaskEn.Operater,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web
                    });

                }
            }
            catch (Exception ex)
            {
                // 券作废失败
            }
            #endregion

            #region 任务与订单状态

            await refundTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
            // 订单退款状态改为已退款
            await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo);
            await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo, isSearch: true);
            await promotionOrderRepo.UpdateRefundOrderFail(promotionTaskEn.OrderID);
            #endregion


            #region 判断是否需要回滚优惠核心
            if (!string.IsNullOrEmpty(orderEn.OrderRecord) && !string.IsNullOrEmpty(orderEn.OrderRightsID) && orderEn.BenefitAmout > 0)
            {
                #region 判断是否退款了父类订单下的所有订单
                if (string.IsNullOrEmpty(orderEn.ParentOrderNo))
                {
                    await CommonService.RollbackDiscounts(order: orderEn);
                    await promotionOrderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog()
                    {
                        OrderNo = orderEn.OrderNo,
                        PayCenterOrderID = orderEn.PayCenterOrderID,
                        PromotionID = orderEn.PromotionID,
                        PromotionName = orderEn.PromotionName,
                        SessionID = orderEn.SessionID,
                        UserID = orderEn.UserID,
                        OperateDesc = "优惠核心退回"
                    });
                }
                else
                {
                    var parentOrderEn = await promotionOrderRepo.GetOrderByOrderNo(orderNo: orderEn.ParentOrderNo);
                    if (parentOrderEn.SignIDList != null && parentOrderEn.SignIDList.Count > 0)
                    {
                        var count = await promotionOrderRepo.GetResetOrderCount(parentOrderNo: orderEn.ParentOrderNo);
                        if (count >= parentOrderEn.SignIDList.Count)
                        {
                            await CommonService.RollbackDiscounts(order: parentOrderEn);
                            await promotionOrderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog()
                            {
                                OrderNo = orderEn.OrderNo,
                                PayCenterOrderID = orderEn.PayCenterOrderID,
                                PromotionID = orderEn.PromotionID,
                                PromotionName = orderEn.PromotionName,
                                SessionID = orderEn.SessionID,
                                UserID = orderEn.UserID,
                                OperateDesc = "优惠核心退回"
                            });
                        }
                    }
                }
                #endregion
            }
            #endregion

        }
        #endregion


    }
}
