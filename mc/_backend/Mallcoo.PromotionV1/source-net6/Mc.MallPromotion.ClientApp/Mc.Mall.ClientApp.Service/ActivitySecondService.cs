using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using Raven.Rpc.IContractModel;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动业务
    /// </summary>
    public class ActivitySecondService
    {

        #region 仓储
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 活动报名记录
        /// </summary>
        private readonly PromotionSignRepo promotionSignRepo;
        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo promotionOrderRepo;
        /// <summary>
        /// 场次信息
        /// </summary>
        private readonly PromotionSessionRepo sessionRepo;
        /// <summary>
        /// 订单log
        /// </summary>
        private readonly PromotionOrderLogRepo orderLogRepo;
        /// <summary>
        /// 退单
        /// </summary>
        private readonly PromotionRefundOrderRepo refundOrderRepo;
        /// <summary>
        /// 退单Log
        /// </summary>
        private readonly PromotionRefundOrderLogRepo refundOrderLogRepo;
        private readonly PromotionSessionRedisRepo proSessionRepo_Redis;
        /// <summary>
        /// 退款任务
        /// </summary>
        private readonly ActivityRefundTaskRepo refundTaskRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivitySecondService(PromotionRepo promotionRepo, PromotionSignRepo promotionSignRepo,
            PromotionOrderRepo promotionOrderRepo, PromotionSessionRepo sessionRepo, PromotionOrderLogRepo orderLogRepo,
            PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo,
            PromotionSessionRedisRepo proSessionRepo_Redis, ActivityRefundTaskRepo refundTaskRepo)
        {
            this.promotionRepo = promotionRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.sessionRepo = sessionRepo;
            this.orderLogRepo = orderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundTaskRepo = refundTaskRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
        }
        #endregion


        #region 申请退款
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request">退款入参</param>
        /// <returns></returns>
        public async Task<RefundOrderResponse> RefundOrder(RefundOrderRequest request,long userID)
        {
            var result = new RefundOrderResponse();

            #region 参数判断
            if (request == null || request.OrderID < 1 || request.ActivityID < 1 || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 重复提交判断
            var isExistsTs = DateTime.Now.AddSeconds(2) - DateTime.Now;
            var userIsExistsKey = $"HD_Refund_{request.MallID}_{request.ActivityID}_{userID}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "请勿重复操作";
                return result;
            }
            #endregion

            #region 查询活动数据
            var promotionEn = await promotionRepo.GetAsync(id: request.ActivityID);
            if(promotionEn == null || promotionEn.ID<1 || promotionEn.MallID!= request.MallID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "商场与活动不匹配";
                return result;
            }
            #endregion

            #region 活动是否支持退款
            if (!promotionEn.IsNeedSign)
            {
                result.Code = CodeEnum.NotSupportRefund.GetValue();
                result.Message = CodeEnum.NotSupportRefund.GetDesc();
                return result;
            }
            #endregion

            #region 获取订单数据
            var orderEn = await promotionOrderRepo.GetOrderData(orderId: request.OrderID, activityId: request.ActivityID);
            if(orderEn == null || orderEn.ID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "订单不存在";
                return result;
            }
            if(!orderEn.IsSupportRefund)
            {
                //if(!promotionEn.IsSupportRefund)
                //{
                    result.Code = CodeEnum.NotSupportRefund.GetValue();
                    result.Message = CodeEnum.NotSupportRefund.GetDesc();
                    return result;
                //}
            }
            if (!request.IsCancelRefund)
            {
                if (orderEn.OrderStatus != Enum.PromotionOrderStatus.AuditSuccess || orderEn.SessionID < 1)
                {
                    result.Code = CodeEnum.NotSupportRefund.GetValue();
                    result.Message = "订单未完成，无法申请退款";
                    return result;
                }
            }
            else
            {
                if (orderEn.RefundStatus == Enum.PromotionRefundStatus.NotRefund)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "退款已完成，无法再次退款";
                    return result;
                }
            }
            if (orderEn.RefundStatus == Enum.PromotionRefundStatus.Refunding)
            {
                result.Code = CodeEnum.Toast.GetValue();
                if (request.IsCancelRefund)
                    result.Message = "退款进行中,无法取消退款";
                else
                    result.Message = "退款进行中,无需重复退款";
                return result;
            }
            if(orderEn.RefundStatus == Enum.PromotionRefundStatus.RefundAudit)
            {
                if (!request.IsCancelRefund)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "退款审核中,无需重复退款";
                    return result;
                }
            }
            if (orderEn.RefundStatus == Enum.PromotionRefundStatus.Refunded)
            {
                result.Code = CodeEnum.Toast.GetValue();
                if (request.IsCancelRefund)
                    result.Message = "退款已完成,无法取消退款";
                else
                    result.Message = "订单已退款,无需重复退款";
                return result;
            }

            #endregion

            #region 退款截止日期判断
            var sessionEn = new PromotionSession();
            if (promotionEn.RefundDateType == 1)
            {
                if (!request.IsCancelRefund)
                {
                    sessionEn = await sessionRepo.GetSessionData(sessionID: orderEn.SessionID);
                    if (sessionEn == null || sessionEn.ID < 1)
                    {
                        result.Code = CodeEnum.NotSupportRefund.GetValue();
                        result.Message = "场次信息不存在";
                        return result;
                    }
                    if (promotionEn.CountDownHour > 0)
                    {
                        if (sessionEn.SessionEndTime.AddHours(-promotionEn.CountDownHour) < DateTime.Now)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = "抱歉，已超过退款申请截止日期";
                            return result;
                        }
                    }
                    else
                    {
                        if (sessionEn.SessionEndTime.AddMinutes(-2) < DateTime.Now)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = "抱歉，已超过退款申请截止日期";
                            return result;
                        }
                    }
                }
            }
            else
            {
                #region 任意时间退 2-13 改为场次时间结束15天后不可退
                if (!request.IsCancelRefund)
                {
                    sessionEn = await sessionRepo.GetSessionData(sessionID: orderEn.SessionID);
                    if (sessionEn == null || sessionEn.ID < 1)
                    {
                        result.Code = CodeEnum.NotSupportRefund.GetValue();
                        result.Message = "场次信息不存在";
                        return result;
                    }
                    if (sessionEn.SessionEndTime.AddDays(15) < DateTime.Now)
                    {
                        result.Code = CodeEnum.NotSupportRefund.GetValue();
                        result.Message = "任意退最多场次结束15天内";
                        return result;
                    }
                }
                #endregion
            }
            #endregion

            #region 查看报名记录
            var signEn = await promotionSignRepo.GetSignData(signId: orderEn.SignID);
            if(signEn == null || signEn.ID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "报名记录不存在";
                return result;
            }
            #endregion

            #region 是否已经被核销
            if(signEn.IsConsumed)
            {
                result.Code = CodeEnum.Toast.GetValue();
                result.Message = "券已核销,无法申请退款";
                return result;
            }
            #endregion

            #region 退款时先调用券接口查询券状态
            if (!request.IsCancelRefund)
            {
                try
                {
                    var mallRequest = new Mall.Service.ContractModel.GetMallInfoRequest();
                    mallRequest.MallID = promotionEn.MallID;
                    var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                    if (!(mallResult != null && mallResult.Data != null && mallResult.Data.MallID == promotionEn.MallID))
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = $"商场异常,请联系管理员【{promotionEn.MallID}】";
                        return result;
                    }
                }
                catch
                {

                }

                // 申请退款时调用
                var couponStatusRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                {
                    MallID = request.MallID,
                    CouponID = signEn.CouponID
                };
                var couponStatusResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(couponStatusRequest);
                if (couponStatusResult.Code != Coupon.API.ClientCode.APIClientCode.Success || couponStatusResult.Data == null)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = couponStatusResult.Message;
                    return result;
                }
                if (couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Normal && couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Expire)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "当前券为非未使用状态,无法申请退款";
                    return result;
                }
            }
            #endregion

            #region 所有判断通过后 券操作
            var freezeRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.FreezeAndThawParam()
            {
                 ChangeChannel= CouponCenter.Enum.CouponChangeChannelV2.Activity,
                 ChangePeopleID= userID,
                 ChangePeople="主动申请退款",
                 ChangePlatform= CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                 CouponID=signEn.CouponID,
                 IsFreeze=true,
                 MallID=request.MallID,
                 UserID=userID
            };
            #region 如果是申请退款
            if (!request.IsCancelRefund)
            {
                var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
                if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = freezeResult.Message;
                    return result;
                }
            }
            #endregion
           

            #endregion
                        
            #region 如果是申请退款

            if(!request.IsCancelRefund)
            {
                #region 如果是重复申请退款 更改状态
                if (orderEn.IsRefundRejection)
                {
                    await promotionOrderRepo.UpdateRefundRejection(orderEn.ID);
                }
                #endregion

                #region 退单记录、退单日志
                var refundTaskNo = IdBuilder.CreateRefundTaskNo(userID);
                var refundOrderNo = IdBuilder.CreateRefundOrderId(userID);
                var refundOrder = new PromotionRefundOrder()
                {
                    MallID = promotionEn.MallID,
                    OrderID = orderEn.ID,
                    OrderNo = orderEn.OrderNo,
                    RefundOrderNo = refundOrderNo,
                    IsRefundStock = false,
                    PayCenterRefundOrderID = "",
                    PromotionID = request.ActivityID,
                    PromotionName = promotionEn.Name,
                    SessionID = orderEn.SessionID,
                    UserID = orderEn.UserID,
                    UserName = orderEn.UserName,
                    Mobile = orderEn.Mobile,
                    Bonus = orderEn.Bonus,
                    Amount =orderEn.IsUseDiscount? orderEn.ActualPayAmount: orderEn.Amount,
                    PayType = orderEn.PayType,
                    Reason = "用户主动申请退款",
                    IsMerchantCreation = orderEn.IsMerchantCreation,
                    ShopID = orderEn.ShopID,
                    ShopName = orderEn.ShopName,
                    MallName = orderEn.MallName
                };
                var refundOrderLog = new PromotionRefundOrderLog()
                {
                    MallID = promotionEn.MallID,
                    RefundOrderNo= refundOrderNo,
                    PayCenterRefundOrderID = "",
                    PromotionID = request.ActivityID,
                    PromotionName = promotionEn.Name,
                    SessionID = orderEn.SessionID,
                    UserID = orderEn.UserID,
                    OperateDesc = "用户操作-->用户主动申请退款"
                };
                #endregion

                #region 订单日志记录
                var orderLog = new PromotionOrderLog()
                {
                    OrderNo = orderEn.OrderNo,
                    PayCenterOrderID = orderEn.PayCenterOrderID,
                    PromotionID = promotionEn.ID,
                    PromotionName=promotionEn.Name,
                    SessionID=orderEn.SessionID,
                    UserID=userID
                };
                #endregion

                #region 需要审核
                if (promotionEn.IsRefundAudit)
                {
                    #region 把订单退款状态改为待审核
                    var orderRefundStatusEn = await promotionOrderRepo.ModifyRefundAuditStatus(orderId: orderEn.ID);
                    if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "退款正在进行中，无法再次申请退款";
                        return result;
                    }
                    #endregion
                    orderLog.OperateDesc = "用户操作-->用户主动申请退款--待审核";
                    refundOrder.RefundOrderStatus = Enum.PromotionRefundOrderStatus.RefundAudit;
                    refundOrder.Reason = "用户主动申请退款";
                    refundOrderLog.OperateDesc = "用户操作-->用户主动申请退款--待审核";
                    //if(promotionEn.IsAutomaticAudit && promotionEn.RefundDateType == 1 && sessionEn.ID > 0)
                    //{
                    //    if(promotionEn.CountDownHour>0)
                    //    {
                    //        refundOrder.AutoRefundTime = sessionEn.SessionStartTime.AddHours(-promotionEn.CountDownHour);
                    //    }
                    //    else
                    //    {
                    //        refundOrder.AutoRefundTime = sessionEn.SessionStartTime.AddMinutes(-2);
                    //    }
                    //}
                    refundOrder.AutoRefundTime = (orderEn.Version > 1 && orderEn.IsAutoPassAudit) ? orderEn.AutoAuditEndTime : null;
                }
                #endregion

                #region 不需要审核
                else
                {
                    #region 把订单退款状态改为退款中
                    var orderRefundStatusEn = await promotionOrderRepo.ModifyRefundStatus(orderId: orderEn.ID, refundTaskNo: refundTaskNo);
                    if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "退款正在进行中，无法再次申请退款";
                        return result;
                    }
                    #endregion
                    orderLog.OperateDesc = "用户操作-->用户主动申请退款";
                    refundOrder.RefundOrderStatus = Enum.PromotionRefundOrderStatus.RefundAuditing;
                    refundOrder.Reason = "用户主动申请退款";
                    refundOrderLog.OperateDesc = "用户操作-->用户主动申请退款";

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
                        RefundTaskNo=refundTaskNo,
                        TryCount = 3,
                        RetryOverCount = 3,
                        Status = Enum.PromotionTaskStatus.Queue,
                        IsEmpower = orderEn.IsEmpower,
                        IsRefundStock = orderEn.IsRefundStock
                    };
                    if (orderEn.PayType == Enum.PromotionPayType.AllBonus)
                    {
                        refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                        refundTask.ActionTypeDesc = "退券|退积分|退库存";
                    }
                    else if(orderEn.PayType == Enum.PromotionPayType.AllMoney)
                    {
                        refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                        refundTask.ActionTypeDesc = "退券|退钱|退库存";
                    }
                    else if (orderEn.PayType == Enum.PromotionPayType.Mixed)
                    {
                        refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                        refundTask.ActionTypeDesc = "退券|退钱|退积分|退库存";
                    }else if(orderEn.PayType == PromotionPayType.Free)
                    {
                        refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundStock;
                        refundTask.ActionTypeDesc = "退券|退库存";
                    }
                    await refundTaskRepo.InsertAsync(refundTask);
                    #endregion
                }
                #endregion

                #region 增加订单日志
                await orderLogRepo.InsertAsync(orderLog);
                #endregion

                #region 增加退单、以及退单日志
                var refundEn = await refundOrderRepo.ModifyRefundOrder(entity: refundOrder);
                if(refundEn!=null && refundEn.ID>0)
                {                   
                    refundOrderLog.RefundOrderID = refundEn.ID;
                    refundOrderLog.RefundOrderNo = refundEn.RefundOrderNo;
                    await refundOrderLogRepo.InsertAsync(refundOrderLog);
                }
                else
                {
                    refundOrder.SignTime = orderEn.SignTime;
                    await refundOrderRepo.InsertAsync(refundOrder);
                    refundOrderLog.RefundOrderID = refundOrder.ID;
                    await refundOrderLogRepo.InsertAsync(refundOrderLog);
                }
                
                #endregion
            }
            #endregion

            #region 如果是取消申请退款-- 只有需要审核的有取消退款
            else
            {
                #region 订单日志记录
                var orderLog = new PromotionOrderLog()
                {
                    OrderNo = orderEn.OrderNo,
                    PayCenterOrderID = orderEn.PayCenterOrderID,
                    PromotionID = promotionEn.ID,
                    PromotionName = promotionEn.Name,
                    SessionID = orderEn.SessionID,
                    UserID = userID
                };
                #endregion

                if (promotionEn.IsRefundAudit)
                {
                    #region 先更改任务状态
                    var refundTaskEn = await refundTaskRepo.GetTaskData(orderID: orderEn.ID, activityID: orderEn.PromotionID, sessionID: orderEn.SessionID, 
                                                                        signID: orderEn.SignID, userID: userID, refundTaskNo: orderEn.RefundTaskNo);
                    if(refundTaskEn!=null && refundTaskEn.ID>0)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "退款进行中，无法取消申请退款";
                        return result;
                    }
                    #endregion

                    #region 把退还订单改为退还失败
                    var refundOrderEn = await refundOrderRepo.ModifyAuditRefundStatus(orderId: orderEn.ID);
                    if(refundOrderEn ==null || refundOrderEn.ID < 1)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "非退款审核状态，无法取消申请退款";
                        return result;
                    }
                    #endregion

                    #region 把审核中状态改为未退款
                    var orderRefundStatusEn = await promotionOrderRepo.ModifyAuditRefundStatus(orderId: orderEn.ID);
                    if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                    {
                        result.Code = CodeEnum.Toast.GetValue();
                        result.Message = "非退款审核状态，无法取消申请退款";
                        return result;
                    }
                    #endregion


                    #region 增加订单日志
                    orderLog.OperateDesc = "用户主动取消申请退款";
                    await orderLogRepo.InsertAsync(orderLog);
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
                        OperateDesc = "用户操作-->取消退款申请"
                    };
                    await refundOrderLogRepo.InsertAsync(refundOrderLog);
                    #endregion

                    if (request.IsCancelRefund)
                    {
                        freezeRequest.IsFreeze = false;
                        freezeRequest.ChangePeople = "撤销申请";
                        var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
                        if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Toast.GetValue();
                            result.Message = freezeResult.Message;
                            return result;
                        }
                    }

                }
                else
                {
                    result.Code = CodeEnum.Toast.GetValue();
                    result.Message = "不需要审核的退款单，无法申请取消退款";
                    return result;
                }
            }
            #endregion

            result.Code = CodeEnum.Success.GetValue();
            return result;
        }
        #endregion

        #region 身份证
        private string GetCardChart(string idCard)
        {
            if (string.IsNullOrEmpty(idCard))
            {
                //return "";
                return idCard;
            }
            else
            {
                //return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                //return idCard;
                try
                {

                    var idCardArr = idCard.Split(';');
                    if (idCardArr.Length == 1 && idCard.Length == 18)
                    {
                        return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                    }
                    else
                    {
                        return GetDZCardHideChart(idCardArr);
                    }
                }
                catch
                {
                    return idCard;
                }
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private string GetDZCardHideChart(string[] idCardArr)
        {
            var idCardStr = string.Empty;
            for (var i = 0; i < idCardArr.Length; i++)
            {
                int chartLength = idCardArr[i].Length / 3;
                if (string.IsNullOrEmpty(idCardStr))
                {
                    idCardStr = chartLength > 0 ? $"{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : idCardArr[i];
                }
                else
                {
                    idCardStr += chartLength > 0 ? $";{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : $";{idCardArr[i]}";
                }
            }
            return idCardStr;
        }
        #endregion

        #region 活动报名详细
        public async Task<ActivityInfoResponse> GetActivitySignDetail(ActivityInfoRequest request, long userId, int minutus, string payUrl)
        {
            var result = new ActivityInfoResponse();

            var model = new ActivityInfoModel();
            model.SessionID = request.SessionID;
            model.OrderID = request.OrderID;
            #region 参数判断
            if (request.MallID < 1 || request.PromotionID < 1 || userId < 1 || request.OrderID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询活动信息
            var promotionEn = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_promotionRepoGetAsync", async () =>
            {
                return await promotionRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.PromotionID);
            }, seconds: 60);
            if (promotionEn == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }

            model.IsHideFeeTip = promotionEn.IsHideFeeTip;
            #endregion

            #region 查询订单数据
            var promotionOrderEn = await HuiLocalCache<PromotionOrder>.Instance().GetCache($"{request.OrderID}_promotionOrderRepoGetAsync", async () =>
            {
                return await promotionOrderRepo.GetAsync(request.OrderID);
            }, seconds: 20);
            // 缓存命中后也必须校验订单归属及请求中的商场、活动。
            if (promotionOrderEn == null || promotionOrderEn.UserID != userId
                || promotionOrderEn.MallID != request.MallID || promotionOrderEn.PromotionID != request.PromotionID)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            // 多场次合单允许不传场次；传入场次时必须属于当前订单。
            if (request.SessionID > 0 && (promotionOrderEn.SessionID > 0
                ? promotionOrderEn.SessionID != request.SessionID
                : promotionOrderEn.SignSessions == null || !promotionOrderEn.SignSessions.Any(x => x.SessionID == request.SessionID)))
            {
                result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                return result;
            }
            if (promotionOrderEn.SignID > 0)
            {
                var signEn = await HuiLocalCache<PromotionSign>.Instance().GetCache($"{request.OrderID}_promotionSignRepoGetAsync", async () =>
                {
                    return await promotionSignRepo.GetAsync(promotionOrderEn.SignID);
                }, seconds: 20);
                if(signEn != null && signEn.ID > 0 && signEn.PSingleFieldValueList != null && signEn.PSingleFieldValueList.Count > 0)
                {
                    foreach(var item in signEn.PSingleFieldValueList)
                    {
                        try
                        {
                            if (!(item.Value == null || item.Value.ToLower().Contains("sp_mall") || item.Value.ToLower().EndsWith(".mp4")))
                            {
                                model.SignItems.Add(new SignItem(item.Desc, item.Value));
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }
            model.IDCard =string.IsNullOrEmpty(promotionOrderEn.IDCard)?"": GetCardChart(promotionOrderEn.IDCard);
            model.RealName = promotionOrderEn.RealName;


            if (request.IsSearchParentOrder)
            {
                if (!string.IsNullOrEmpty(promotionOrderEn.ParentOrderNo))
                {
                    model.ParentOrder = promotionOrderEn.ParentOrderNo;
                    var count = await promotionOrderRepo.GetOrderItemCountByParentNo(parentOrderNo: promotionOrderEn.ParentOrderNo);
                    model.ItemOrderCount = count > 0 ? count : 1;
                }
                else
                {
                    model.ParentOrder = promotionOrderEn.OrderNo;
                    model.ItemOrderCount = 1;
                }
            }
            model.RefundApplyTime = promotionOrderEn.RefundApplyTime.HasValue ? promotionOrderEn.RefundApplyTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            model.RefundComplateTime = promotionOrderEn.RefundComplateTime.HasValue ? promotionOrderEn.RefundComplateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            #endregion

            #region 判断是否使用多场次版本
            if(promotionOrderEn.SessionID < 1 && promotionOrderEn.SignSessions!=null && promotionOrderEn.SignSessions.Count>0)
            {
                #region 获取场次数据
                //var sessionList = await sessionRepo.GetSessionList(mallID: request.MallID, promotionID: request.PromotionID,sessionIDList: promotionOrderEn.SignSessions.Select(o => o.SessionID).ToList());
                var sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{promotionOrderEn.SignSessions.Select(o => o.SessionID).ToList()}_getsessionlist", async () =>
                {
                    return await sessionRepo.GetSessionList(mallID: request.MallID, promotionID: request.PromotionID, sessionIDList: promotionOrderEn.SignSessions.Select(o => o.SessionID).ToList());
                }, seconds: 60);

                model.ChoiseSessionCount = promotionOrderEn.SignSessions.Sum(o => o.Count);
                model.SessionComfirmList = new List<SessionComfirm>();
                foreach (var item in sessionList)
                {
                    var choiseSessionEn = promotionOrderEn.SignSessions.Find(x => x.SessionID == item.ID);
                    if (choiseSessionEn != null)
                    {
                        for (var i = 0; i < choiseSessionEn.Count; i++)
                        {
                            model.SessionComfirmList.Add(new SessionComfirm
                            {
                                SessionID = item.ID,
                                Name = item.Name,
                                SessionStartTime = item.SessionStartTime,
                                SessionEndTime = item.SessionEndTime,
                                EnterStartTime = item.EnterStartTime,
                                EnterEndTime = item.EnterEndTime
                            }); ;
                        }
                    }
                }
                #endregion

                #region 拼接返回数据
                model = CombineDetailV2(model: model, promotionEn: promotionEn, promotionOrderEn: promotionOrderEn, minutus: minutus, payUrl: payUrl, model.SessionComfirmList);
                #endregion
            }
            else
            {
                #region 多场次参数判断
                if (promotionEn.SessionType == PromotionSessionType.Multi && request.SessionID < 1)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                #endregion

                #region 查询场次信息
                var sessionEn = new PromotionSession();
                if (promotionEn.SessionType == PromotionSessionType.Multi)
                {
                    //多场次
                    sessionEn = await sessionRepo.GetAsync(x => x.ID == request.SessionID && x.IsDel == false);
                }
                else if (promotionEn.SessionType == PromotionSessionType.Single)
                {
                    //单场次
                    sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
                }
                else if (promotionEn.SessionType == PromotionSessionType.Cycle)
                {
                    //周期场次
                    sessionEn = await sessionRepo.GetAsync(x => x.PromotionID == request.PromotionID && x.IsDel == false);
                }
                if (sessionEn == null || sessionEn.ID < 1)
                {
                    result.Code = CodeEnum.ActivitySessionNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySessionNotExist.GetDesc();
                    return result;
                }
                #endregion
                #region 查询报名表数据
                var promotionSign = new PromotionSign();
                if (promotionOrderEn.SignID > 0)
                {
                    //promotionSign = await promotionSignRepo.GetAsync(promotionOrderEn.SignID);
                    promotionSign = await HuiLocalCache<PromotionSign>.Instance().GetCache($"{promotionOrderEn.SignID}_promotionsignrepogetasync", async () =>
                    {
                        return await promotionSignRepo.GetAsync(promotionOrderEn.SignID);
                    }, seconds: 20);
                }
                else
                {
                    promotionSign = await promotionSignRepo.GetSignListBySomeID(mallId: request.MallID, promotionId: request.PromotionID, sessionId: sessionEn.ID, userId: userId);
                    promotionSign = await HuiLocalCache<PromotionSign>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{sessionEn.ID}_{userId}_promotionsignrepogetsignlstbysomeid", async () =>
                    {
                        return await promotionSignRepo.GetSignListBySomeID(mallId: request.MallID, promotionId: request.PromotionID, sessionId: sessionEn.ID, userId: userId);
                    }, seconds: 20);
                }
                if (promotionSign == null || promotionSign.ID < 1)
                {
                    result.Code = CodeEnum.ActivitySignNotExist.GetValue();
                    result.Message = CodeEnum.ActivitySignNotExist.GetDesc();
                    return result;
                }
                #endregion
                #region 查询券数据
                var couponEn = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel();
                if (promotionOrderEn.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    var couponParam = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam();
                    couponParam.MallID = request.MallID;
                    couponParam.BusinessIDList = new List<string>() { promotionOrderEn.OrderNo };
                    couponParam.UserID = userId;
                    try
                    {
                        //var couponRespon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(couponParam);
                        var couponRespon = await HuiLocalCache<APIResponse<List<GetMyCouponListModel>>>.Instance().GetCache($"{request.MallID}_{promotionOrderEn.OrderNo}_{userId}_getmycouponlistasync", async () =>
                        {
                            return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(couponParam);
                        }, seconds: 20);

                        if (couponRespon.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.CouponSearchError.GetValue();
                            result.Message = couponRespon.Message;
                            return result;
                        }
                        if (couponRespon.Data == null || couponRespon.Data.Count < 1)
                        {
                            result.Code = CodeEnum.CouponSearchError.GetValue();
                            result.Message = "找不到对应的券信息";
                            return result;
                        }
                        couponEn = couponRespon.Data[0];
                    }
                    catch
                    {
                        result.Code = CodeEnum.CouponSearchError.GetValue();
                        result.Message = "查询券信息超时";
                        return result;
                    }
                }
                #endregion

                #region 拼接返回数据
                model = CombineDetail(model: model, promotionEn: promotionEn, promotionOrderEn: promotionOrderEn, minutus: minutus,
                                      payUrl: payUrl, couponEn: couponEn, promotionSign: promotionSign, sessionEn: sessionEn);
                #endregion
            }
            #endregion

            #region 增加特殊判断
            if(model.OrderStatus == 10)
            {
                model.SignStatus = 6;
            }else if (model.OrderStatus == 11)
            {
                model.SignStatus = 5;
            }
            if (model.SignStatus == 4)
            {
                model.AuditRefundRemark =string.IsNullOrEmpty(promotionOrderEn.AuditRefundRemark)? "您的报名申请已被驳回，详情请咨询商场客服" : promotionOrderEn.AuditRefundRemark;
            }
            #endregion

            result.Data = model;

            return result;
        }
        #endregion

        #region 拼接返回数据V2
        private ActivityInfoModel CombineDetailV2(ActivityInfoModel model,Promotion promotionEn,PromotionOrder promotionOrderEn, int minutus, string payUrl, List<SessionComfirm> sessionConfirmList)
        {
            model.Photo = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
            model.PromotionID = promotionEn.ID;
            model.OrderTypeName = "活动";
            model.Name = promotionEn.Name;
            model.SignStatus = 0;
            model.OrderStatus = GetOrderStatesV2(promotionOrderEn: promotionOrderEn, minutus: minutus);
            model.IsNotPayToCancel = promotionOrderEn.IsNotPayToCancel ? true : false;
            model.IsUseCoupon = false;
            model.IsExpire = false;
            model.SignDateTime = promotionOrderEn.CreateTime;
            model.OrderNo = promotionOrderEn.OrderNo;
            model.OrderDateTime = promotionOrderEn.CreateTime;
            model.OrderExpireTime = promotionOrderEn.CreateTime.AddMinutes(minutus);
            model.CurrentTime = DateTime.Now.AddSeconds(1);
            model.PayType = promotionOrderEn.PayType;
            model.Bonus = (double)promotionOrderEn.Bonus;
            model.BonusStatus = promotionOrderEn.BonusStatus;
            model.Amount = Math.Round((double)promotionOrderEn.Amount, 2);
            model.ActualPayAmount = promotionOrderEn.BenefitAmout>0? promotionOrderEn.ActualPayAmount:decimal.Round(promotionOrderEn.Amount,2);
            model.BenefitAmout =decimal.Round((promotionOrderEn.Amount - model.ActualPayAmount),2);// promotionOrderEn.BenefitAmout;
            model.PayStatus = promotionOrderEn.PayStatus;
            if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
            {
                model.PayUrl = payUrl.ToLower().Replace("{mallid}", promotionOrderEn.MallID.ToString()).Replace("{oid}", promotionOrderEn.PayCenterOrderID);
            }
            model.SessionType = promotionEn.SessionType;
            if (model.OrderStatus == 2 || (model.SignStatus == 3 && (model.OrderStatus == 0 || model.OrderStatus == 3)))
            {
                model.IsCanCancelOrder = true;
            }
            #region 如果未支付订单手动取消
            if (promotionOrderEn.IsNotPayToCancel)
            {
                model.OrderStatus = 6;
                model.IsCanCancelOrder = false;
            }
            #endregion
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunding)
            {
                model.OrderStatus = 8;
            }
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunded)
            {
                model.OrderStatus = 9;
            }
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.RefundAudit)
            {
                if (promotionEn.IsNeedSign && promotionEn.IsNeedFee && promotionEn.IsSupportRefund && promotionEn.IsRefundAudit)
                {
                    model.OrderStatus = 11;
                }
            }
            if (promotionOrderEn.IsRefundRejection)
            {
                model.OrderStatus = 10;
            }

            model.RefundReason = promotionOrderEn.RefundReason;
            model.CountDownHour = promotionEn.CountDownHour;
            if (promotionEn.IsNeedSign && promotionEn.IsNeedFee && promotionEn.IsSupportRefund && promotionEn.RefundDateType == 1)
            {
                model.IsShowRefundTips = true;
            }
            model.IsShowRefundBtn = promotionOrderEn.PayType != PromotionPayType.Free && promotionEn.IsSupportRefund && promotionOrderEn.RefundStatus == PromotionRefundStatus.NotRefund;// && !promotionOrderEn.IsRefundRejection;
            if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess)
            {
                model.IsShowRefundTips = false;
                model.IsShowRefundBtn = false;
            }
            if (model.OrderStatus == 11)
            {
                model.IsShowRefundBtn = true;
                model.IsShowRefundTips = false;
            }
            if (model.OrderStatus == 10)
            {
                model.IsShowRefundTips = false;
            }
            if (model.OrderStatus == 3 && model.IsShowRefundBtn == true)
            {
                // 申请退款  如果订单生成时得到的过期时间
                if (promotionOrderEn.AutoAuditEndTime.HasValue && promotionOrderEn.AutoAuditEndTime.Value <= DateTime.Now)
                {
                    model.IsShowRefundBtn = false;
                    model.IsShowRefundTips = false;
                }
            }
            if (promotionOrderEn.Version < 2)
            {
                model.IsShowRefundBtn = false;
                model.IsShowRefundTips = false;
            }

            if(model.IsShowRefundBtn && promotionEn.IsSupportRefund && promotionEn.RefundDateType ==2)
            {
                // 任意退场次结束15天内可退
                if (sessionConfirmList != null && sessionConfirmList.Count == 1)
                {
                    var sessionEn = sessionConfirmList[0];
                    if (sessionEn.SessionEndTime.AddDays(15) < DateTime.Now)
                    {
                        model.IsShowRefundBtn = false;
                    }
                }
            }

            return model;
        }

        private int GetOrderStatesV2(PromotionOrder promotionOrderEn, int minutus)
        {
            var orderStauts = 0;
            if (promotionOrderEn.SignStatus == PromotionSignStatus.UnAudited)
            {
                #region 订单状态
                if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                {
                    #region 单积分
                    if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                    {
                        orderStauts = 3;
                    }
                    else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                    {
                        orderStauts = 6;
                    }
                    else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                    {
                        orderStauts = 7;
                    }
                    else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                    {
                        orderStauts = 5;
                    }
                    #endregion
                }
                else if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                {
                    #region 包含支付

                    if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                    {
                        orderStauts = 2;
                    }
                    else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                    {
                        orderStauts = 3;
                    }
                    else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                    {
                        orderStauts = 4;
                    }
                    else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                    {
                        orderStauts = 5;
                    }
                    #endregion
                }
                #endregion
            }
            else
            {
                #region 订单状态
                if (promotionOrderEn.OrderStatus == PromotionOrderStatus.Expired)
                {
                    orderStauts = 6;
                }
                else if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile
                            && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess && promotionOrderEn.ExpireTime < DateTime.Now)
                {
                    orderStauts = 6;
                }
                else
                {
                    if (promotionOrderEn.PayType == PromotionPayType.AllBonus)
                    {
                        #region 单积分
                        if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingSuccess)
                        {
                            orderStauts = 3;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.DeductingFaile)
                        {
                            orderStauts = 6;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnSuccess)
                        {
                            orderStauts = 7;
                        }
                        else if (promotionOrderEn.BonusStatus == PromotionBonusStatus.ReturnFaile)
                        {
                            orderStauts = 5;
                        }
                        #endregion
                    }
                    else if (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed)
                    {
                        #region 包含支付

                        if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
                        {
                            orderStauts = 2;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.PaySuccess)
                        {
                            orderStauts = 3;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundSuccess)
                        {
                            orderStauts = 4;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.RefundFaile)
                        {
                            orderStauts = 5;
                        }
                        else if (promotionOrderEn.PayStatus == PromotionPayState.IsCancel)
                        {
                            orderStauts = 6;
                        }
                        #endregion
                    }
                    else if (promotionOrderEn.PayType == PromotionPayType.Free)
                    {
                        if (promotionOrderEn.OrderStatus == PromotionOrderStatus.AuditSuccess)
                        {
                            orderStauts = 3;
                        }
                    }
                }
                #endregion

                #region 如果超时 订单状态

                if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditFaile && promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess
                  && (promotionOrderEn.PayType == PromotionPayType.AllMoney || promotionOrderEn.PayType == PromotionPayType.Mixed))
                {
                    if (DateTime.Now.AddSeconds(1) >= promotionOrderEn.CreateTime.AddMinutes(minutus))
                    {
                        orderStauts = 6;
                    }
                }

                #endregion
            }
            return orderStauts;
        }
        #endregion

        #region 拼接返回数据
        private ActivityInfoModel CombineDetail(ActivityInfoModel model, Promotion promotionEn, PromotionOrder promotionOrderEn, 
            int minutus, string payUrl, Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListModel couponEn,
            PromotionSign promotionSign, PromotionSession sessionEn)
        {
            model.Photo = string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
            model.PromotionID = promotionEn.ID;
            model.OrderTypeName = "活动";
            model.Name = promotionEn.Name;
            model.SessionName = sessionEn.Name;
            model.CurrentTime = DateTime.Now.AddSeconds(1);
            #region 报名状态
            if (promotionOrderEn.SignStatus == PromotionSignStatus.SignSuccess)
            {
                model.SignStatus = 1;
            }
            else if (promotionOrderEn.SignStatus == PromotionSignStatus.SignFaile)
            {
                model.SignStatus = 2;
            }
            else if (promotionOrderEn.SignStatus == PromotionSignStatus.UnAudited)
            {
                model.SignStatus = 3;
            }
            if(promotionSign.AuditStatus== AuditStatus.AuditNo)
            {
                model.SignStatus = 4;
                model.AuditRefundRemark = string.IsNullOrEmpty(promotionOrderEn.AuditRefundRemark) ? "您的报名申请已被驳回，详情请咨询商场客服" : promotionOrderEn.AuditRefundRemark; ;
            }
            #endregion
            model.OrderStatus = GetOrderStatesV2(promotionOrderEn: promotionOrderEn, minutus: minutus);
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunding)
            {
                model.OrderStatus = 8;
            }
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.Refunded)
            {
                model.OrderStatus = 9;
            }
            if (promotionOrderEn.IsRefundRejection)
            {
                model.OrderStatus = 10;
            }
            if (promotionOrderEn.RefundStatus == PromotionRefundStatus.RefundAudit)
            {
                if (promotionEn.IsNeedSign && promotionEn.IsSupportRefund && promotionEn.IsRefundAudit)
                {
                    model.OrderStatus = 11;
                }
            }

            model.RefundReason = promotionOrderEn.RefundReason;
            model.CountDownHour = promotionEn.CountDownHour;
            if (promotionEn.IsNeedSign && promotionEn.IsSupportRefund && promotionEn.RefundDateType == 1)
            {
                model.IsShowRefundTips = true;
            }
            model.IsShowRefundBtn = promotionEn.IsSupportRefund && promotionOrderEn.RefundStatus == PromotionRefundStatus.NotRefund;// && !promotionOrderEn.IsRefundRejection;
            if (promotionOrderEn.OrderStatus != PromotionOrderStatus.AuditSuccess)
            {
                model.IsShowRefundTips = false;
                model.IsShowRefundBtn = false;
            }
            if (model.OrderStatus == 11)
            {
                model.IsShowRefundBtn = true;
                model.IsShowRefundTips = false;
            }
            if (model.OrderStatus == 10)
            {
                model.IsShowRefundTips = false;
            }
            if (model.OrderStatus == 3 && model.IsShowRefundBtn == true)
            {
                // 申请退款  如果订单生成时得到的过期时间
                if (promotionOrderEn.AutoAuditEndTime.HasValue && promotionOrderEn.AutoAuditEndTime.Value <= DateTime.Now)
                {
                    model.IsShowRefundBtn = false;
                    model.IsShowRefundTips = false;
                }

            }
            if (promotionOrderEn.Version < 2)
            {
                model.IsShowRefundBtn = false;
                model.IsShowRefundTips = false;
            }

            if(model.IsShowRefundBtn && promotionEn.IsSupportRefund && promotionEn.RefundDateType ==2)
            {
                if (sessionEn.SessionEndTime.AddDays(15) < DateTime.Now)
                {
                    model.IsShowRefundBtn = false;
                }
            }

            model.IsUseCoupon = couponEn.UseState == CouponCenter.Enum.UseCouponState.Used ? true : false;
            model.IsExpire = couponEn.UseState == CouponCenter.Enum.UseCouponState.Expire ? true : false;
            model.CouponID = couponEn.CouponID;
            model.CodeUrl = couponEn.CodeUrl;
            model.VCode = couponEn.VCode;
            model.SignDateTime = promotionSign.SignTime;
            model.ActivityDate = sessionEn.SessionStartDate;
            model.SessionStartTime = sessionEn.SessionStartTime;
            model.SessionEndTime = sessionEn.SessionEndTime;
            model.ConsumeStartTime = sessionEn.EnterStartTime;
            model.ConsumeEndTime = sessionEn.EnterEndTime;
            model.OrderNo = promotionOrderEn.OrderNo;
            model.OrderDateTime = promotionOrderEn.CreateTime;
            model.OrderExpireTime = promotionOrderEn.CreateTime.AddMinutes(minutus);
            model.Bonus = (double)promotionOrderEn.Bonus;
            model.Amount = Math.Round((double)promotionOrderEn.Amount,2);
            model.ActualPayAmount = promotionOrderEn.BenefitAmout > 0 ? promotionOrderEn.ActualPayAmount : decimal.Round(promotionOrderEn.Amount, 2);
            model.BenefitAmout = decimal.Round((promotionOrderEn.Amount - model.ActualPayAmount), 2);// promotionOrderEn.BenefitAmout;
            model.PayStatus = promotionOrderEn.PayStatus;
            model.IsNotPayToCancel = promotionOrderEn.IsNotPayToCancel ? true : false;
            model.PayType = promotionOrderEn.PayType;
            model.BonusStatus = promotionOrderEn.BonusStatus;
            model.SessionType = promotionEn.SessionType;
            if (promotionOrderEn.PayStatus == PromotionPayState.Watting)
            {
                model.PayUrl = payUrl.ToLower().Replace("{mallid}", promotionOrderEn.MallID.ToString()).Replace("{oid}", promotionOrderEn.PayCenterOrderID);
            }

            // 如果订单已支付待审核 或者  未支付  这两种情况可以取消活动报名
            if (model.OrderStatus == 2 || (model.SignStatus == 3 && (model.OrderStatus == 0 || model.OrderStatus == 3)))
            {
                model.IsCanCancelOrder = true;
            }
            #region 如果未支付订单手动取消
            if (promotionOrderEn.IsNotPayToCancel)
            {
                model.OrderStatus = 6;
                model.IsCanCancelOrder = false;
            }
            #endregion

            return model;
        }

        #endregion

        #region 修改数据

        public async Task Revise()
        {
            await promotionSignRepo.Revise();

            await promotionOrderRepo.Revise();
        }

        #endregion
    }
}
