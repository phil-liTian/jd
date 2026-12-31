using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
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
    /// 定制退款单
    /// </summary>
    public class CustomizedRefundService
    {
        #region 仓储与构造
        private ActivityCustomizedRefundTaskRepo refundTaskRepo;
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionOrderLogRepo promotionOrderLogRepo;
        private PromotionSignRepo signRepo;
        private CommonService commonService;
        public CustomizedRefundService(ActivityCustomizedRefundTaskRepo refundTaskRepo, PromotionOrderRepo promotionOrderRepo,
            PromotionOrderLogRepo promotionOrderLogRepo, PromotionSignRepo signRepo, CommonService commonService)
        {
            this.refundTaskRepo = refundTaskRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionOrderLogRepo = promotionOrderLogRepo;
            this.signRepo = signRepo;
            this.commonService = commonService;
        }
        #endregion

        public async Task Execute()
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
            var orderEn = await promotionOrderRepo.GetAsync(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                await refundTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "找不到订单");
                return;
            }
            #endregion

            #region 退款前查询商场状态 -- 若状态不是正常则不让退款
            try
            {
                var mallRequest = new Mall.Service.ContractModel.GetMallInfoRequest();
                mallRequest.MallID = orderEn.MallID;
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                if (!(mallResult != null && mallResult.Data != null && mallResult.Data.MallID == orderEn.MallID))
                {
                    await refundTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "查询商场状态非正常");
                    return;
                }
            }
            catch
            {
                await refundTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "查询商场异常");
                return;
            }
            #endregion

            #region 退钱
            if ((promotionTaskEn.ActionType & ActionType.RefundAmount) == ActionType.RefundAmount)
            {
                await RefundAmount(promotionTaskEn: promotionTaskEn, orderEn: orderEn);
                return;
            }
            #endregion

            #region 退积分
            if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                var bonusOperateResult = await RefundBonus(promotionTaskEn: promotionTaskEn, orderEn: orderEn);
                if (!bonusOperateResult)
                {
                    return;
                }
            }
            #endregion

            #region 券作废
            if ((promotionTaskEn.ActionType & ActionType.RefundCoupon) == ActionType.RefundCoupon)
            {
                await CancelCoupon(promotionTaskEn: promotionTaskEn, orderEn: orderEn);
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
                await ResetDiscount(orderEn: orderEn);
            }
            #endregion

        }

        #region 退钱
        private async Task RefundAmount(ActivityCustomizedRefundTask promotionTaskEn,PromotionOrder orderEn)
        {
            var refundParam = new PayCenter.Protocol.Std.RefundRequest();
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
        }
        #endregion

        #region 退积分
        private async Task<bool> RefundBonus(ActivityCustomizedRefundTask promotionTaskEn, PromotionOrder orderEn)
        {

            #region 调用接口参数
            //var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
            //{
            //    UserID = orderEn.UserID,
            //    MallID = orderEn.MallID,
            //    Bonus = orderEn.Bonus,
            //    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu_Return,
            //    //退积分不能与之前订单号重复，故在此加上特殊标记
            //    RefID = "T" + orderEn.OrderNo,
            //    Reason = "积分参加活动（退积分）"
            //};
            var jsonStr = new { BID = orderEn.PromotionID, BName = orderEn.PromotionName };
            var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
            {
                AppChannelID = orderEn.PromotionID.ToString(),
                AppChannelName = orderEn.PromotionName,
                BusinessSourceID = 7,
                MallID = orderEn.MallID,
                UserID = orderEn.UserID,
                RefID = string.IsNullOrEmpty(orderEn.ParentOrderNo) ? orderEn.OrderNo : orderEn.ParentOrderNo,
                BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                Bonus = orderEn.Bonus,
                RollBackRefID = $"T_{orderEn.OrderNo}",
                Reason = "积分参加活动（回滚）",
                Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
            };
            #endregion

            #region 调用退积分接口
            try
            {
                //var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(bonusRevokeRequest);
                if (bonusResponse.Code != CodeEnum.Success.GetValue())
                {
                    if (promotionTaskEn.RetryOverCount <= 0)
                    {
                        //任务执行完成
                        await refundTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
                        return false;
                    }
                    //失败
                    await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("{0}", bonusResponse.Message));
                    return false;
                }
                //积分退还成功
                #region 积分退还成功
                //更改订单状态
                var order = await promotionOrderRepo.CustomizedRefundBonusOrder(orderId: orderEn.ID);

                //增加订单日志
                await promotionOrderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog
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
                    BonusStatusNew = PromotionBonusStatus.ReturnSuccess,
                    OperateDesc = $"退积分成功{order.Bonus}"
                });

                #region 报名记录更改为报名失败
                var signEn = await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Deleted);
                if (signEn != null && signEn.AuditStatus.HasValue && (signEn.AuditStatus.Value == AuditStatus.AuditYes || signEn.AuditStatus.Value == AuditStatus.NotAudit))
                {
                    await signRepo.CancelOrder(id: promotionTaskEn.SignID);
                }
                #endregion
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                if (promotionTaskEn.RetryOverCount == 0)
                {
                    //任务执行完成
                    await refundTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
                    return false;
                }
                await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: $"调用积分接口错误C{ex.Message}");
                return false;
            }
            #endregion
        }
        #endregion

        #region 券作废
        private async Task CancelCoupon(ActivityCustomizedRefundTask promotionTaskEn, PromotionOrder orderEn)
        {
            try
            {
                if ((promotionTaskEn.ActionType & ActionType.RefundCoupon) == ActionType.RefundCoupon)
                {
                    await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam
                    {
                        MallID = orderEn.MallID,
                        UID = promotionTaskEn.UserID,
                        VCodes = new List<string>() { promotionTaskEn.VCode },
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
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
        }
        #endregion

        #region 回滚优惠核心
        private async Task ResetDiscount(PromotionOrder orderEn)
        {
            #region 判断是否退款了父类订单下的所有订单
            if (string.IsNullOrEmpty(orderEn.ParentOrderNo))
            {
                await commonService.RollbackDiscounts(order: orderEn);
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
                        await commonService.RollbackDiscounts(order: parentOrderEn);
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
}
