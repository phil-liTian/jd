using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.TaskCore.Repository;
using Mc.QualificationDiscountCore.Enum;
using MongoDB.Driver.Builders;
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
    /// 手动退款
    /// </summary>
    public class ActivityRefundService
    {
        #region 仓储与构造
        private ActivityRefundTaskRepo activityTaskRepo;
        private PromotionRepo promotionRepo;
        private PromotionOrderRepo promotionOrderRepo;
        private PromotionSessionRepo promotionSessionRepo;
        private PromotionOrderLogRepo promotionOrderLogRepo;
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionRefundOrderLogRepo refundOrderLogRepo;
        private ActivitySignStatisticsRepo activitySignStatRepo;
        private PromotionSignRepo signRepo;
        private PromotionSession_RedisRepo proSessionRepo_Redis;
        private ActivityRemindRepo activityRemindRepo;
        private PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        private CommonService commonService;
        private ActCycleLimitService actCycleLimitService;
        public ActivityRefundService(PromotionRepo promotionRepo, ActivityRefundTaskRepo activityTaskRepo,
            PromotionOrderRepo promotionOrderRepo, PromotionSessionRepo promotionSessionRepo, PromotionOrderLogRepo promotionOrderLogRepo,
            PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionSignRepo signRepo,
            ActivitySignStatisticsRepo activitySignStatRepo, PromotionSession_RedisRepo proSessionRepo_Redis,
            ActivityRemindRepo activityRemindRepo, PromotionResetDiscountTaskRepo promotionDiscountTaskRepo, CommonService commonService, ActCycleLimitService actCycleLimitService)
        {
            this.promotionRepo = promotionRepo;
            this.activityTaskRepo = activityTaskRepo;
            this.promotionOrderRepo = promotionOrderRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionOrderLogRepo = promotionOrderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.signRepo = signRepo;
            this.activitySignStatRepo = activitySignStatRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
            this.activityRemindRepo = activityRemindRepo;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
            this.commonService = commonService;
            this.actCycleLimitService = actCycleLimitService;
        }
        #endregion

        public async Task Execute()
        {
            var taskCount = await activityTaskRepo.IsExists();
            if (taskCount < 1)
            {
                return;
            }
            var promotionTaskEn = await activityTaskRepo.GetQueueTask();
            if (promotionTaskEn == null || promotionTaskEn.ID < 1)
            {
                return;
            }
            #region 查询活动
            var promotionEn = await promotionRepo.GetAsync(id: promotionTaskEn.PromotionID);
            if (promotionEn == null)
            {
                await activityTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "活动不存在");
                return;
            }
            #endregion

            #region 退款前查询商场状态 -- 若状态不是正常则不让退款
            try
            {
                var mallRequest = new Mall.Service.ContractModel.GetMallInfoRequest();
                mallRequest.MallID = promotionEn.MallID;
                var mallResult = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(mallRequest);
                if(!(mallResult != null && mallResult.Data != null && mallResult.Data.MallID == promotionEn.MallID))
                {
                    await activityTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "查询商场状态非正常");
                    return;
                }
            }
            catch
            {
                await activityTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "查询商场异常");
                return;
            }
            #endregion

            #region 通过订单id查询数据
            var orderEn = await promotionOrderRepo.GetAsync(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                await activityTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "找不到订单");
                return;
            }
            #endregion
            #region 查场次
            var sessionEn = await promotionSessionRepo.GetAsync(id: promotionTaskEn.SessionID);
            if (sessionEn == null)
            {
                await activityTaskRepo.ModifyDesc(id: promotionTaskEn.ID, desc: "场次不存在");
                return;
            }
            #endregion
            #region 退钱
            if ((promotionTaskEn.ActionType & ActionType.RefundAmount) == ActionType.RefundAmount)
            {
                var isContinue = await RefundAmount(promotionTaskEn: promotionTaskEn, orderEn: orderEn);
                if (!isContinue)
                    return;
            }
            #endregion

            #region 退积分
            var isRefundBonusTrue = true;
            if ((promotionTaskEn.ActionType & ActionType.RefundBonus) == ActionType.RefundBonus)
            {
                isRefundBonusTrue = await RefundBonus(orderEn: orderEn, promotionTaskEn: promotionTaskEn);
                if (!isRefundBonusTrue)
                {
                    return;
                }
            }
            #endregion

            #region 退库存
            if (isRefundBonusTrue && (promotionTaskEn.ActionType & ActionType.RefundStock) == ActionType.RefundStock)
            {
                await RefundStock(orderEn:orderEn, promotionTaskEn: promotionTaskEn);

                await RefundStockPutCouponStock(promotionEn: promotionEn, order: orderEn);
            }
            #endregion

            #region 券作废
            if (isRefundBonusTrue && (promotionTaskEn.ActionType & ActionType.RefundCoupon) == ActionType.RefundCoupon)
            {
                await CancelCoupon(promotionEn: promotionEn, promotionTaskEn: promotionTaskEn, orderEn: orderEn);
            }
            #endregion

            #region 退Redis库存
            if(sessionEn != null && sessionEn.ID > 0)
            {
                await RefundRedisStock(promotionTaskEn: promotionTaskEn, orderEn: orderEn, sessionEn: sessionEn);
            }
            #endregion

            #region 退优惠核心
            await RefundParkDiscount(promotionEn: promotionEn, orderEn: orderEn);
            #endregion

            #region 退资格核心
            await RefundDiscount(orderEn: orderEn);
            #endregion

            #region 退场次限制--周期限制
            if(promotionEn.IsSignLimit.HasValue &&  promotionEn.IsSignLimit.Value && promotionEn.IsSignCycleLimit && promotionEn.CyclePersionLimit > 0 && 
               promotionEn.CycleSessionLimit > 0)
            {
                await actCycleLimitService.DeductionLimit(order: orderEn);
            }
            #endregion
        }

        #region 退钱
        private async Task<bool> RefundAmount(ActivityRefundTask promotionTaskEn,PromotionOrder orderEn)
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
                refundParam.Amount = Convert.ToDecimal(orderEn.ActualPayAmount);
            }
            refundParam.OperatorUserId = 1;
            refundParam.OperatorName = "手动申请退款";
            refundParam.RefundDes = "手动申请退款";
            if (orderEn.ActualPayAmount > 0)
            {
                try
                {
                    var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(request: refundParam);
                    if (refundResult.Code == 1)
                    {
                        //退款回调里面再去执行之后的任务数据

                        return false;
                    }
                    else
                    {
                        //如果退款单创建失败  则重启任务
                        await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", refundResult.Message));
                    }
                }
                catch (Exception ex)
                {
                    //如果退款单创建失败  则重启任务
                    await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", ex.Message));
                    return false;
                }
                //不管成功Or失败都退出 待任务重启或退款回调
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region 退积分
        private async Task<bool> RefundBonus(PromotionOrder orderEn, ActivityRefundTask promotionTaskEn)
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
                RefID = string.IsNullOrEmpty(orderEn.ParentOrderNo)? orderEn.OrderNo:orderEn.ParentOrderNo,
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
                        await activityTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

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
                    await activityTaskRepo.ResetTaskBonus(id: promotionTaskEn.ID, msg: string.Format("{0}", bonusResponse.Message));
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
                return true;
                #endregion
            }
            catch (Exception ex)
            {
                if (promotionTaskEn.RetryOverCount == 0)
                {
                    //三次调用失败则把任务更改为失败
                    await activityTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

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
                await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: "调用积分接口错误C" + ex.Message);
                return false;
            }
            #endregion
        }
        #endregion

        #region 退库存
        private async Task RefundStock(PromotionOrder orderEn, ActivityRefundTask promotionTaskEn)
        {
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
            #region 报名记录更改为报名失败
            var signEn = await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Deleted);
            if (signEn != null && signEn.AuditStatus.HasValue && (signEn.AuditStatus.Value == AuditStatus.AuditYes || signEn.AuditStatus.Value == AuditStatus.NotAudit))
            {
                await signRepo.CancelOrder(id: promotionTaskEn.SignID);
            }
            #endregion
            await activityTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
            // 订单退款状态改为已退款
            await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo);
            //await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo, isSearch: true);
            #region 发布退款订阅
            try
            {
                if (orderEn.CouponStatus == PromotionCouponStatus.SendSuccess)
                {
                    //var signEn = await signRepo.GetAsync(promotionTaskEn.SignID);
                    if (signEn != null && signEn.ID > 0)
                    {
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
            }
            catch (Exception ex)
            {

            }
            #endregion
        }
        #endregion

        #region 券作废
        private async Task CancelCoupon(Mc.Mall.Entity.Promotion promotionEn, ActivityRefundTask promotionTaskEn,PromotionOrder orderEn)
        {
            var cancelCoupon = new CancelByBusinessIDParam()
            {
                MallID = promotionEn.MallID,
                UID = promotionTaskEn.UserID,
                BussinessID = orderEn.OrderNo,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeople = "",
                ChangePeopleID = promotionTaskEn.UserID,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                IsAllSuccess = true
            };
            var cancelCouponResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(request: cancelCoupon);
            if (cancelCouponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {

            }
        }
        #endregion

        #region 退Redis库存
        private async Task RefundRedisStock(ActivityRefundTask promotionTaskEn, PromotionOrder orderEn,PromotionSession sessionEn)
        {
            try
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
            catch
            {

            }
            #region 退款通过后等于此次报名作废了，那么减少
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
            #endregion
        }
        #endregion

        #region 退优惠核心
        private async Task RefundParkDiscount(Mc.Mall.Entity.Promotion promotionEn, PromotionOrder orderEn)
        {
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
                        var parentOrderEn = await promotionOrderRepo.GetOrderByOrderNo(orderNo: orderEn.ParentOrderNo);
                        if (parentOrderEn.SignIDList != null && parentOrderEn.SignIDList.Count > 0)
                        {
                            // 查询已经退款的子订单数量
                            var count = await promotionOrderRepo.GetResetOrderCount(parentOrderNo: orderEn.ParentOrderNo);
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
        }
        #endregion

        #region 退资格核心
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

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="promotion">活动实体</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(Mall.Entity.Promotion promotion, long userID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Discount.Service.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = promotion.MallID,
                BusiType = Discount.Service.Enum.QualificationDiscount.BusiType.Activity,
                SceneID = Discount.Service.Enum.QualificationDiscount.SceneType.Preferential,
                BusinessID = promotion.ID.ToString(),
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {
                var result = await Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await Discount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: promotion.MallID, busiType:BusiType.Activity.GetValue(),
                                                sceneID: SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: promotion.MallID, busiType:BusiType.Activity.GetValue(),
                                                sceneID:SceneType.Preferential.GetValue(),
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


        #region 退的时候判断是否支持退款退库存

        private async Task RefundStockPutCouponStock(Mc.Mall.Entity.Promotion promotionEn,PromotionOrder order)
        {
            if(order.IsRefundStock)
            {
                var storeCount = 0;
                if(order.SessionID < 1)
                {
                    storeCount = order.SignSessions.Sum(o => o.Count);
                    var isSuccess = await PutCoupon(promotionEn,userID:order.UserID,userName:order.UserName,putCount:storeCount);
                    if (isSuccess)
                    {
                        foreach (var item in order.SignSessions)
                        {
                            await promotionSessionRepo.ModifySessionStore(item.SessionID, item.Count, (promotionEn.IsNeedSign && promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1));
                        }
                    }
                }
                else
                {
                    storeCount = 1;
                    var isSuccess = await PutCoupon(promotionEn, userID: order.UserID, userName: order.UserName, putCount: storeCount);
                    if (isSuccess)
                    {
                        await promotionSessionRepo.ModifySessionStore(order.SessionID, 1, (promotionEn.IsNeedSign && promotionEn.SessionType == PromotionSessionType.Multi && promotionEn.MultiSessionType == 1));
                    }
                   
                }

               
            }
        }

        #region 投放--从券中心再次拿库存过来
        private async Task<bool> PutCoupon(Mc.Mall.Entity.Promotion promotionEn,long userID,string userName,int putCount)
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
                    UserID = userID,
                    UserName = $"{userName}[{userID}]退货退还场次名额新增券名额",
                    UpdatePutInCoupon = putList
                });
                if(d.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    isSuccess = true;
                }
                else
                {
                    isSuccess = false;
                }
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
