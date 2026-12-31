using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ClientFixedModel;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.Service.Interf;
using MongoDB.Driver;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActivityItemEntity = Mc.Mall.Entity.Promotion;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 订单
    /// </summary>
    public class ActivityOrderService
    {
        #region 仓储与构造
        private readonly PromotionRepo promotionRepo;
        private readonly PromotionSessionRepo sessionRepo;
        private readonly PromotionOrderRepo orderRepo;
        private readonly PromotionOrderLogRepo orderLogRepo;
        private readonly PromotionRefundOrderRepo refundOrderRepo;
        private readonly PromotionRefundOrderLogRepo refundOrderLogRepo;
        private readonly PromotionSignRepo promotionSignRepo;
        private readonly PromotionTaskRepo taskRepo;
        private readonly ActivityRefundTaskRepo refundTaskRepo;
        private readonly PromotionSessionRedisRepo proSessionRepo_Redis;
        private readonly ActivitySignStatisticsRepo activitySignStatRepo;
        private readonly PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        private readonly PromotionCategoryRepo ptRepo;
        private readonly ActivityCustomizedRefundTaskRepo customizeTaskRepo;
        private readonly ActivityDiscountRefundRecordRepo discountRefundRecordRepo;
        private readonly CouponUseInfoRepo useCouponReop;
        private readonly ActivityRemindService activityRemindService;
        private readonly MallService mallService;
        private readonly ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo;
        private readonly ActNotifyTaskRepo actNotifyTaskRepo;
        private readonly ActCycleLimitService actCycleLimitService;
        private readonly ActSignRecordRepo actSignRecordRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityOrderService(PromotionRepo promotionRepo, PromotionSessionRepo sessionRepo,
            PromotionOrderRepo orderRepo, PromotionOrderLogRepo orderLogRepo,
            PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo,
            PromotionSignRepo promotionSignRepo, PromotionTaskRepo taskRepo, ActivityRefundTaskRepo refundTaskRepo,
            PromotionSessionRedisRepo proSessionRepo_Redis, ActivitySignStatisticsRepo activitySignStatRepo,
            PromotionResetDiscountTaskRepo promotionDiscountTaskRepo, PromotionCategoryRepo ptRepo,
            ActivityCustomizedRefundTaskRepo customizeTaskRepo, CouponUseInfoRepo useCouponReop,
            ActivityDiscountRefundRecordRepo discountRefundRecordRepo, ActivityRemindService activityRemindService,
            MallService mallService, ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo, ActNotifyTaskRepo actNotifyTaskRepo,
            ActCycleLimitService actCycleLimitService, ActSignRecordRepo actSignRecordRepo)
        {
            this.promotionRepo = promotionRepo;
            this.sessionRepo = sessionRepo;
            this.orderRepo = orderRepo;
            this.orderLogRepo = orderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.taskRepo = taskRepo;
            this.refundTaskRepo = refundTaskRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
            this.activitySignStatRepo = activitySignStatRepo;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
            this.ptRepo = ptRepo;
            this.customizeTaskRepo = customizeTaskRepo;
            this.useCouponReop = useCouponReop;
            this.discountRefundRecordRepo = discountRefundRecordRepo;
            this.activityRemindService = activityRemindService;
            this.mallService = mallService;
            this.activityExpiredRrefundTaskRepo = activityExpiredRrefundTaskRepo;
            this.actNotifyTaskRepo = actNotifyTaskRepo;
            this.actCycleLimitService = actCycleLimitService;
            this.actSignRecordRepo = actSignRecordRepo;
        }
        #endregion

        #region 支付完成回调
        /// <summary>
        /// 支付完成回调
        /// </summary>
        /// <param name="payNotify"></param>
        /// <returns></returns>
        public async Task<ResponseModel> PayOrderCallBack(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            PayType payType = (PayType)payNotify.PayChannel;
            ResponseModel response = new ResponseModel();

            #region 数据校验
            var order = await orderRepo.GetAsync(x => x.OrderNo == payNotify.OrderNo);
            if (order == null)
            {
                //订单不存在
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "找不到订单号";
                return response;
            }
            if (!order.IsUseDiscount)
            {
                if (order.Amount != payNotify.Amount)
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "订单处理异常！原因：支付金额非法";
                    return response;
                }
            }
            else
            {
                if (order.ActualPayAmount != payNotify.Amount)
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "订单处理异常！原因：支付金额非法";
                    return response;
                }
            }
            if (order.PayStatus != PromotionPayState.Watting)
            {
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "此订单已支付完成，无需重复通知";
                return response;
            }
            if(order.PayStatus == PromotionPayState.Watting && order.OrderStatus == PromotionOrderStatus.Expired)
            {
                // 增加退款
                await RefundPay(order);
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已过期，无需通知";
            }
            #endregion

            #region 查询活动信息
            var promotionEn = await promotionRepo.GetAsync(x => x.ID == order.PromotionID && x.MallID == order.MallID);
            if (promotionEn == null)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "活动不存在";
                return response;
            }
            #endregion

            #region 判断如果是新版走新接口
            if (order.SignIDList != null && order.SignIDList.Count > 0)
            {
                return await PayOrderCallBackV3(payNotify: payNotify, order: order, promotionEn: promotionEn);
            }
            #endregion

            #region 查询场次信息
            var sessionEn = await sessionRepo.GetAsync(id: order.SessionID);
            if (sessionEn == null)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "场次不存在";
                return response;
            }
            #endregion

            #region 查询报名记录
            var promotionSignEn = await promotionSignRepo.GetByOtherID(mallID: order.MallID, promotionID: order.PromotionID, sessionID: order.SessionID, userID: order.UserID);
            if (promotionSignEn == null)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "报名记录不存在";
                return response;
            }
            #endregion

            #region 支付成功通知有多次调用 这边需判断  如果订单已经处理了 则不需要执行之后的数据
            if (order.OrderStatus == PromotionOrderStatus.Payed)
            {
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "此订单已通知，无需重复通知";
                return response;
            }
            #endregion

            #region 支付成功更改订单状态

            #region 支付成功先把订单状态更改为已支付状态
            var currentOrder = await orderRepo.GetAsync(id: order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (currentOrder != null && currentOrder.PayStatus == PromotionPayState.IsCancel)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已取消";
                return response;
            }
            var parentOrderEn = await orderRepo.ModifyOrderPayStatus(id: order.ID);
            if (parentOrderEn == null)
            {
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "此订单已通知，无需重复通知";
                return response;
            }
            #endregion

            //更改订单状态
            var tupleOrder13 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 2, payCenterOrderID: payNotify.PayOrderId,
                               payChannel: (Mc.Mall.Enum.PayType)payNotify.PayChannel, payStatus: PromotionPayState.PaySuccess);

            #region 是否支持过期自动退款
            if (order.IsAutoExpiredRefund)
            {
                // 增加任务
                await activityExpiredRrefundTaskRepo.InsertAsync(new ActivityExpiredRrefundTask()
                {
                    MallID = order.MallID,
                    OrderID = order.ID,
                    AutoExpiredTime = sessionEn.SessionEndTime.AddMinutes(5),
                    ShopID = order.ShopID,
                    Status = PromotionTaskStatus.Queue,
                    Desc = "",
                    CreateTime = DateTime.Now
                });
            }
            #endregion

            //增加订单日志
            await orderLogRepo.InsertAsync(tupleOrder13.Item1);
            #endregion

            #region 判断是否需要审核
            if (promotionEn.IsAudit)
            {
                //修改审核状态
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == promotionSignEn.ID,
                    PromotionSignRepo.Update.Set(nameof(PromotionSign.AuditStatus), AuditStatus.NotAudit).Set(nameof(PromotionSign.IsInValidate), false));
                //待审核之后再修改报名状态
                PushAuditingToMQ(order: order, actEn: promotionEn);
            }
            else
            {
                #region 成功则发券

                //把报名记录里面的是否无效数据改为false
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == promotionSignEn.ID,
                    PromotionSignRepo.Update.Set(nameof(PromotionSign.IsInValidate), false));

                var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                coupReq.IsAllSuccess = true;
                coupReq.MallID = order.MallID;
                coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                var userCouponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                {
                    BussinessID = order.OrderNo,
                    //NickName = nickName,
                    UserName = order.UserName,
                    //CardNo = request.CardNo,
                    Mobile = order.Mobile,
                    PICMID = promotionEn.RewardPlanList[0].RefID,
                    TraceID = order.OrderNo,
                    UserID = order.UserID,
                    EnableTimeC = sessionEn.EnterStartTime,
                    OverdueTimeC = sessionEn.SessionEndTime > DateTime.Now.AddYears(3) ? DateTime.Now.AddYears(3).AddSeconds(-1) : sessionEn.SessionEndTime,
                    EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime)
                };
                if (GetNameChart(order.RealName) != "")
                {
                    userCouponRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                                {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(order.RealName)
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue = GetCardChart(order.IDCard)
                                    }
                    };
                }
                coupReq.UserList.Add(userCouponRequest);
                try
                {
                    Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                               sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                    if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        //发券失败 原则上不会出现
                        await ModifyBonusFail(promotion: promotionEn, orderId: order.ID, orderNo: order.OrderNo, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: order.UserID, tryCount: 3, actionTypeDesc: "发券");
                        //更改订单状态
                        var tupleOrder1 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder1.Item1);

                        response.Code = CodeEnum.Fail.GetValue();
                        response.Message = sendResult.Message;
                        return response;
                    }
                    var resModel = sendResult.Data.FirstOrDefault();
                    if (resModel.Code != Coupon.API.ClientCode.APIClientCode.CouponReceive && resModel.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        //发券失败 原则上不会出现
                        await ModifyBonusFail(promotion: promotionEn, orderId: order.ID, orderNo: order.OrderNo, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: order.UserID, tryCount: 3, actionTypeDesc: "发券");
                        //更改订单状态
                        var tupleOrder11 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder11.Item1);

                        response.Code = CodeEnum.Fail.GetValue();
                        response.Message = resModel.CodeMsg;
                        return response;
                    }
                    #region 发券成功 并把订单状态更改为交易成功
                    //更改订单状态
                    var tupleOrder12 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess,
                                                         orderStatus: PromotionOrderStatus.AuditSuccess);
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrder12.Item1);

                    //报名成功 修改报名状态以及券ID
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == promotionSignEn.ID,
                    PromotionSignRepo.Update.Set(nameof(promotionSignEn.CouponID), resModel.CVIID).Set(nameof(promotionSignEn.Status), Status.Normal));
                    response.Code = CodeEnum.Success.GetValue();
                    #endregion

                    #region 报名成功后推送消息通知（前提是不需要审核）
                    if (!promotionEn.IsAudit)
                    {
                        #region 推送消息通知 -- 主动通知去掉
                        /*try
                        {
                            var mallListResponse = await mallService.GetListByMidList(new List<long> { promotionEn.MallID });
                            var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            //parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                            parameters.Add("activityTime", sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                            parameters.Add("activityId", promotionEn.ID.ToString());
                            parameters.Add("activityName", promotionEn.Name);
                            parameters.Add("activityAddress", mallName);
                            TemplateMessage templateMessage = new TemplateMessage()
                            {
                                BusinessId = promotionEn.ID.ToString(),
                                BusinessModuleId = "activity",
                                BusinessNodeId = "activitysignsuccess",
                                MallId = (int)promotionEn.MallID,
                                Parameters = parameters,
                                UserId = order.UserID
                            };
                            TemplateMessageService.Instance.SendAsync(templateMessage);
                            //推送消息
                            var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                            {
                                Event = "activitysignsuccess",
                                Module = "activity",
                                MallId = (int)promotionEn.MallID,
                                Parameters = parameters,
                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = order.UserID },
                            };
                            var result = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                        }
                        catch (Exception ex) { }*/
                        #endregion

                        //if (order.IsEmpower) //20250319与产品、消息研发确认 无须管是否授权，业务端只管调用，是否发放消息端判断
                        //{
                            var parentCategory = await ptRepo.GetParentCategory(mallid: promotionEn.MallID);
                            var time = DateTime.Now;
                            if (parentCategory.SendTimeType == 0)
                            {
                                #region 活动前多少小时
                                time = sessionEn.EnterStartTime.AddHours(-parentCategory.PreHours);
                                #endregion
                            }
                            else
                            {
                                #region 活动前多少天
                                time = sessionEn.EnterStartTime.Date.AddDays(-parentCategory.PreDays);
                                if (parentCategory.PreTime.HasValue)
                                {
                                    var parentPreTime = parentCategory.PreTime.Value;
                                    time = time.AddHours(parentPreTime.Hour)
                                               .AddMinutes(parentPreTime.Minute)
                                               .AddSeconds(parentPreTime.Second);
                                }
                                #endregion
                            }
                            await activityRemindService.ActivityRemind(activityEn: promotionEn, sessionID: sessionEn.ID, userID: order.UserID, sendTime: time, authApplyID: order.AuthApplyID);
                        // }
                    }
                    #endregion

                    #region 报名成功事件入队（前提是不需要审核）
                    if (!promotionEn.IsAudit)
                    {
                        try
                        {
                            Mc.PromotionMQ.Client.ActivitySignMQ.GetInstance.Publish(new FixedActivitySignMQModel
                            {
                                IsAudit = false,
                                MallID = promotionEn.MallID,
                                PromotionID = promotionEn.ID,
                                PromotionName = promotionEn.Name,
                                SignTime = promotionSignEn.SignTime,
                                UID = promotionSignEn.UID,
                                SignedCount = 1,
                                OrderID = order.ID,
                                BusinessTaskID = order.BusinessTaskID,
                                BusinessShareID = order.BusinessShareID
                            });
                        }
                        catch (Exception ex) { }

                    }
                    #endregion

                    await SignSuccess(mallId: order.MallID, userId: order.UserID, true);
                }
                catch (Exception ex)
                {
                    //发券失败 原则上不会出现
                    await ModifyBonusFail(promotion: promotionEn, orderId: order.ID, orderNo: order.OrderNo, sessionId: sessionEn.ID, actionType: ActionType.SendCoupon, userId: order.UserID, actionTypeDesc: "发券");
                    //更改订单状态
                    var tupleOrder1 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                    response.Code = CodeEnum.Fail.GetValue();
                    response.Message = ex.Message;
                    return response;
                }
                #endregion
            }
            #endregion

            return response;
        }

        #endregion

        #region 退款完成时回调
        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <returns></returns>
        public async Task<ResponseModel> RefundCallback(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            ResponseModel result = new ResponseModel();

            #region 参数判断
            if (refundNotify == null)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "Mc.PayCenter.Protocol.AppRefundNotify is null";
                return result;
            }
            var refundTaskEn = await refundTaskRepo.GetRefundTaskByOrderID(taskNo: refundNotify.RefundNo);
            if (refundTaskEn != null && refundTaskEn.ID > 0)
            {
                return await RefundRetracement(refundNotify: refundNotify, promotionTaskEn: refundTaskEn);
            }
            else
            {
                var customizedTask = await customizeTaskRepo.GetCustomizedRefundTaskByTaskNo(taskNo: refundNotify.RefundNo);
                if (customizedTask != null && customizedTask.ID > 0)
                {
                    return await CustomizedRefund(refundNotify: refundNotify, refundTask: customizedTask);
                }
                else
                {
                    var promotionTaskEn = await taskRepo.GetPromotionTaskByOrderID(taskNo: refundNotify.RefundNo);
                    if (promotionTaskEn == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "没找到相关的任务信息";
                        return result;
                    }
                    var orderEn = await orderRepo.GetOrderByID(id: promotionTaskEn.OrderID);
                    if (orderEn == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "没找到相关的订单信息";
                        return result;
                    }
                    var promotionEn = await promotionRepo.GetPromotionByID(id: promotionTaskEn.PromotionID, mallId: orderEn.MallID);
                    if (promotionEn == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "没找到相关的活动信息";
                        return result;
                    }
                    #endregion

                    #region 查看退单是否已经回调
                    if (refundNotify.Success)
                    {
                        //如果支付状态为退款成功则直接退出
                        if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
                        {
                            result.Code = CodeEnum.ParamsError.GetValue();
                            result.Message = "此订单已通知，无需重复通知";
                            return result;
                        }
                    }
                    #endregion
                    //await DeclarePayTask(mallID: orderEn.MallID, orderNo: refundNotify.RefundNo, payCenterOrderID: refundNotify.RefundId);

                    #region 退款失败
                    if (!refundNotify.Success)
                    {
                        // 与支付中心确认，只有退款成功的才会通知 失败不通知
                        result.Message = refundNotify.ErrMsg;
                        return result;
                    }
                    #endregion

                    #region 退款成功修改订单与退单状态
                    //更改订单状态
                    var tupleOrderPro = await orderRepo.ModifyOrderStatusByPay(id: orderEn.ID, type: 2, payCenterOrderID: orderEn.PayCenterOrderID, payChannel: orderEn.PayChannel,
                        payStatus: PromotionPayState.RefundSuccess, refundTime: refundNotify.RefundTime, isSupportRefund: true);
                    //增加订单日志
                    await orderLogRepo.InsertAsync(tupleOrderPro.Item1);

                    var tupleRefundItem = await refundOrderRepo.ModifyRefundOrderByPay(orderId: orderEn.ID, modifyType: 1, updatorID: 0, updator: "系统任务",
                        payCenterRefundOrderID: refundNotify.RefundId, refundStatus: PromotionPayState.RefundSuccess, refundTime: refundNotify.RefundTime);
                    if (tupleRefundItem.Item2)
                    {
                        await refundOrderLogRepo.InsertAsync(tupleRefundItem.Item1);
                    }
                    #endregion

                    #region 退款成功了 然后退积分或库存
                    var refundBonusSuccess = true;
                    #region 判断是否需要退积分
                    if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
                    {
                        #region 退积分
                        var jsonStr = new { BID = promotionEn.ID, BName = promotionEn.Name };
                        #region 调用接口参数
                        //var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                        //{
                        //    UserID = orderEn.UserID,
                        //    MallID = orderEn.MallID,
                        //    Bonus = orderEn.Bonus,
                        //    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu_Return,
                        //    BonusTime = DateTime.Now,
                        //    RefID = orderEn.OrderNo,
                        //    Reason = "积分参加活动（退积分）",
                        //    Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
                        //};
                        var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
                        {
                            AppChannelID = promotionEn.ID.ToString(),
                            AppChannelName = promotionEn.Name,
                            BusinessSourceID = 7,
                            MallID = orderEn.MallID,
                            UserID = orderEn.UserID,
                            RefID = string.IsNullOrEmpty(orderEn.ParentOrderNo)? orderEn.OrderNo:orderEn.ParentOrderNo,
                            BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                            Bonus = orderEn.Bonus,
                            RollBackRefID = $"T_{orderEn.OrderNo}",
                            Reason = "积分参加活动（回滚）",
                            Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
                        };
                        #endregion

                        #region 调用退积分方法
                        try
                        {
                            //var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                            var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(bonusRevokeRequest);
                            if (bonusResponse.Code != CodeEnum.Success.GetValue())
                            {
                                #region 退积分失败则新建任务
                                refundBonusSuccess = false;

                                //金额退还成功积分失败则新建任务，并把当前任务置为结束
                                var newTaskID = await AddpromotionTask(order: orderEn, actionType: (ActionType.RefundBonus | ActionType.RefundStock), desc: string.Format("关联任务单【{0}】", orderEn.ID), tryCount: 3, actionTypeDesc: "退积分+退库存",isRefundStock:promotionTaskEn.IsRefundStock);

                                var desc = string.Format("金额退还成功,积分退还失败【{0}】,新建任务【{1}】", bonusResponse.Message, newTaskID);
                                await taskRepo.ModifyStatus(id: promotionTaskEn.ID, msg: desc);
                                #endregion
                            }
                            else
                            {
                                #region 积分退还成功则修改订单状态
                                //更改订单状态
                                var tupleOrder = await orderRepo.ModifyOrderStatusByPay(id: orderEn.ID, type: 1, bonusStatus: PromotionBonusStatus.ReturnSuccess);
                                //增加订单日志
                                await orderLogRepo.InsertAsync(tupleOrder.Item1);

                                var tupleRefundItem1 = await refundOrderRepo.ModifyRefundOrderByPay(orderId: orderEn.ID, modifyType: 2, updatorID: 0, updator: "任务退",
                                    bonusStatus: PromotionBonusStatus.ReturnSuccess);
                                if (tupleRefundItem1.Item2)
                                {
                                    await refundOrderLogRepo.InsertAsync(tupleRefundItem1.Item1);
                                }
                                #endregion
                            }
                        }
                        catch
                        {
                            refundBonusSuccess = false;
                            var newTaskID = await AddpromotionTask(order: orderEn, actionType: (ActionType.RefundBonus | ActionType.RefundStock), desc: string.Format("关联任务单【{0}】", orderEn.ID), tryCount: 3, actionTypeDesc: "退积分+退库存", isRefundStock: promotionTaskEn.IsRefundStock);

                            var desc = string.Format("金额退还成功,调用积分退还接口报错,新启任务【{0}】", newTaskID);
                            await taskRepo.ModifyStatus(id: promotionTaskEn.ID, msg: desc);
                        }
                        #endregion

                        #endregion
                    }
                    #endregion

                    #region 退库存 默认成功
                    if (refundBonusSuccess && (promotionTaskEn.ActionType & ActionType.RefundStock) == ActionType.RefundStock)
                    {
                        #region 退库存
                        await sessionRepo.ModifySessionStore(id: orderEn.SessionID, storeCount: 1);

                        #region 库存退成功则修改订单状态
                        //更改订单状态
                        var tupleOrder = await orderRepo.ModifyOrderStatusByPay(id: orderEn.ID, type: 4, orderStatus: PromotionOrderStatus.AuditFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder.Item1);

                        var tupleRefundItem1 = await refundOrderRepo.ModifyRefundOrderByPay(orderId: orderEn.ID, modifyType: 3, updatorID: 0, updator: "任务退",
                            refundOrderStatus: PromotionRefundOrderStatus.RefundSuccess);
                        if (tupleRefundItem1.Item2)
                        {
                            await refundOrderLogRepo.InsertAsync(tupleRefundItem1.Item1);
                        }
                        #endregion

                        #region 报名记录更改为报名失败
                        await promotionSignRepo.ModifySignStatus(id: promotionTaskEn.SignID);

                        await taskRepo.CompleteTask(id: promotionTaskEn.ID);
                        #endregion

                        #endregion

                        #region 库存退之后 Redis库存也退回

                        string key = string.Format("HD_User_{0}_{1}_{2}", promotionTaskEn.PromotionID, promotionTaskEn.SessionID, promotionTaskEn.UserID);
                        //减少场次库存失败 则释放用户Redis
                        TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                        string session_Key = string.Format("HD_{0}_{1}", promotionTaskEn.PromotionID, promotionTaskEn.SessionID);
                        if (proSessionRepo_Redis.Exists(key: session_Key))
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);

                        #endregion

                        #region 退还统计数据
                        await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, userID: promotionTaskEn.UserID);
                        #endregion
                        #region 退还场次统计数据
                        await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID,
                                                                        promotionID: orderEn.PromotionID,
                                                                        userID: promotionTaskEn.UserID,
                                                                        sessionID: promotionTaskEn.SessionID);
                        #endregion

                        #region 查询订单是否有关联名额限制周期数据
                        if(promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value && promotionEn.IsSignCycleLimit &&
                           promotionEn.CyclePersionLimit > 0 && promotionEn.CycleSessionLimit > 0)
                        {
                            await actCycleLimitService.DeductionLimit(order: orderEn);
                        }
                        #endregion

                    }
                    #endregion

                    #endregion

                    #region 判断此次退款是否已经退了父类订单下所有的 如果是的则退优惠核心 否则不予处理
                    if (promotionEn.IsJoinDiscount.HasValue && promotionEn.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(promotionEn.CommpageID) &&
                                   !string.IsNullOrEmpty(orderEn.RightsID) && !string.IsNullOrEmpty(orderEn.SerialNo))
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(orderEn.ParentOrderNo))
                            {
                                await ReceiveRollBack(promotion: promotionEn, userID: orderEn.UserID, commPageRightID: orderEn.RightsID, commPageGuid: orderEn.SerialNo);
                            }
                            else
                            {
                                // 查询父类订单
                                var parentOrderEn = await orderRepo.GetOrderByOrderNoByPay(orderNo: orderEn.ParentOrderNo);
                                if (parentOrderEn.SignIDList != null && parentOrderEn.SignIDList.Count > 0)
                                {
                                    // 查询已经退款的子订单数量
                                    var count = await orderRepo.GetResetOrderCountByPay(parentOrderNo: orderEn.ParentOrderNo);
                                    if (count >= parentOrderEn.SignIDList.Count)
                                    {
                                        await ReceiveRollBack(promotion: promotionEn, userID: orderEn.UserID, commPageRightID: orderEn.RightsID, commPageGuid: orderEn.SerialNo);
                                    }
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                    #endregion

                    #region 退款通过后等于此次报名作废了，那么减少
                    var remindEn = await activityRemindService.ReduceSuccessCount(activityID: orderEn.PromotionID,
                                                                               userID: orderEn.UserID,
                                                                               sessionID: orderEn.SessionID);
                    if (remindEn == null)
                    {
                        remindEn = await activityRemindService.GetRemind(activityID: orderEn.PromotionID,
                                                                      userID: orderEn.UserID,
                                                                      sessionID: orderEn.SessionID);
                        if (remindEn != null)
                        {
                            await activityRemindService.CompleteTask(id: remindEn.ID);
                        }
                    }
                    else if (remindEn != null && remindEn.RemindCount < 1)
                    {
                        await activityRemindService.CompleteTask(id: remindEn.ID);
                    }
                    #endregion

                    #region 判断是否需要回滚优惠核心
                    if (!string.IsNullOrEmpty(orderEn.OrderRecord) && !string.IsNullOrEmpty(orderEn.OrderRightsID) && orderEn.BenefitAmout > 0)
                    {
                        #region 判断是否退款了父类订单下的所有订单
                        if (string.IsNullOrEmpty(orderEn.ParentOrderNo))
                        {
                            try
                            {
                                var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                                {
                                    MallID = orderEn.MallID,
                                    BusiType = 3,
                                    //BusiID = orderEn.PromotionID.ToString(),
                                    BusinessID = orderEn.ID.ToString(),
                                    UID = orderEn.UserID
                                });
                                //await prefService.RollbackDiscounts(order: orderEn);
                                if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                                {
                                    await AddActivityDiscount(orderEn);
                                }
                                else
                                {
                                    orderEn.OrderRightsID.Split(',').ToList().ForEach(x =>
                                             useCouponReop.DeleteOneAsync(u => u.MallID == orderEn.MallID && u.UID == orderEn.UserID && u.CouponCode == x));
                                }
                            }
                            catch (Exception ex)
                            {
                                await AddActivityDiscount(orderEn, desc: ex.Message);
                            }
                            await orderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog()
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
                            var parentOrderEn = await orderRepo.GetOrderByOrderNoByPay(orderNo: orderEn.ParentOrderNo);
                            if (parentOrderEn.SignIDList != null && parentOrderEn.SignIDList.Count > 0)
                            {
                                var count = await orderRepo.GetResetOrderCountByPay(parentOrderNo: orderEn.ParentOrderNo);
                                if (count >= parentOrderEn.SignIDList.Count)
                                {
                                    //await prefService.RollbackDiscounts(order: orderEn);
                                    try
                                    {
                                        var discountResult = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                                        {
                                            MallID = orderEn.MallID,
                                            BusiType = 3,
                                            //BusiID = orderEn.PromotionID.ToString(),
                                            BusinessID = parentOrderEn.ID.ToString(),
                                            UID = orderEn.UserID
                                        });
                                        if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                                        {
                                            await AddActivityDiscount(parentOrderEn);
                                        }
                                        else
                                        {
                                            orderEn.OrderRightsID.Split(',').ToList().ForEach(x =>
                                                     useCouponReop.DeleteOneAsync(u => u.MallID == orderEn.MallID && u.UID == orderEn.UserID && u.CouponCode == x));
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        await AddActivityDiscount(parentOrderEn, desc: ex.Message);
                                    }
                                    await orderLogRepo.InsertAsync(new Mall.Entity.PromotionOrderLog()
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

                    #region 发布退款订阅
                    try
                    {
                        if (orderEn.CouponStatus == PromotionCouponStatus.SendSuccess)
                        {
                            var signEn = await promotionSignRepo.GetAsync(promotionTaskEn.SignID);
                            var model = new Mc.ActivitySignMQ.Client.ActivitySignRefundMQItem()
                            {
                                MallID = orderEn.MallID,
                                ActID = promotionTaskEn.PromotionID,
                                OrderID = promotionTaskEn.OrderID,
                                SessionID = promotionTaskEn.SessionID,
                                UserID = promotionTaskEn.UserID,
                                SignTime = signEn != null ? signEn.SignTime.ToString("yyyy-MM-dd HH:mm:ss") : "",
                                RefundTime = promotionTaskEn.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                RefundCount = 1
                            };
                            Mc.ActivitySignMQ.Client.ActivitySignRefundMQ.GetInstance.Publish(model);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion

                    return result;
                }
            }
        }

        #endregion


        public async Task<ResponseModel> PayOrderCallBackV3(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify, PromotionOrder order, ActivityItemEntity promotionEn)
        {
            PayType payType = (PayType)payNotify.PayChannel;
            ResponseModel response = new ResponseModel();

            #region 查询场次信息
            var sessionList = await sessionRepo.GetSessionList(mallID: order.MallID, promotionID: promotionEn.ID,
                                                               sessionIDList: order.SignSessions.Select(o => o.SessionID).ToList());
            if (sessionList == null || sessionList.Count < 1)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "场次不存在";
                return response;
            }
            #endregion

            bool isMultiSession = sessionList[0].IsMultiSession;

            #region 查询报名记录
            var signList = await promotionSignRepo.GetSignList(mallID: order.MallID, promotionID: promotionEn.ID, signIDList: order.SignIDList);
            if (signList == null || signList.Count < 1)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "报名记录不存在";
                return response;
            }
            #endregion

            #region 支付成功通知有多次调用 这边需判断  如果订单已经处理了 则不需要执行之后的数据
            if (order.OrderStatus == PromotionOrderStatus.Payed)
            {
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "此订单已通知，无需重复通知";
                return response;
            }
            #endregion

            #region 支付成功

            #region 把订单状态改为已支付
            /*var parentOrderEn = await orderRepo.ModifyOrderStatusByRunStatus(id: order.ID);
            if (parentOrderEn == null)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已取消";
                return response;
            }*/
            var currentOrder = await orderRepo.GetAsync(id: order.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (currentOrder != null && currentOrder.PayStatus == PromotionPayState.IsCancel)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已取消";
                return response;
            }
            var parentOrderEn = await orderRepo.ModifyOrderPayStatus(id: order.ID);
            if (parentOrderEn == null)
            {
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "此订单已通知，无需重复通知";
                return response;
            }
            #endregion

            #region 更改订单支付状态
            //更改订单状态
            var tupleOrder13 = await orderRepo.ModifyOrderStatusByPay(id: order.ID, type: 2, payCenterOrderID: payNotify.PayOrderId,
                               payChannel: (Mc.Mall.Enum.PayType)payNotify.PayChannel, payStatus: PromotionPayState.PaySuccess,
                               isMultiSession: isMultiSession);
            //增加订单日志
            await orderLogRepo.InsertAsync(tupleOrder13.Item1);
            #endregion

            #endregion

            #region 拆单
            // order有修改需要重新查询
            order = await orderRepo.GetOrder(orderID: order.ID);
            var childOrderList = await SplitTheOrder(order: order, signList: signList, activityEntity: promotionEn, sessionList: sessionList);
            #endregion

            #region 判断是否需要审核
            if (promotionEn.IsAudit)
            {
                #region 需要审核
                // 报名状态改为未审核
                await promotionSignRepo.ModifySignInValidate(mallID: order.MallID, promotionID: order.PromotionID, userID: order.UserID,
                                                                     signIdList: order.SignIDList, type: 1);

                PushAuditingToMQ(order: order, actEn: promotionEn);

                return response;
                #endregion
            }
            else
            {
                #region 不需要审核 直接发券
                //把报名记录里面的是否无效数据改为false                   
                await promotionSignRepo.ModifySignInValidate(mallID: order.MallID, promotionID: order.PromotionID, userID: order.UserID,
                                                                     signIdList: order.SignIDList);
                #region 拼接发券参数
                var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                coupReq.IsAllSuccess = true;
                coupReq.MallID = order.MallID;
                coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                foreach (var orderItem in childOrderList)
                {
                    var sessionEn = sessionList.Find(x => x.ID == orderItem.SessionID);
                    if (sessionEn != null)
                    {
                        var userCouponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                        {
                            BussinessID = orderItem.OrderNo,
                            //NickName = orderItem.UserName,
                            UserName = orderItem.UserName,
                            //CardNo = orderItem.CardNo,
                            Mobile = orderItem.Mobile,
                            PICMID = promotionEn.RewardPlanList[0].RefID,
                            TraceID = orderItem.OrderNo,
                            UserID = orderItem.UserID,
                            EnableTimeC = sessionEn.EnterStartTime,
                            OverdueTimeC = sessionEn.SessionEndTime > DateTime.Now.AddYears(3) ? DateTime.Now.AddYears(3).AddSeconds(-1) : sessionEn.SessionEndTime,
                            EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime)
                        };
                        if (GetNameChart(orderItem.RealName) != "")
                        {
                            userCouponRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                              {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(orderItem.RealName)
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue =GetCardChart(orderItem.IDCard)
                                    }
                            };
                        }
                        coupReq.UserList.Add(userCouponRequest);
                    }
                }
                #endregion

                #region 发券
                try
                {
                    #region 调用发券接口
                    Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                                   sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                    #endregion

                    #region 根据发券返回值判断

                    #region 如果返回结果是失败
                    if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        #region 发券失败则 增加发券任务再次重试

                        foreach (var childOrderEn in childOrderList)
                        {
                            //发券失败 原则上不会出现
                            await ModifyBonusFailV3(promotion: promotionEn, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: childOrderEn.UserID, tryCount: 3, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await orderRepo.ModifyOrderStatusByPay(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                        }

                        #endregion

                        response.Code = CodeEnum.Fail.GetValue();
                        response.Message = sendResult.Message;
                        return response;
                    }
                    #endregion

                    #region 返回结果外层是成功
                    // 需要提醒的场次集合
                    var remindModelList = new List<ContractModel.RemindModel>();
                    foreach (var itemRep in sendResult.Data)
                    {
                        #region 获取相关数据
                        var childOrderEn = childOrderList.Find(x => x.OrderNo == itemRep.BussinessID);
                        var sessionEn = sessionList.Find(x => x.ID == childOrderEn.SessionID);
                        var signEn = signList.Find(x => x.ID == childOrderEn.SignID);
                        #endregion

                        #region 领取成功
                        if (itemRep.Code == Coupon.API.ClientCode.APIClientCode.Success || itemRep.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                        {
                            #region 发券成功 订单状态更改、增加订单日志、报名状态以及券ID更改
                            var tupleOrder1 = await orderRepo.ModifyOrderStatusByPay(id: childOrderEn.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess,
                                                                 orderStatus: PromotionOrderStatus.AuditSuccess);
                            //增加订单日志
                            try
                            {
                                await orderLogRepo.InsertAsync(tupleOrder1.Item1);
                            }
                            catch
                            {

                            }
                            //报名成功 修改报名状态以及券ID
                            await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == childOrderEn.SignID,
                            PromotionSignRepo.Update.Set(nameof(PromotionSign.CouponID), itemRep.CVIID).Set(nameof(PromotionSign.Status), Status.Normal));

                            #endregion

                            #region 报名成功后推送消息通知（前提是不需要审核）
                            if (!promotionEn.IsAudit)
                            {
                                #region 推送消息通知   主动通知 去掉
                                /*try
                                {
                                    var mallListResponse = await mallService.GetListByMidList(new List<long> { promotionEn.MallID });
                                    var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;

                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    //parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                                    parameters.Add("activityTime", sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                    parameters.Add("activityId", promotionEn.ID.ToString());
                                    parameters.Add("activityName", promotionEn.Name);
                                    parameters.Add("activityAddress", mallName);

                                    TemplateMessage templateMessage = new TemplateMessage()
                                    {
                                        BusinessId = promotionEn.ID.ToString(),
                                        BusinessModuleId = "activity",
                                        BusinessNodeId = "activitysignsuccess",
                                        MallId = (int)promotionEn.MallID,
                                        Parameters = parameters,
                                        UserId = order.UserID
                                    };
                                    //推送消息
                                    TemplateMessageService.Instance.SendAsync(templateMessage);

                                    //推送消息
                                    var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                    {
                                        Event = "activitysignsuccess",
                                        Module = "activity",
                                        MallId = (int)promotionEn.MallID,
                                        Parameters = parameters,
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = order.UserID },
                                    };
                                    var result = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                                }
                                catch (Exception ex) { }*/
                                #endregion

                                #region 报名成功需要提醒的场次 -- 每次报名每个场次只提醒一次
                                //if (childOrderEn.IsEmpower)
                                //{
                                    if (remindModelList.Count < 1)
                                    {
                                        remindModelList.Add(new ContractModel.RemindModel()
                                        {
                                            SessionID = childOrderEn.SessionID,
                                            EnterStartTime = sessionEn.EnterStartTime,
                                            Count = 1
                                        });
                                    }
                                    else
                                    {
                                        var remindSessionEn = remindModelList.Find(x => x.SessionID == childOrderEn.SessionID);
                                        if (remindSessionEn != null && remindSessionEn.SessionID > 0)
                                        {
                                            remindSessionEn.Count += 1;
                                        }
                                        else
                                        {
                                            remindModelList.Add(new ContractModel.RemindModel()
                                            {
                                                SessionID = childOrderEn.SessionID,
                                                EnterStartTime = sessionEn.EnterStartTime,
                                                Count = 1
                                            });
                                        }
                                    }
                                //}
                                #endregion
                            }
                            #endregion

                            #region 报名成功事件入队（前提是不需要审核）
                            if (!promotionEn.IsAudit)
                            {
                                try
                                {
                                    Mc.PromotionMQ.Client.ActivitySignMQ.GetInstance.Publish(new FixedActivitySignMQModel
                                    {
                                        IsAudit = false,
                                        MallID = promotionEn.MallID,
                                        PromotionID = promotionEn.ID,
                                        PromotionName = promotionEn.Name,
                                        SignTime = signEn.SignTime,
                                        UID = signEn.UID,
                                        SignedCount = order.SignIDList.Count,
                                        OrderID = childOrderEn.ID,
                                        BusinessTaskID = order.BusinessTaskID,
                                        BusinessShareID = order.BusinessShareID
                                    });
                                }
                                catch (Exception ex) { }

                            }
                            #endregion

                        }
                        #endregion

                        #region 领券失败
                        else
                        {
                            //发券失败 原则上不会出现
                            await ModifyBonusFailV3(promotion: promotionEn, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: childOrderEn.UserID, tryCount: 3, actionTaskMsg: "发券");
                            //更改订单状态
                            var tupleOrder11 = await orderRepo.ModifyOrderStatusByPay(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                            //增加订单日志
                            await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                        }
                        #endregion
                    }
                    #region 发放成功 已授权 增加提醒
                    // if (order.IsEmpower && !string.IsNullOrEmpty(order.AuthApplyID) && remindModelList.Count > 0)
                    if (remindModelList.Count > 0)
                    {
                        var parentCategory = await ptRepo.GetParentCategory(mallid: promotionEn.MallID);
                        var time = DateTime.Now;
                        foreach (var item in remindModelList)
                        {
                            if (parentCategory.SendTimeType == 0)
                            {
                                #region 活动前多少小时
                                time = item.EnterStartTime.AddHours(-parentCategory.PreHours);
                                #endregion
                            }
                            else
                            {
                                #region 活动前多少天
                                time = item.EnterStartTime.Date.AddDays(-parentCategory.PreDays);
                                if (parentCategory.PreTime.HasValue)
                                {
                                    var parentPreTime = parentCategory.PreTime.Value;
                                    time = time.AddHours(parentPreTime.Hour)
                                               .AddMinutes(parentPreTime.Minute)
                                               .AddSeconds(parentPreTime.Second);
                                }
                                #endregion
                            }
                            await activityRemindService.ActivityRemind(activityEn: promotionEn, sessionID: item.SessionID, userID: order.UserID, sendTime: time, authApplyID: order.AuthApplyID);
                        }
                    }
                    #endregion

                    #endregion

                    #endregion

                    response.Code = CodeEnum.Success.GetValue();
                    return response;
                }
                catch (Exception ex)
                {
                    #region 增加发券任务

                    foreach (var childOrderEn in childOrderList)
                    {
                        //发券失败 原则上不会出现
                        await ModifyBonusFailV3(promotion: promotionEn, order: childOrderEn, orderNo: childOrderEn.OrderNo, signId: childOrderEn.SignID, sessionId: childOrderEn.SessionID, actionType: ActionType.SendCoupon, userId: childOrderEn.UserID, tryCount: 3, actionTaskMsg: "发券");
                        //更改订单状态
                        var tupleOrder11 = await orderRepo.ModifyOrderStatusByPay(id: childOrderEn.ID, type: 3, couponStatus: PromotionCouponStatus.SendFaile);
                        //增加订单日志
                        await orderLogRepo.InsertAsync(tupleOrder11.Item1);
                    }

                    response.Code = CodeEnum.Fail.GetValue();
                    response.Message = ex.Message;
                    return response;

                    #endregion
                }
                #endregion

                #endregion
            }
            #endregion

        }

        #region 增加任务数据
        /// <summary>
        /// 增加任务数据
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="orderId">订单ID</param>
        /// <param name="sessionId">场次ID</param>
        /// <param name="status">状态</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        private async Task ModifyBonusFail(ActivityItemEntity promotion, long orderId, string orderNo, long sessionId, ActionType actionType, long userId, int tryCount = 3, string actionTypeDesc = "")
        {
            PromotionTask task = new PromotionTask();
            task.CreateTime = DateTime.Now;
            task.OrderID = orderId;
            task.PromotionID = promotion.ID;
            task.SessionID = sessionId;
            task.ActionType = actionType;
            task.ActionTypeDesc = actionTypeDesc;
            task.TryCount = tryCount;
            task.RetryOverCount = tryCount;
            task.Status = PromotionTaskStatus.Queue;
            task.UserID = userId;
            await taskRepo.InsertAsync(task);
        }

        #endregion
        #region 打*号

        #region 姓名
        private string GetNameChart(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return "";
            }
            else
            {
                //return $"{userName.Substring(0, 1)}**";
                // return userName;
                try
                {
                    var uName = "";
                    var subUserName = userName.Split(';');
                    for (var i = 0; i < subUserName.Length; i++)
                    {
                        uName += $";{subUserName[i].Substring(0, 1)}**";
                    }
                    if (uName.IndexOf(';') == 0)
                    {
                        uName = uName.Substring(1);
                    }
                    return uName;
                }
                catch
                {
                    return userName;
                }
            }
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

        #endregion

        #region V3
        #region 拆单  
        /// <summary>
        /// 拆单
        /// </summary>
        /// <param name="order">父类订单</param>
        /// <param name="signList">此次报名记录</param>
        /// <returns></returns>
        private async Task<List<PromotionOrder>> SplitTheOrder(PromotionOrder order, List<PromotionSign> signList,Mc.Mall.Entity.Promotion activityEntity, List<PromotionSession> sessionList)
        {
            var orderList = new List<PromotionOrder>();
            var num = order.SignSessions.Sum(o => o.Count);
            // 获取父类订单日志列表记录
            var orderLogList = await orderLogRepo.GetOrderLogList(userID: order.UserID, activityID: order.PromotionID, orderNo: order.OrderNo);
            var realName = "";
            var idCard = "";
            var sessionRealNameList = new List<ContractModel.SessionRealNameModel>();
            var priceArr = GetActualPayAmountList(order.ActualPayAmount, signList.Count);
            var index = 0;
            // 一条订单记录对应一条报名记录
            foreach (var item in signList)
            {
                #region 实名认证
                if (order.RealNameList != null && order.RealNameList.Count > 0)
                {
                    if (order.RealNameList.Count == 1 && order.RealNameList.Find(x => x.SessionID == 0) != null)
                    {
                        var realNameModel = order.RealNameList.FirstOrDefault();
                        realName = realNameModel.RealName;
                        idCard = realNameModel.IDCard;
                    }
                    else
                    {
                        var _realNameList = order.RealNameList.FindAll(x => x.SessionID == item.SessionID);
                        if (_realNameList != null && _realNameList.Count > 0)
                        {
                            if (_realNameList.Count == 1)
                            {
                                var realNameModel = _realNameList.FirstOrDefault();
                                realName = realNameModel.RealName;
                                idCard = realNameModel.IDCard;
                            }
                            else
                            {
                                var sessionRealName = sessionRealNameList.Find(x => x.SessionID == item.SessionID);
                                if (sessionRealName == null)
                                {
                                    var realNameModel = _realNameList[0];
                                    realName = realNameModel.RealName;
                                    idCard = realNameModel.IDCard;
                                    sessionRealNameList.Add(new ContractModel.SessionRealNameModel()
                                    {
                                        SessionID = item.SessionID,
                                        Index = 0
                                    });
                                }
                                else
                                {
                                    sessionRealNameList.Remove(sessionRealName);
                                    sessionRealName.Index = sessionRealName.Index + 1;
                                    sessionRealNameList.Add(sessionRealName);
                                    var realNameModel = _realNameList[sessionRealName.Index];
                                    realName = realNameModel.RealName;
                                    idCard = realNameModel.IDCard;
                                }
                            }
                        }
                    }
                }
                #endregion

                #region 订单
                var orderId = IdBuilder.CreateOrderId(order.UserID);//订单编号
                var orderEn = new PromotionOrder()
                {
                    IsRefundStock = order.IsRefundStock,
                    SignTime = order.SignTime,
                    PayCenterOrderID = order.PayCenterOrderID,
                    Amount = order.Amount / num,
                    ActualPayAmount = priceArr[index],
                    BenefitAmout = order.BenefitAmout,
                    OrderRecord = order.OrderRecord,
                    OrderRightsID = order.OrderRightsID,
                    IsUseDiscount = order.IsUseDiscount,
                    Bonus = order.Bonus / num,
                    SignID = item.ID,
                    BonusStatus = order.BonusStatus,
                    CouponStatus = order.CouponStatus,
                    PayType = order.PayType,
                    UserName = order.UserName,
                    PayTime = order.PayTime,
                    PayChannel = order.PayChannel,
                    CreateTime = order.CreateTime,
                    MallID = order.MallID,
                    Mobile = order.Mobile,
                    OrderNo = orderId,
                    OrderStatus = order.OrderStatus,//订单状态时为待支付
                    PayStatus = order.PayStatus,
                    PromotionID = order.PromotionID,
                    PromotionName = order.PromotionName,
                    SessionID = item.SessionID,
                    SignStatus = order.SignStatus,
                    UpdateTime = order.UpdateTime,
                    ExpireTime = order.ExpireTime,
                    UserID = order.UserID,
                    ParentOrderNo = order.OrderNo,
                    //SignSessions = sessionList, // 子订单没有此数据
                    IsShow = 1, // 展示，2代表不展示
                    IsParentOrder = 0,  // 1 代表是父类订单
                    SerialNo = order.SerialNo,
                    RightsID = order.RightsID,
                    RefundStatus = order.RefundStatus,
                    IsRefundRejection = order.IsRefundRejection,
                    RefundReason = order.RefundReason,
                    IsAutoPassAudit = order.IsAutoPassAudit,
                    IsSupportRefund = order.IsSupportRefund,
                    Version = 2,
                    RealName = realName,
                    IDCard = idCard,
                    BusinessTaskID = order.BusinessTaskID,
                    BusinessShareID = order.BusinessShareID,
                    IsMerchantCreation = order.IsMerchantCreation,
                    ShopID = order.ShopID,
                    ShopName = order.ShopName,
                    MallName = order.MallName,
                    IsAutoExpiredRefund = order.IsAutoExpiredRefund,
                    AutoExpiredStatus = order.AutoExpiredStatus,
                    AuthApplyID = order.AuthApplyID,
                    IsEmpower = order.IsEmpower,
                    OrderIp = order.OrderIp,
                    SessionDay = item.SessionDay,
                    ActivitySessionStartTime = PromotionOrder.GetActivitySessionStartTime(item.SessionStartTime, item.SessionDay)

                };
                if (order.IsAutoExpiredRefund)
                {
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var sessionE = sessionList.Find(x => x.ID == item.SessionID);
                        if (sessionE != null)
                        {
                            orderEn.AutoExpiredTime = sessionE.SessionEndTime.AddMinutes(5);
                        }
                    }
                }
                if (order.IsSupportRefund)
                {
                    #region 如果自动审核则获取自动审核时间
                    if (activityEntity.RefundDateType == 1)
                    {
                        var sessionEn = new PromotionSession();
                        if (sessionList == null || sessionList.Count < 1)
                        {
                            sessionEn = null;
                        }
                        else
                        {
                            sessionEn = sessionList.Find(x => x.ID == item.SessionID);
                        }
                        if (activityEntity.CountDownHour > 0)
                        {
                            if (sessionEn != null && sessionEn.ID > 0)
                            {
                                orderEn.AutoAuditEndTime = sessionEn.SessionEndTime.AddHours(-activityEntity.CountDownHour);
                            }
                            else
                            {
                                orderEn.AutoAuditEndTime = item.SessionStartTime.AddHours(-activityEntity.CountDownHour);
                            }
                        }
                        else
                        {
                            if (sessionEn != null && sessionEn.ID > 0)
                            {
                                orderEn.AutoAuditEndTime = sessionEn.SessionEndTime.AddMinutes(-2);
                            }
                            else
                            {
                                orderEn.AutoAuditEndTime = item.SessionStartTime.AddMinutes(-2);
                            }
                        }
                    }
                    #endregion
                }
                // 增加订单
                await orderRepo.InsertAsync(orderEn);

                #region 是否支持过期自动退款
                if (order.IsAutoExpiredRefund)
                {
                    var expiredRefundTaskEn = new ActivityExpiredRrefundTask()
                    {
                        MallID = order.MallID,
                        OrderID = orderEn.ID,
                        ShopID = order.ShopID,
                        Status = PromotionTaskStatus.Queue,
                        Desc = "",
                        CreateTime = DateTime.Now
                    };
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var sessionE = sessionList.Find(x => x.ID == item.SessionID);
                        if (sessionE != null)
                        {
                            expiredRefundTaskEn.AutoExpiredTime = sessionE.SessionEndTime.AddMinutes(5);
                            // 增加任务
                            await activityExpiredRrefundTaskRepo.InsertAsync(expiredRefundTaskEn);
                        }
                    }
                }
                #endregion

                orderList.Add(orderEn);
                #endregion

                #region 订单日志 把父订单日志也加入到子订单日志中
                foreach (var itemLog in orderLogList)
                {
                    itemLog.ID = "";
                    itemLog.OrderNo = orderId;
                    itemLog.SessionID = item.SessionID;
                    await orderLogRepo.InsertAsync(itemLog);
                }
                #endregion
                index++;
            }

            // 订单拆分之后 把父类订单隐藏 
            await orderRepo.ParentOrderHide(orderId: order.ID);

            return orderList;
        }

        #endregion

        #region 增加任务数据
        /// <summary>
        /// 增加任务数据
        /// </summary>
        /// <param name="promotion"></param>
        /// <param name="order"></param>
        /// <param name="orderNo"></param>
        /// <param name="actionType"></param>
        /// <param name="userId"></param>
        /// <param name="signId"></param>
        /// <param name="sessionId"></param>
        /// <param name="tryCount"></param>
        /// <param name="actionTaskMsg"></param>
        /// <returns></returns>
        private async Task ModifyBonusFailV3(Mc.Mall.Entity.Promotion promotion, PromotionOrder order, string orderNo, ActionType actionType, long userId, long signId = 0, long sessionId = 0, int tryCount = 3, string actionTaskMsg = "")
        {
            var refundOrderId = string.Empty;
            if (actionType != ActionType.SendCoupon)
            {
                refundOrderId = IdBuilder.CreateRefundOrderId(order.UserID);//退单编号
            }
            else
            {
                refundOrderId = Mc.Util.GUDIHelper.GetBy32();
            }
            PromotionTask task = new PromotionTask();
            task.TaskNo = refundOrderId;
            task.CreateTime = DateTime.Now;
            task.OrderID = order.ID;
            task.SignID = signId;
            task.PromotionID = promotion.ID;
            task.SessionID = sessionId;
            task.ActionType = actionType;
            task.TryCount = tryCount;
            task.RetryOverCount = tryCount;
            task.Status = PromotionTaskStatus.Queue;
            task.UserID = userId;
            task.ActionTypeDesc = actionTaskMsg;
            await taskRepo.InsertAsync(task);

            if (actionType != ActionType.SendCoupon)
            {
                //不是发券则增加退单
                PromotionRefundOrder refundOrder = new PromotionRefundOrder();
                refundOrder.MallID = promotion.MallID;
                refundOrder.OrderID = order.ID;
                refundOrder.OrderNo = order.OrderNo;
                refundOrder.RefundOrderNo = refundOrderId;
                refundOrder.PromotionID = promotion.ID;
                refundOrder.PromotionName = promotion.Name;
                refundOrder.IsRefundStock = actionType == ActionType.RefundStock ? true : false;
                refundOrder.SessionID = sessionId;
                refundOrder.UserID = userId;
                refundOrder.UserName = order.UserName;
                refundOrder.Mobile = order.Mobile;
                refundOrder.Bonus = order.Bonus;
                refundOrder.Amount = order.Amount;
                refundOrder.PayType = order.PayType;
                refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
                if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.BonusStatus = PromotionBonusStatus.None;
                }
                if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
                {
                    refundOrder.RefundStatus = PromotionPayState.Refunding;
                }
                await refundOrderRepo.InsertAsync(refundOrder);

                PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
                refundOrderLog.RefundOrderID = refundOrder.ID;
                refundOrderLog.MallID = promotion.MallID;
                refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
                refundOrderLog.PromotionID = promotion.ID;
                refundOrderLog.PromotionName = promotion.Name;
                refundOrderLog.SessionID = sessionId;
                refundOrderLog.UserID = userId;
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
        }

        #endregion

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="promotion">活动实体</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(Mc.Mall.Entity.Promotion promotion, long userID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Mc.Discount.Service.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = promotion.MallID,
                BusiType = Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                SceneID = Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                BusinessID = promotion.ID.ToString(),
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {
                var result = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await Mc.Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: promotion.MallID, busiType: Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: promotion.MallID, busiType: Mc.Discount.Service.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Mc.Discount.Service.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                #endregion
            }
        }

        #endregion


        #region 增加回滚任务
        /// <summary>
        /// 增加回滚任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="busiType">类型</param>
        /// <param name="sceneID">场景ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="serialNo">唯一值</param>
        /// <param name="userID">用户ID</param>
        /// <param name="rightsID">回滚ID</param>
        /// <returns></returns>
        private async Task CommPageResetTask(long mallID, int busiType, int sceneID, string businessID, string serialNo,
                                             long userID, string rightsID)
        {
            var discountTask = new PromotionResetDiscountTask()
            {
                MallID = mallID,
                BusiType = busiType,
                SceneID = sceneID,
                BusinessID = businessID,
                SerialNo = serialNo,
                UserID = userID,
                RightsID = rightsID,
                Status = PromotionTaskStatus.Queue,
                TryCount = 3,
                RetryOverCount = 3,
                CreateTime = DateTime.Now
            };
            await promotionDiscountTaskRepo.InsertAsync(discountTask);
        }

        #endregion
        #region 分拆实际支付金额
        private List<decimal> GetActualPayAmountList(decimal actualPayAmount, int count)
        {
            var amountList = new List<decimal>();
            var averageAmount = actualPayAmount / count;
            var surplusAmount = actualPayAmount;//剩余金额
            decimal totalAmount = 0;
            if (count == 1)
            {
                amountList.Add(actualPayAmount);
                return amountList;
            }
            for (var i = 0; i < count; i++)
            {

                if (i == count - 1)
                {
                    var amount = actualPayAmount - totalAmount;
                    amountList.Add(amount);
                }
                else
                {
                    var amount = decimal.Parse(averageAmount.ToString("0.##"));
                    surplusAmount -= amount;
                    if (surplusAmount > 0)
                    {
                        amountList.Add(amount);
                        totalAmount += amount;
                    }
                    else
                    {
                        amountList.Add(0);
                    }
                }
            }
            return amountList;
        }
        #endregion
        #endregion

        #region 手动退款回调
        /// <summary>
        /// 手动退款回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="promotionTaskEn"></param>
        /// <returns></returns>
        public async Task<ResponseModel> RefundRetracement(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify, ActivityRefundTask promotionTaskEn)
        {
            ResponseModel result = new ResponseModel();
            var orderEn = await orderRepo.GetOrderByID(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "没找到相关的订单信息";
                return result;
            }
            var promotionEn = await promotionRepo.GetPromotionByID(id: promotionTaskEn.PromotionID, mallId: orderEn.MallID);
            if (promotionEn == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "没找到相关的活动信息";
                return result;
            }
            #region 查看退单是否已经回调
            if (refundNotify.Success)
            {
                //如果支付状态为退款成功则直接退出
                if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "此订单已通知，无需重复通知";
                    return result;
                }
            }
            #endregion
            //await DeclarePayTask(mallID: orderEn.MallID, orderNo: refundNotify.RefundNo, payCenterOrderID: refundNotify.RefundId);
            #region 退款失败
            if (!refundNotify.Success)
            {
                // 把退单的原因记录为支付中心返回并记录状态
                await refundOrderRepo.ModifyRefundDesc(orderID: orderEn.ID, desc: $"{refundNotify.ErrMsg}");
                if (promotionTaskEn.RetryOverCount > 0)
                {
                    //重启任务
                    await refundTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: "退款失败");
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "退款失败";
                    return result; ;
                }

                await refundOrderRepo.ModifyRepeat(orderID: orderEn.ID);

                // 退款失败不做处理
                result.Message = refundNotify.ErrMsg;
                return result;
            }
            #endregion

            #region 退款成功修改订单与退单状态
            //更改订单状态
            var tupleOrderPro = await orderRepo.ModifyOrderStatusByPay(id: orderEn.ID, type: 2, payCenterOrderID: orderEn.PayCenterOrderID, payChannel: orderEn.PayChannel,
                payStatus: PromotionPayState.RefundSuccess, refundTime: refundNotify.RefundTime, isSupportRefund: true);
            if (!tupleOrderPro.Item2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "此订单执行中，无需重复通知";
                return result; ;
            }
            //增加订单日志
            await orderLogRepo.InsertAsync(tupleOrderPro.Item1);

            var tupleRefundItem = await refundOrderRepo.ModifyRefundOrderByPay(orderId: orderEn.ID, modifyType: 1, updatorID: 0, updator: "系统任务",
                payCenterRefundOrderID: refundNotify.RefundId, refundStatus: PromotionPayState.RefundSuccess, refundTime: refundNotify.RefundTime);
            if (tupleRefundItem.Item2)
            {
                await refundOrderLogRepo.InsertAsync(tupleRefundItem.Item1);
            }
            #endregion

            #region 把此任务改为执行完成，增加新的任务
            var newTaskID = 0l;
            if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                newTaskID = await AddRefundTask(orderEn: orderEn, actionType: (ActionType.RefundBonus | ActionType.RefundStock | ActionType.RefundCoupon),
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: promotionTaskEn.RefundTaskNo, tryCount: 3, actionTypeDesc: "退积分+退库存+退券", isRefundStock: promotionTaskEn.IsRefundStock);
            }
            else
            {
                newTaskID = await AddRefundTask(orderEn: orderEn, actionType: (ActionType.RefundStock | ActionType.RefundCoupon),
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: promotionTaskEn.RefundTaskNo, tryCount: 3, actionTypeDesc: "退库存+退券", isRefundStock: promotionTaskEn.IsRefundStock);
            }

            var desc = string.Format("金额退还成功,【{0}】,新建任务【{1}】", "金额退还成功", newTaskID);
            await refundTaskRepo.ModifyStatus(id: promotionTaskEn.ID, msg: desc);
            #endregion

            return result;
        }
        #endregion

        #region 增加任务单
        /// <summary>
        /// 增加任务单
        /// </summary>
        /// <param name="orderEn">订单编号</param>
        /// <param name="actionType">动作</param>
        /// <param name="desc">描述</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        private async Task<long> AddRefundTask(PromotionOrder orderEn, ActionType actionType, string desc, string refundTaskNo, int tryCount = 3, string actionTypeDesc = "",bool isRefundStock = false)
        {
            #region 增加退款任务
            var refundTask = new ActivityRefundTask()
            {
                TaskNo = IdBuilder.CreateInitiativeRefundOrderId(orderEn.UserID),
                OrderID = orderEn.ID,
                PromotionID = orderEn.PromotionID,
                SessionID = orderEn.SessionID,
                SignID = orderEn.SignID,
                UserID = orderEn.UserID,
                IsExpire = false,
                RefundTaskNo = refundTaskNo,
                TryCount = tryCount,
                RetryOverCount = tryCount,
                ActionType = actionType,
                ActionTypeDesc = actionTypeDesc,
                Desc = desc,
                IsRefundStock = isRefundStock,
                Status =Mc.Mall.Enum.PromotionTaskStatus.Queue
            };
            await refundTaskRepo.InsertAsync(refundTask);
            #endregion


            return refundTask.ID;
        }
        #endregion

        #region 定制退款
        public async Task<ResponseModel> CustomizedRefund(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify, ActivityCustomizedRefundTask refundTask)
        {
            ResponseModel result = new ResponseModel();
            var orderEn = await orderRepo.GetOrderByID(id: refundTask.OrderID);
            if (orderEn == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "没找到相关的订单信息";
                return result;
            }
            var promotionEn = await promotionRepo.GetPromotionByID(id: refundTask.ActivityID, mallId: orderEn.MallID);
            if (promotionEn == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "没找到相关的活动信息";
                return result;
            }
            #region 查看退单是否已经回调
            if (refundNotify.Success)
            {
                //如果支付状态为退款成功则直接退出
                if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "此订单已通知，无需重复通知";
                    return result;
                }
            }
            #endregion

            //await DeclarePayTask(mallID: orderEn.MallID, orderNo: refundNotify.RefundNo, payCenterOrderID: refundNotify.RefundId);
            #region 退款失败
            if (!refundNotify.Success)
            {
                if (refundTask.RetryOverCount > 0)
                {
                    //重启任务
                    await refundTaskRepo.ResetTask(id: refundTask.ID, msg: $"退款失败[{refundNotify.ErrMsg}]");
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "退款失败";
                    return result; ;
                }
                // 退款失败不做处理
                result.Message = refundNotify.ErrMsg;
                return result;

            }
            #endregion

            #region 退款成功修改订单与退单状态
            //更改订单状态
            var tupleOrderPro = await orderRepo.ModifyOrderStatusByPay(id: orderEn.ID, type: 2, payCenterOrderID: orderEn.PayCenterOrderID, payChannel: orderEn.PayChannel,
                payStatus: PromotionPayState.RefundSuccess, refundTime: refundNotify.RefundTime, isSupportRefund: true);
            if (!tupleOrderPro.Item2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "此订单执行中，无需重复通知";
                return result;
            }
            //增加订单日志
            await orderLogRepo.InsertAsync(tupleOrderPro.Item1);

            #endregion

            #region 把此任务改为执行完成，增加新的任务
            var newTaskID = 0l;
            if ((refundTask.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                newTaskID = await AddCustomizedRefundTask(customizedTask: refundTask, actionType: (ActionType.RefundBonus | ActionType.RefundCoupon),
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: refundTask.RefundTaskNo, actionTypeDesc: "退积分+退券");
            }
            else
            {
                newTaskID = await AddCustomizedRefundTask(customizedTask: refundTask, actionType: (ActionType.RefundCoupon),
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: refundTask.RefundTaskNo, actionTypeDesc: "退券");
            }

            var desc = $"金额退还成功任务[{refundTask.ID}],新建关联任务[{newTaskID}]";
            await customizeTaskRepo.ModifyStatus(id: refundTask.ID, msg: desc);
            #endregion

            return result;
        }
        #endregion

        #region 增加定制退款任务
        private async Task<long> AddCustomizedRefundTask(ActivityCustomizedRefundTask customizedTask, ActionType actionType, string desc, string refundTaskNo, string actionTypeDesc = "")
        {
            var refundTask = new ActivityCustomizedRefundTask()
            {
                TaskNo = refundTaskNo,
                OrderID = customizedTask.OrderID,
                ActivityID = customizedTask.ActivityID,
                SignID = customizedTask.SignID,
                UserID = customizedTask.UserID,
                Operater = customizedTask.Operater,
                OperaterID = customizedTask.OperaterID,
                VCode = customizedTask.VCode,
                TryCount = 5,
                RetryOverCount = 5,
                ActionType = actionType,
                ActionTypeDesc = actionTypeDesc,
                RefundTaskNo = customizedTask.TaskNo,
                Status =Mc.Mall.Enum.PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now,
                Desc = desc
            };

            await customizeTaskRepo.InsertAsync(refundTask);

            return refundTask.ID;
        }
        #endregion

        #region 增加任务单
        /// <summary>
        /// 增加任务单
        /// </summary>
        /// <param name="order">订单编号</param>
        /// <param name="actionType">动作</param>
        /// <param name="desc">描述</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        private async Task<long> AddpromotionTask(PromotionOrder order, ActionType actionType, string desc, int tryCount = 3, string actionTypeDesc = "",bool isRefundStock = false)
        {
            PromotionTask task = new PromotionTask();
            task.TaskNo = Mc.Util.GUDIHelper.GetBy32();
            task.CreateTime = DateTime.Now;
            task.OrderID = order.ID;
            task.PromotionID = order.PromotionID;
            task.SessionID = order.SessionID;
            task.ActionType = actionType;
            task.ActionTypeDesc = actionTypeDesc;
            task.TryCount = tryCount;
            task.RetryOverCount = tryCount;
            task.Status = PromotionTaskStatus.Queue;
            task.UserID = order.UserID;
            task.Desc = desc;
            task.IsEmpower = order.IsEmpower;
            task.IsRefundStock = isRefundStock;
            await taskRepo.InsertAsync(task);
            return task.ID;
        }
        #endregion
        #region 增加记录
        private async Task AddActivityDiscount(PromotionOrder order, string desc = "")
        {
            await discountRefundRecordRepo.InsertAsync(new ActivityDiscountRefundRecord
            {
                MallID = order.MallID,
                BusiType = 3,
                PromotionID = order.PromotionID,
                OrderID = order.ID,
                UserID = order.UserID,
                TryCount = 3,
                RetryOverCount = 3,
                Desc = desc,
                Status = PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now
            });
        }
        #endregion

        #region 增加查询支付状态任务  暂时不加  支付中心暂时不支持退款回调查询 无法判断退款结果
        /*private async Task DeclarePayTask(long mallID,string orderNo,string payCenterOrderID)
        {
            try
            {
                // 暂时不加  支付中心暂时不支持
                if (string.IsNullOrEmpty(payCenterOrderID))
                {
                    return;
                }
                var model = new ActNotifyTask()
                {
                    MallID = mallID,
                    NotifyType = 2,
                    PayCenterOrderID = payCenterOrderID,
                    OrderNo = orderNo,
                    ExecuteStatus = 1,
                    RetryOverCount = 3,
                    ExecuteTime = DateTime.Now,
                    CreateTime = DateTime.Now
                };
                var isExists = await actNotifyTaskRepo.IsExists(model);
                if (!isExists)
                {
                    await actNotifyTaskRepo.InsertAsync(model);
                }
            }
            catch
            {

            }
        }*/
        #endregion

        #region 退款
        private async Task RefundPay(PromotionOrder orderEn)
        {
            try
            {
                var refundParam = new PayCenter.Protocol.Std.RefundRequest();
                refundParam.RefundNo = $"Order_{orderEn.OrderNo}";
                refundParam.OrderNo = orderEn.PayCenterOrderID;
                // 多场次多人次时 使用订单金额
                if (!orderEn.IsUseDiscount)
                {
                    refundParam.Amount = Convert.ToDecimal(orderEn.Amount);
                }
                else
                {
                    refundParam.Amount = Convert.ToDecimal(orderEn.ActualPayAmount);
                }
                refundParam.OperatorUserId = 2;
                refundParam.OperatorName = "手动申请退款[支付]";
                refundParam.RefundDes = "手动申请退款[支付]";
                if (orderEn.ActualPayAmount > 0)
                {
                    var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(request: refundParam);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 待审核入MQ
        private void PushAuditingToMQ(PromotionOrder order, ActivityItemEntity actEn)
        {
            try
            {
                Mc.ActivitySignMQ.Client.ActSignAuditingNotifyMQ.GetInstance.Publish(new ActivitySignMQ.Client.ActSignAuditingNotifyItem()
                {
                    MallID = order.MallID,
                    ActID = order.PromotionID,
                    ActName = actEn.Name,
                    ActStartTime = actEn.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ActEndTime = actEn.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    UserID = order.UserID,
                    UserName = order.UserName,
                    CategoryID = actEn.CategoryID.HasValue ? actEn.CategoryID.Value : 0,
                    SubCategoryID = actEn.SubCategoryID.HasValue ? actEn.SubCategoryID.Value : 0,
                    OrderID = order.ID,
                    AuditingEndTime = actEn.NoPassTime.HasValue ? actEn.NoPassTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                });
            }
            catch { }
        }
        #endregion

        #region 活动报名成功处理
        /// <summary>
        /// 活动报名成功处理
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="isRemind">是否提醒</param>
        public async Task SignSuccess(long mallId, long userId, bool isRemind)
        {
            // 判断是否有数据
            bool exists = await actSignRecordRepo.IsExists(userId, mallId);
            if (!exists)
            {
                // 没有数据则添加
                var record = new Mc.Promotion.ActivityEntity.ActSignRecord
                {
                    UserID = userId,
                    MallID = mallId,
                    IsRemaind = isRemind,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                await actSignRecordRepo.Add(record);
            }
            else
            {
                // 有数据则更新提醒状态
                await actSignRecordRepo.UpdateRemaind(userId, mallId, isRemind);
            }
        }
        #endregion
    }
}
