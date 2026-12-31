using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.TaskCore.Repository;
using Mc.Tuan.API.ContractModel;
using StackExchange.Redis;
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
    /// 退款回调查询
    /// </summary>
    public class OrderRefundService
    {
        #region 仓储构造
        private readonly ActivityRefundTaskRepo refundTaskRepo;
        private readonly PromotionRepo promotionRepo;
        private readonly PromotionSessionRepo sessionRepo;
        private readonly PromotionOrderRepo orderRepo;
        private readonly PromotionOrderLogRepo orderLogRepo;
        private readonly PromotionRefundOrderRepo refundOrderRepo;
        private readonly PromotionRefundOrderLogRepo refundOrderLogRepo;
        private readonly ActivityCustomizedRefundTaskRepo customizeTaskRepo;
        private readonly PromotionTaskRepo taskRepo;
        private readonly PromotionSignRepo promotionSignRepo;
        private PromotionSession_RedisRepo proSessionRepo_Redis;
        private readonly ActivitySignStatisticsRepo activitySignStatRepo;
        private readonly PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        private readonly ActivitySearchPayRemindService activityRemindService;
        private readonly CouponUseInfoRepo useCouponReop;
        private readonly ActivityDiscountRefundRecordRepo discountRefundRecordRepo;
        public OrderRefundService(ActivityRefundTaskRepo refundTaskRepo, PromotionRepo promotionRepo, PromotionSessionRepo sessionRepo,
            PromotionOrderRepo orderRepo, PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo,
            PromotionOrderLogRepo orderLogRepo, ActivityCustomizedRefundTaskRepo customizeTaskRepo, PromotionTaskRepo taskRepo,
            PromotionSignRepo promotionSignRepo, PromotionSession_RedisRepo proSessionRepo_Redis, ActivitySignStatisticsRepo activitySignStatRepo,
            PromotionResetDiscountTaskRepo promotionDiscountTaskRepo, ActivitySearchPayRemindService activityRemindService, CouponUseInfoRepo useCouponReop, 
            ActivityDiscountRefundRecordRepo discountRefundRecordRepo)
        {
            this.refundTaskRepo = refundTaskRepo;
            this.promotionRepo = promotionRepo;
            this.sessionRepo = sessionRepo;
            this.orderRepo = orderRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.orderLogRepo = orderLogRepo;
            this.customizeTaskRepo = customizeTaskRepo;
            this.taskRepo = taskRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
            this.activitySignStatRepo = activitySignStatRepo;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
            this.activityRemindService = activityRemindService;
            this.useCouponReop = useCouponReop;
            this.discountRefundRecordRepo = discountRefundRecordRepo;
        }
        #endregion

        #region 查询状态
        public async Task<ResponseModel> PayRefundNotify(Mc.PayCenter.Protocol.Std.AppRefundNotify refundNotify)
        {
            var result = new ResponseModel();
            var refundTaskEn = await refundTaskRepo.GetRefundTaskByOrderID(taskNo: refundNotify.RefundNo);
            if (refundTaskEn != null && refundTaskEn.ID > 0)
            {
                return await RefundRetracement(refundNotify: refundNotify, promotionTaskEn: refundTaskEn);
            }
            var customizedTask = await customizeTaskRepo.GetCustomizedRefundTaskByTaskNo(taskNo: refundNotify.RefundNo);
            if (customizedTask != null && customizedTask.ID > 0)
            {
                return await CustomizedRefund(refundNotify: refundNotify, refundTask: customizedTask);
            }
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
            if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
            {
                result.Code = CodeEnum.RepeatSubmit.GetValue();
                result.Message = "此订单已通知，无需重复通知";
                return result;
            }
            #region 查看退单是否已经回调
            //如果支付状态为退款成功则直接退出
            if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
            {
                result.Code = CodeEnum.RepeatSubmit.GetValue();
                result.Message = "此订单已通知，无需重复通知";
                return result;
            }
            #endregion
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
                    RefID = string.IsNullOrEmpty(orderEn.ParentOrderNo) ? orderEn.OrderNo : orderEn.ParentOrderNo,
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
                    var newTaskID = await AddpromotionTask(order: orderEn, actionType: (ActionType.RefundBonus | ActionType.RefundStock), desc: string.Format("关联任务单【{0}】", orderEn.ID), tryCount: 3, actionTypeDesc: "退积分+退库存",isRefundStock:promotionTaskEn.IsRefundStock);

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

            }
            #endregion

            #endregion

            #region 判断此次退款是否已经退了父类订单下所有的 如果是的则退优惠核心 否则不予处理
            if (promotionEn.IsJoinDiscount.HasValue && promotionEn.IsJoinDiscount.Value == true && !string.IsNullOrEmpty(promotionEn.CommpageID) &&
                           !string.IsNullOrEmpty(orderEn.RightsID) && !string.IsNullOrEmpty(orderEn.SerialNo))
            {
                await RefundCompage(orderEn, promotionEn);
            }
            #endregion

            #region 退款通过后等于此次报名作废了，那么减少
            await ResetRemaind(orderEn);
            #endregion

            #region 判断是否需要回滚优惠核心
            if (!string.IsNullOrEmpty(orderEn.OrderRecord) && !string.IsNullOrEmpty(orderEn.OrderRightsID) && orderEn.BenefitAmout > 0)
            {
                await ResetDiscount(orderEn);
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
        #endregion

        #region 私有方法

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
            //如果支付状态为退款成功则直接退出
            if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
            {
                result.Code = CodeEnum.RepeatSubmit.GetValue();
                result.Message = "此订单已通知，无需重复通知";
                return result;
            }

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
                result.Code = CodeEnum.RepeatSubmit.GetValue();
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
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: promotionTaskEn.RefundTaskNo, tryCount: 3, actionTypeDesc: "退积分+退库存+退券");
            }
            else
            {
                newTaskID = await AddRefundTask(orderEn: orderEn, actionType: (ActionType.RefundStock | ActionType.RefundCoupon),
                                                desc: $"关联任务单【{orderEn.ID}】", refundTaskNo: promotionTaskEn.RefundTaskNo, tryCount: 3, actionTypeDesc: "退库存+退券");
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
        private async Task<long> AddRefundTask(PromotionOrder orderEn, ActionType actionType, string desc, string refundTaskNo, int tryCount = 3, string actionTypeDesc = "")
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
                Status = Mc.Mall.Enum.PromotionTaskStatus.Queue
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
            //如果支付状态为退款成功则直接退出
            if (orderEn.PayStatus == PromotionPayState.RefundSuccess)
            {
                result.Code = CodeEnum.RepeatSubmit.GetValue();
                result.Message = "此订单已通知，无需重复通知";
                return result;
            }
            #endregion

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
                result.Code = CodeEnum.RepeatSubmit.GetValue();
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
                Status = Mc.Mall.Enum.PromotionTaskStatus.Queue,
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

        #region 回滚优惠核心
        private async Task ResetDiscount(PromotionOrder orderEn)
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

        #region 退款后重置提醒
        private async Task ResetRemaind(PromotionOrder orderEn)
        {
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
        }
        #endregion

        #region 回滚优惠资格
        private async Task RefundCompage(PromotionOrder orderEn,Mc.Mall.Entity.Promotion promotionEn)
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

        #endregion
    }
}
