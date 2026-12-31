using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Promotion.Code;
using Mc.Promotion.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using McLog4g = Mc.Log;
using HuiEntity = Mc.Mall.Entity;
using ParkClient = Mc.Park.DiscountService;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 活动退款任务
    /// </summary>
    public class ActivityRefundService
    {
        #region 仓储
        /// <summary>
        /// 退款任务
        /// </summary>
        private static ActivityRefundTaskRepo activityTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRefundTaskRepo>();
            }
        }
        /// <summary>
        /// 活动仓储
        /// </summary>
        private static PromotionRepo promotionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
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
        /// 场次
        /// </summary>
        private static PromotionSessionRepo promotionSessionRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSessionRepo>();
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
        /// 退单
        /// </summary>
        private static PromotionRefundOrderRepo refundOrderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRefundOrderRepo>();
            }
        }

        /// <summary>
        /// 退单日志
        /// </summary>
        private static PromotionRefundOrderLogRepo refundOrderLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRefundOrderLogRepo>();
            }
        }

        /// <summary>
        /// 报名仓储
        /// </summary>
        private static PromotionSignRepo signRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }
        /// <summary>
        /// Redis操作
        /// </summary>
        private static PromotionSessionRepo_Redis proSessionRepo_Redis
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSessionRepo_Redis>();
            }
        }
        /// <summary>
        /// 用户报名统计
        /// </summary>
        private static ActivitySignStatisticsRepo activitySignStatRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivitySignStatisticsRepo>();
            }
        }
        /// <summary>
        /// 优惠核心
        /// </summary>
        private static PromotionResetDiscountTaskRepo promotionDiscountTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionResetDiscountTaskRepo>();
            }
        }
        /// <summary>
        /// 优惠核心
        /// </summary>
        private static ActivityRemindRepo activityRemindRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRemindRepo>();
            }
        }
        #endregion

        #region 执行任务
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task ExcuteJob()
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

            #region 通过订单id查询数据
            var orderEn = await promotionOrderRepo.Get(id: promotionTaskEn.OrderID);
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

                            return;
                        }
                        else
                        {
                            //如果退款单创建失败  则重启任务
                            await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", refundResult.Message));
                        }
                    }
                    catch (Exception ex)
                    {
                        Logtxt(JsonConvert.SerializeObject(ex));
                        //如果退款单创建失败  则重启任务
                        await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("退款单创建失败,{0}", ex.Message));
                        return;
                    }
                    //不管成功Or失败都退出 待任务重启或退款回调
                    return;
                }
                #endregion

            }
            #endregion

            #region 退积分
            // 积分是否退成功
            var isRefundBonusTrue = true;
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


                            return;
                        }

                        //失败
                        isRefundBonusTrue = false;
                        await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: string.Format("{0}", bonusResponse.Message));
                        return;
                    }
                    isRefundBonusTrue = true;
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


                        return;
                    }

                    //失败
                    isRefundBonusTrue = false;
                    await activityTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: "调用积分接口错误C" + ex.Message);
                    return;
                }
                #endregion

                #endregion
            }
            #endregion

            #region 退库存
            if (isRefundBonusTrue && (promotionTaskEn.ActionType & ActionType.RefundStock) == ActionType.RefundStock)
            {
                #region 退库存
                //await promotionSessionRepo.ModifySessionStore(id: sessionEn.ID, storeCount: 1);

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
                var signEn= await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Deleted);
                if(signEn!=null &&signEn.AuditStatus.HasValue &&(signEn.AuditStatus.Value == AuditStatus.AuditYes || signEn.AuditStatus.Value == AuditStatus.NotAudit))
                {
                    await signRepo.ModifySignStatusErr(id: promotionTaskEn.SignID);
                }
                #endregion
                await activityTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);
                // 订单退款状态改为已退款
                await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo);
                await promotionOrderRepo.UpdateRefundOrder(orderID: promotionTaskEn.OrderID, refundTaskNo: promotionTaskEn.RefundTaskNo, isSearch: true);
                #endregion
            }
            #endregion

            #region 券作废  
            try
            {
                if (isRefundBonusTrue && (promotionTaskEn.ActionType & ActionType.RefundCoupon) == ActionType.RefundCoupon)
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
            }
            catch (Exception ex)
            {
                McLog4g.Log4Helper.GetInstance.Info(ex.Message + "券作废操作异常");
                // 券作废失败
            }
                //Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID()
            #endregion

            #region 库存退之后 Redis库存也退回

            try
            {
                //减少场次库存失败 则释放用户Redis
                if (sessionEn != null && sessionEn.ID > 0)
                {
                    string session_Key = string.Format("HD_{0}_{1}", promotionTaskEn.PromotionID, promotionTaskEn.SessionID);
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
                    //foreach (var item in orderEn.SignSessions)
                    //{
                    //    string session_Key = string.Format("HD_{0}_{1}", promotionTaskEn.PromotionID, item.SessionID);
                    //    proSessionRepo_Redis.OperationSessionCount(key: session_Key, value: item.Count);

                    //    string key = string.Format("HD_User_{0}_{1}_{2}", promotionEn.ID, item.SessionID, promotionTaskEn.UserID);
                    //    //过期时间
                    //    TimeSpan expiryTimeSpan = new TimeSpan(0, 0, 1);
                    //    proSessionRepo_Redis.SetSessionUserRedis(key: key, value: 1, ts: expiryTimeSpan);

                    //    #region 退还统计数据
                    //    await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID, promotionID: orderEn.PromotionID,
                    //                                                    userID: promotionTaskEn.UserID, count: -item.Count);
                    //    #endregion
                    //    #region 退还场次统计数据
                    //    await activitySignStatRepo.ReturnStatisticStock(mallID: orderEn.MallID,
                    //                                                    promotionID: orderEn.PromotionID,
                    //                                                    userID: promotionTaskEn.UserID,
                    //                                                    sessionID: item.SessionID, count: -item.Count);
                    //    #endregion
                    //}
                }

            }
            catch (Exception ex)
            {
                McLog4g.Log4Helper.GetInstance.Info(ex.Message + "Redis库存操作异常");

                ;
            }
            #endregion

            #region 退款通过后等于此次报名作废了，那么减少
            var remindEn = await activityRemindRepo.ReduceSuccessCount(activityID: orderEn.PromotionID,
                                                                       userID: orderEn.UserID,
                                                                       sessionID: orderEn.SessionID);
            if(remindEn == null)
            {
                remindEn = await activityRemindRepo.GetRemind(activityID: orderEn.PromotionID,
                                                              userID: orderEn.UserID,
                                                              sessionID: orderEn.SessionID);
                if(remindEn != null)
                {
                    await activityRemindRepo.CompleteTask(id: remindEn.ID);
                }
            }
            else if(remindEn != null && remindEn.RemindCount < 1)
            {
                await activityRemindRepo.CompleteTask(id: remindEn.ID);
            }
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

            #region 判断退之后是否需要去掉消息通知

            #endregion
        }
        #endregion

        /// <summary>
        /// 记录本地日志
        /// </summary>
        /// <param name="messgae"></param>
        private static void Logtxt(string messgae)
        {
            try
            {
                var path = System.AppDomain.CurrentDomain.BaseDirectory + "refundlog" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                File.AppendAllText(path, "\r\n" + messgae);
            }
            catch { };
        }

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="promotion">活动实体</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task ReceiveRollBack(HuiEntity.Promotion promotion, long userID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = promotion.MallID,
                BusiType = Park.Enum.QualificationDiscount.BusiType.Activity,
                SceneID = Park.Enum.QualificationDiscount.SceneType.Preferential,
                BusinessID = promotion.ID.ToString(),
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {                
                var result = await ParkClient.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await ParkClient.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: promotion.MallID, busiType: Park.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Park.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: promotion.MallID, busiType: Park.Enum.QualificationDiscount.BusiType.Activity.GetValue(),
                                                sceneID: Park.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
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
        private static async System.Threading.Tasks.Task CommPageResetTask(long mallID, int busiType, int sceneID, string businessID, string serialNo,
                                             long userID, string rightsID)
        {
            var discountTask = new HuiEntity.PromotionResetDiscountTask()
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

    }
}
