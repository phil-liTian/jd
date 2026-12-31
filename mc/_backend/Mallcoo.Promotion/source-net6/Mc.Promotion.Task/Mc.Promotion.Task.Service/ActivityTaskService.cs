using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.TaskCore.Repository;
using NPOI.XWPF.UserModel;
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
    /// 执行退的任务
    /// </summary>
    public class ActivityTaskService
    {
        #region 仓储构造
        private PromotionTaskRepo promotionTaskRepo;
        private PromotionRepo promotionRepo;
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionSessionRepo promotionSessionRepo;
        private PromotionOrderLogRepo promotionOrderLogRepo;
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionRefundOrderLogRepo refundOrderLogRepo;
        private PromotionSignRepo signRepo;
        private ActivitySignStatisticsRepo activitySignStatRepo;
        private PromotionSession_RedisRepo proSessionRepo_Redis;
        private ActivityRemindRepo activityRemindRepo;
        private CommonService commonService;
        private ActCycleLimitService actCycleLimitService;
        public ActivityTaskService(PromotionTaskRepo promotionTaskRepo, PromotionRepo promotionRepo, PromotionOrderRepo promotionOrderRepo,
            PromotionSessionRepo promotionSessionRepo, PromotionOrderLogRepo promotionOrderLogRepo, PromotionRefundOrderRepo refundOrderRepo,
            PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionSignRepo signRepo, ActivitySignStatisticsRepo activitySignStatRepo,
            PromotionSession_RedisRepo proSessionRepo_Redis, ActivityRemindRepo activityRemindRepo, CommonService commonService, ActCycleLimitService actCycleLimitService)
        {
            this.promotionTaskRepo = promotionTaskRepo;
            this.promotionRepo = promotionRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionOrderLogRepo = promotionOrderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.signRepo = signRepo;
            this.activitySignStatRepo = activitySignStatRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
            this.activityRemindRepo = activityRemindRepo;
            this.commonService = commonService;
            this.actCycleLimitService = actCycleLimitService;
        }
        #endregion

        public async Task Execute()
        {
            #region 参数判断

            #region 查询有没有待执行的任务数据
            var taskCount = await promotionTaskRepo.IsNoSendCouponExists();
            if (taskCount < 1)
            {
                return;
            }
            var promotionTaskEn = await promotionTaskRepo.GetQueueTask();
            if (promotionTaskEn == null)
            {
                return;
            }
            #endregion
            #region 查询活动
            var promotionEn = await promotionRepo.GetAsync(id: promotionTaskEn.PromotionID);
            if (promotionEn == null)
            {
                return;
            }
            #endregion
            #region 通过订单id查询数据
            var orderEn = await promotionOrderRepo.GetAsync(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                return;
            }
            #endregion
            #region 查询场次
            var sessionEn = new PromotionSession();
            if (orderEn.SignSessions != null && orderEn.SignSessions.Count > 0)
            {
            }
            else
            {
                sessionEn = await promotionSessionRepo.GetAsync(id: promotionTaskEn.SessionID);
                if (sessionEn == null)
                {
                    return;
                }
            }
            #endregion

            #endregion

            #region 退款前查询商场状态 -- 若状态不是正常则不让退款
            try
            {
                var mallRequest = new Mall.Service.ContractModel.GetMallInfoRequest();
                mallRequest.MallID = orderEn.MallID;
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                if (!(mallResult != null && mallResult.Data != null && mallResult.Data.MallID == orderEn.MallID))
                {
                    await promotionTaskRepo.ModifyStatus(id: promotionTaskEn.ID, msg: "查询商场状态非正常");
                    return;
                }
            }
            catch
            {
                await promotionTaskRepo.ModifyStatus(id: promotionTaskEn.ID, msg: "查询商场异常");
                return;
            }
            #endregion

            if ((promotionTaskEn.ActionType & ActionType.RefundAmount) == ActionType.RefundAmount)
            {
                // 退钱，不管成功Or失败都直接返回  成功-则等支付回调；失败则重新执行任务
                await RefundAmount(promotionTaskEn: promotionTaskEn, orderEn: orderEn, promotionEn: promotionEn);
                return;
            }
            if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                var isRefundBonusTrue = await RefundBonus(promotionTaskEn: promotionTaskEn, orderEn: orderEn);
                if (!isRefundBonusTrue)
                {
                    return;
                }
            }
            if ((promotionTaskEn.ActionType & ActionType.RefundStock) == ActionType.RefundStock)
            {
                // 是否为循环周期多场次
                var isCycleSession = false;
                if(promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1)
                {
                    isCycleSession = true;
                }
                var isRefundStock = promotionEn.IsNeedSign && promotionEn.IsSupportRefund && promotionEn.IsRefundStock;
                var isOnlyRefundStock =promotionTaskEn.ActionType == ActionType.RefundStock?true:(promotionTaskEn.Desc=="报名记录后台审核不通过" || promotionTaskEn.Desc=="手动取消"  || promotionTaskEn.Desc=="自动过期" );
                await RefundStock(promotionEn: promotionEn, promotionTaskEn: promotionTaskEn, orderEn: orderEn, sessionEn: sessionEn, isCycleSession: isCycleSession, isRefundStock: isRefundStock,isOnlyRefundStock: isOnlyRefundStock);

                await RefundRedisStock(promotionEn: promotionEn, promotionTaskEn: promotionTaskEn, sessionEn: sessionEn, orderEn: orderEn);

                #region 如果授权了 则修改活动开始提醒数据
                if (promotionTaskEn.IsEmpower)
                {
                    #region 退款通过后等于此次报,名作废了，那么减少
                    await RefundEmpower(orderEn: orderEn);
                    #endregion
                }
                #endregion

                await RefundDiscount(orderEn: orderEn);
            }

            #region 退场次限制--周期限制
            if (promotionEn.IsSignLimit.HasValue && promotionEn.IsSignLimit.Value && promotionEn.IsSignCycleLimit && promotionEn.CyclePersionLimit > 0 &&
               promotionEn.CycleSessionLimit > 0)
            {
                await actCycleLimitService.DeductionLimit(order: orderEn);
            }
            #endregion
        }

        #region 退钱
        /// <summary>
        /// 退钱
        /// </summary>
        /// <param name="promotionTaskEn">任务</param>
        /// <param name="orderEn">订单</param>
        /// <param name="promotionEn">活动</param>
        /// <returns></returns>
        public async Task RefundAmount(PromotionTask promotionTaskEn, PromotionOrder orderEn, Mc.Mall.Entity.Promotion promotionEn)
        {
            #region 创建退款单
            var refundParam = new PayCenter.Protocol.Std.RefundRequest();
            refundParam.RefundNo = promotionTaskEn.TaskNo;
            refundParam.OrderNo = orderEn.PayCenterOrderID;
            // 多场次多人次时 使用订单金额
            if (!orderEn.IsUseDiscount)
            {
                refundParam.Amount = (orderEn.SignSessions != null && orderEn.SignSessions.Count > 0) ? Convert.ToDecimal(orderEn.Amount) : Convert.ToDecimal(promotionEn.PayAmount);
            }
            else
            {
                refundParam.Amount = orderEn.ActualPayAmount;
            }
            refundParam.OperatorUserId = 1;
            refundParam.OperatorName = "自动退款";
            refundParam.RefundDes = orderEn.IsUnAuditedToCancel ? "审核【取消订单】" : "审核【不通过】";
            try
            {
                var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(refundParam);
                if (refundResult.Code == 1)
                {
                    //退款回调里面再去执行之后的任务数据
                }
                else
                {
                    //如果退款单创建失败  则重启任务
                    await promotionTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", refundResult.Message));
                }
            }
            catch (Exception ex)
            {
                //如果退款单创建失败  则重启任务
                await promotionTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", ex.Message));
            }
            #endregion
        }
        #endregion

        #region 退积分
        /// <summary>
        /// 退积分
        /// </summary>
        /// <param name="promotionTaskEn">任务</param>
        /// <param name="orderEn">订单</param>
        /// <returns></returns>
        private async Task<bool> RefundBonus(PromotionTask promotionTaskEn, PromotionOrder orderEn)
        {
            #region 调用接口参数
            //var jsonStr = new { BID = orderEn.PromotionID, BName = orderEn.PromotionName };
            //var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
            //{
            //    UserID = orderEn.UserID,
            //    MallID = orderEn.MallID,
            //    Bonus = orderEn.Bonus,
            //    BonusAction = ClientUser.Enum.BonusAction.Activity_Redu_Return,
            //    RefID = "T" + orderEn.OrderNo,
            //    Reason = "积分参加活动（退积分）",
            //    Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
            //};
            var jsonStr = new { BID = orderEn.PromotionID, BName = orderEn.PromotionName };
            var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
            {
                AppChannelID = orderEn.PromotionID.ToString(),
                AppChannelName = orderEn.PromotionName,
                BusinessSourceID = 7,
                MallID = orderEn.MallID,
                UserID = orderEn.UserID,
                RollBackRefID = $"T_{orderEn.OrderNo}",
                BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                Bonus = orderEn.Bonus,
                RefID = string.IsNullOrEmpty(orderEn.ParentOrderNo) ? orderEn.OrderNo : orderEn.ParentOrderNo,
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
                        await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

                        #region 积分退还失败
                        //更改订单状态
                        var tupleBonusOrder = await promotionOrderRepo.ModifyStatus(id: orderEn.ID, type: 1, bonusStatus: PromotionBonusStatus.ReturnFaile,
                            orderStatus: PromotionOrderStatus.AuditFaile, signStatus: PromotionSignStatus.SignFaile);
                        //增加订单日志
                        await promotionOrderLogRepo.InsertAsync(tupleBonusOrder.Item1);

                        //退单日志
                        var refundBonusItem = await refundOrderRepo.ModifyRefundOrderField(orderId: orderEn.ID, modifyType: 1, bonusStatus: PromotionBonusStatus.ReturnFaile,
                            refundOrderStatus: PromotionRefundOrderStatus.RefundFaile);
                        if (refundBonusItem.Item2)
                        {
                            await refundOrderLogRepo.InsertAsync(refundBonusItem.Item1);
                        }
                        #endregion


                        return false;
                    }

                    //失败
                    await promotionTaskRepo.ResetBonusTask(id: promotionTaskEn.ID, msg: string.Format("{0}", bonusResponse.Message));
                    return false;
                }
                //积分退还成功
                #region 积分退还成功
                //更改订单状态
                var tupleOrder = await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, type: 1, bonusStatus: PromotionBonusStatus.ReturnSuccess);
                //增加订单日志
                await promotionOrderLogRepo.InsertAsync(tupleOrder.Item1);

                //增加退单处理
                var tupleRefundItem1 = await refundOrderRepo.ModifyRefundOrder(orderId: orderEn.ID, modifyType: 2, updatorID: 0, updator: "任务退",
                    bonusStatus: PromotionBonusStatus.ReturnSuccess);
                if (tupleRefundItem1.Item2)
                {
                    await refundOrderLogRepo.InsertAsync(tupleRefundItem1.Item1);
                }
                #endregion

                return true;
            }
            catch (Exception ex)
            {
                if (promotionTaskEn.RetryOverCount == 0)
                {
                    //三次调用失败则把任务更改为失败
                    await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

                    #region 库存退成功则修改订单状态
                    //更改订单状态
                    var tupleBonusOrder = await promotionOrderRepo.ModifyStatus(id: orderEn.ID, type: 1, bonusStatus: PromotionBonusStatus.ReturnFaile,
                        orderStatus: PromotionOrderStatus.AuditFaile, signStatus: PromotionSignStatus.SignFaile);
                    //增加订单日志
                    await promotionOrderLogRepo.InsertAsync(tupleBonusOrder.Item1);

                    //退单日志
                    var refundBonusItem = await refundOrderRepo.ModifyRefundOrderField(orderId: orderEn.ID, modifyType: 1, bonusStatus: PromotionBonusStatus.ReturnFaile,
                        refundOrderStatus: PromotionRefundOrderStatus.RefundFaile);
                    if (refundBonusItem.Item2)
                    {
                        refundBonusItem.Item1.OperateDesc = refundBonusItem.Item1.OperateDesc + ex.Message;
                        await refundOrderLogRepo.InsertAsync(refundBonusItem.Item1);
                    }
                    #endregion

                    return false;
                }
                //失败
                await promotionTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: "调用积分接口错误C" + ex.Message);
                return false;
            }
            #endregion
        }
        #endregion

        #region 退库存
        /// <summary>
        /// 退库存
        /// </summary>
        /// <param name="promotionTaskEn">任务</param>
        /// <param name="orderEn">订单</param>
        /// <param name="sessionEn">场次</param>
        /// <param name="isRefundStock">是否支持退款退库存</param>
        /// <param name="isOnlyRefundStock">是否仅退库存</param>
        /// <returns></returns>
        private async Task RefundStock(Mc.Mall.Entity.Promotion promotionEn, PromotionTask promotionTaskEn, PromotionOrder orderEn,PromotionSession sessionEn,bool isCycleSession = false,bool isRefundStock = false, bool isOnlyRefundStock = false)
        {
            if (sessionEn != null && sessionEn.ID > 0)
            {
                if (!isOnlyRefundStock && isRefundStock)
                {
                    var isSuccess = await PutCoupon(promotionEn, userID: orderEn.UserID, userName: orderEn.UserName, putCount: 1);
                    if (isSuccess)
                    {
                        await promotionSessionRepo.ModifySessionStore(id: sessionEn.ID, storeCount: 1, isCycleSession: isCycleSession);
                    }
                }
                else
                {
                    await promotionSessionRepo.ModifySessionStore(id: sessionEn.ID, storeCount: 1, isCycleSession: isCycleSession);
                }
            }
            else
            {
                var storeCount = orderEn.SignSessions.Sum(o => o.Count);
                if (!isOnlyRefundStock && isRefundStock)
                {
                    var isSuccess = await PutCoupon(promotionEn, userID: orderEn.UserID, userName: orderEn.UserName, putCount: storeCount);
                    if (isSuccess)
                    {
                        foreach (var item in orderEn.SignSessions)
                        {
                            await promotionSessionRepo.ModifySessionStore(id: item.SessionID, storeCount: item.Count, isCycleSession: isCycleSession);
                        }
                    }
                }
                else
                {
                    foreach (var item in orderEn.SignSessions)
                    {
                        await promotionSessionRepo.ModifySessionStore(id: item.SessionID, storeCount: item.Count, isCycleSession: isCycleSession);
                    }
                }
            }
            #region 库存退成功则修改订单状态
            //更改订单状态proTask.IsExpire                    
            var tupleOrder = await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, type: 4,
                orderStatus: promotionTaskEn.IsExpire ? PromotionOrderStatus.Expired : PromotionOrderStatus.AuditFaile);
            //增加订单日志
            await promotionOrderLogRepo.InsertAsync(tupleOrder.Item1);

            var tupleRefundItem1 = await refundOrderRepo.ModifyRefundOrder(orderId: orderEn.ID, modifyType: 3, updatorID: 0, updator: "任务退",
                refundOrderStatus: PromotionRefundOrderStatus.RefundSuccess);
            if (tupleRefundItem1.Item2)
            {
                await refundOrderLogRepo.InsertAsync(tupleRefundItem1.Item1);
            }
            #endregion
            #region 报名记录更改为报名失败
            if (sessionEn != null && sessionEn.ID > 0)
            {
                await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Deleted);
            }
            else
            {
                for (var i = 0; i < orderEn.SignIDList.Count; i++)
                {
                    await signRepo.ModifySignStatusV2(id: orderEn.SignIDList[i], status: Status.Deleted);
                }
            }
            #endregion
            await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

           

            #region 发布退款订阅
            try
            {
                if (orderEn.CouponStatus == PromotionCouponStatus.SendSuccess)
                {
                    var signEn = await signRepo.GetAsync(promotionTaskEn.SignID);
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
            }catch(Exception ex)
            {

            }
            #endregion
        }
        #endregion

        #region 退Redis库存
        /// <summary>
        /// 退Redis库存
        /// </summary>
        /// <param name="promotionEn">活动规</param>
        /// <param name="promotionTaskEn">任务</param>
        /// <param name="sessionEn">场次</param>
        /// <param name="orderEn">订单</param>
        /// <returns></returns>
        private async Task RefundRedisStock(Mc.Mall.Entity.Promotion promotionEn,PromotionTask promotionTaskEn,PromotionSession sessionEn,PromotionOrder orderEn)
        {
            try
            {
                //减少场次库存失败 则释放用户Redis
                if (sessionEn != null && sessionEn.ID > 0)
                {
                    string session_Key = string.Format("HD_{0}_{1}", promotionTaskEn.PromotionID, promotionTaskEn.SessionID);
                    if (proSessionRepo_Redis.Exists(key: session_Key))
                        proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: 1);

                    string key = string.Format("HD_User_{0}_{1}_{2}", sessionEn.PromotionID, sessionEn.ID, promotionTaskEn.UserID);
                    //过期时间
                    TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                    #region 退还统计数据
                    await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID, promotionID: orderEn.PromotionID, userID: promotionTaskEn.UserID);
                    #endregion
                    #region 退还场次统计数据
                    await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID,
                                                                    promotionID: orderEn.PromotionID,
                                                                    userID: promotionTaskEn.UserID,
                                                                    sessionID: sessionEn.ID);
                    #endregion
                }
                else
                {
                    foreach (var item in orderEn.SignSessions)
                    {
                        string session_Key = string.Format("HD_{0}_{1}", promotionTaskEn.PromotionID, item.SessionID);
                        if (proSessionRepo_Redis.Exists(key: session_Key))
                            proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: item.Count);

                        string key = string.Format("HD_User_{0}_{1}_{2}", promotionEn.ID, item.SessionID, promotionTaskEn.UserID);
                        //过期时间
                        TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                        proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                        #region 退还统计数据
                        await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID, promotionID: orderEn.PromotionID,
                                                                        userID: promotionTaskEn.UserID, count: -item.Count);
                        #endregion
                        #region 退还场次统计数据
                        await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID,
                                                                        promotionID: orderEn.PromotionID,
                                                                        userID: promotionTaskEn.UserID,
                                                                        sessionID: item.SessionID, count: -item.Count);
                        #endregion
                    }
                }

            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region 退授权消息推送
        /// <summary>
        /// 退授权消息推送
        /// </summary>
        /// <param name="orderEn">订单</param>
        /// <returns></returns>
        private async Task RefundEmpower(PromotionOrder orderEn)
        {
            var remindEn = await activityRemindRepo.ReduceSuccessCount(activityID: orderEn.PromotionID,
                                                                              userID: orderEn.UserID,
                                                                              sessionID: orderEn.SessionID);
            if (remindEn == null)
            {
                remindEn = await activityRemindRepo.GetRemind(activityID: orderEn.PromotionID,
                                                              userID: orderEn.UserID,
                                                              sessionID: orderEn.SessionID);
                if (remindEn != null)
                {
                    await activityRemindRepo.CompleteTask(id: remindEn.ID);
                }
            }
            else if (remindEn != null && remindEn.RemindCount < 1)
            {
                await activityRemindRepo.CompleteTask(id: remindEn.ID);
            }
        }
        #endregion

        #region 退资格核心
        /// <summary>
        /// 退资格核心
        /// </summary>
        /// <param name="orderEn">订单</param>
        /// <returns></returns>
        private async Task RefundDiscount(PromotionOrder orderEn)
        {
            if (!string.IsNullOrEmpty(orderEn.OrderRecord) && !string.IsNullOrEmpty(orderEn.OrderRightsID) && orderEn.BenefitAmout > 0)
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
        }
        #endregion


        #region 退的时候判断是否支持退款退库存


        #region 投放--从券中心再次拿库存过来
        private async Task<bool> PutCoupon(Mc.Mall.Entity.Promotion promotionEn, long userID, string userName, int putCount)
        {
            // 
            bool isSuccess = false;
            try
            {
                var model = promotionEn.RewardPlanList[0];
                var putList = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                PutInCouponEntity editPutInCoupon = new PutInCouponEntity();
                editPutInCoupon.CardVoucherRuleID = model.CardVoucherID;
                editPutInCoupon.EDMaxGet = (int)model.PerDayLimite;
                editPutInCoupon.EPMaxGet = (int)model.PerLimit;
                editPutInCoupon.ID = model.RefID;
                editPutInCoupon.IsEDMaxGetInfinite = model.IsEDMaxGetInfinite;
                editPutInCoupon.IsEPMaxGetInfinite = model.IsEPMaxGetInfinite;
                editPutInCoupon.PutInChannelID = 2;//活动
                editPutInCoupon.StoreCount = putCount;
                editPutInCoupon.ThirdPartyID = promotionEn.ID;
                editPutInCoupon.ThirdPartyName = promotionEn.Name;
                editPutInCoupon.ThirdPartyItemID = model.ID;
                editPutInCoupon.EPEDMaxGet = Convert.ToInt32(model.EPEDMaxGet);
                editPutInCoupon.IsEPEDMaxGetInfinite = true;
                if (model.EPEDMaxGet > 0)
                {
                    editPutInCoupon.IsEPEDMaxGetInfinite = false;
                }
                editPutInCoupon.Type = (Mc.CouponCenter.Enum.CardVoucherType)model.CardVoucherTypeID;
                putList.Add(editPutInCoupon);
                var d = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
                {
                    MallID = promotionEn.MallID,
                    UserID = 0,
                    UserName = $"{userName}[{userID}]退货退还场次名额新增券名额",
                    UpdatePutInCoupon = putList
                });
            }
            catch
            {
                isSuccess = false;
            }
            return isSuccess;
        }
        #endregion

        #endregion
    }
}
