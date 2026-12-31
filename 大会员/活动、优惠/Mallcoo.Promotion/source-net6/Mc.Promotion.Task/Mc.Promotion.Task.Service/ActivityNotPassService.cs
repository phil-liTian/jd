using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol.Std;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.TaskCore.Repository;
using Mc.QualificationDiscountCore.Enum;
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
    /// 自动不通过退
    /// </summary>
    public class ActivityNotPassService
    {
        #region 仓储与构造
        private PromotionRepo promotionRepo;
        private MallInfoService mallInfoService;
        private PromotionSignRepo promotionSignRepo;
        private PromotionOrderRepo orderRepo;
        private PromotionTaskRepo taskRepo;
        //private TemplateMessageService templateMessageService;
        private PromotionRefundOrderRepo refundOrderRepo;
        private PromotionRefundOrderLogRepo refundOrderLogRepo;
        private PromotionResetDiscountTaskRepo promotionDiscountTaskRepo;
        public ActivityNotPassService(PromotionRepo promotionRepo, MallInfoService mallInfoService, PromotionSignRepo promotionSignRepo,
            PromotionOrderRepo orderRepo, PromotionTaskRepo taskRepo, //TemplateMessageService templateMessageService,
            PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionResetDiscountTaskRepo promotionDiscountTaskRepo)
        {
            this.promotionRepo = promotionRepo;
            this.mallInfoService = mallInfoService;
            this.promotionSignRepo = promotionSignRepo;
            this.orderRepo = orderRepo;
            this.taskRepo = taskRepo;
            //this.templateMessageService = templateMessageService;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.promotionDiscountTaskRepo = promotionDiscountTaskRepo;
        }
        #endregion

        #region 执行Job
        public async Task ExcuteAuditNotPassJob()
        {
            var nowTime = DateTime.Now;
            /*
              * 需要执行自动审核的活动至少需要满足以下几个基本条件
              * 1. 状态是正常的
              * 2. 需要报名且需要审核报名的
              * 3. 有设置自动不通过时间且当前已经过了自动不通过时间的
              * 4. 活动结束时间
              */
            var promotionList = await promotionRepo.GetListAsync(x => x.Status == Status.Normal && x.IsAudit && x.IsNeedSign && x.Version >= 2 && (x.NoPassTime != null && x.NoPassTime < nowTime) && x.EndTime > nowTime);
            if (promotionList != null && promotionList.Count > 0)
            {
                #region 获取活动对应的商场地址
                var mallIDList = promotionList.Select(x => x.MallID);
                var request = new Promotion.Service.ContractModel.GetMallListRequest()
                {
                    MallIDList = mallIDList.ToList()
                };
                var mallListResponse = await mallInfoService.GetMallList(request);
                List<MallInfoModel> mallList = new List<MallInfoModel>();
                if (mallListResponse.Code == 1)
                {
                    mallList = mallListResponse.Data;
                }
                #endregion
                var promotionIDList = promotionList.Select(x => x.ID).ToList();
                #region 查询报名数据
                //活动冻结，且审核状态为未审核且不是自动审核报名时间是当前时间两分钟前的
                var promotionSignList = await promotionSignRepo.GetListAsync(x => x.Status == Status.Freezed & x.Version == 2 && promotionIDList.Contains(x.PromotionID) && x.AuditStatus == AuditStatus.NotAudit && !x.IsAutoCheck && x.SignTime <= nowTime.AddMinutes(-2));
                #endregion
                #region 查询订单数据
                var orderList = await orderRepo.GetOrderList(promotionIdList: promotionIDList);
                #endregion

                await CycleSignList(promotionSignList: promotionSignList, promotionList: promotionList, orderList: orderList, mallList: mallList, nowTime: nowTime);

            }

        }
        #endregion

        #region 循环报名数据
        private async Task CycleSignList(List<Mc.Promotion.ActivityEntity.PromotionSign> promotionSignList,List<Mc.Mall.Entity.Promotion> promotionList,
            List<PromotionOrder> orderList, List<MallInfoModel> mallList,DateTime nowTime)
        {
            #region 循环报名数据
            if (promotionSignList != null && promotionSignList.Count > 0)
            {
                var discountResetList = new List<DiscountResetModel>();
                var parentOList = new List<DiscountModel>();

                foreach (var item in promotionSignList)
                {
                    var promotionEn = promotionList.Find(x => x.ID == item.PromotionID);
                    var orderEn = orderList.Find(x => x.MallID == item.MallID && x.PromotionID == item.PromotionID && x.SessionID == item.SessionID && x.UserID == item.UID && x.SignID == item.ID);
                    if (promotionEn != null && orderEn != null)
                    {
                        //先查询当前订单是否已经退订过
                        var taskOrder = await taskRepo.GetAsync(x => x.OrderID == orderEn.ID);
                        if (taskOrder != null)
                            continue;

                        #region 报名审核状态更改为审核不通过
                        var signEn = await promotionSignRepo.GetSignNotPass(id:item.ID,nowTime:nowTime);
                        #endregion
                        if (signEn != null)
                        {
                            var refundOrderNo = IdBuilder.CreateRefundOrderId(orderEn.UserID);
                            #region 增加退的任务以及增加退单日志
                            await InsertTask(promotion: promotionEn, order: orderEn, signID: item.ID, refundOrderNo: refundOrderNo, tryCount: 3);
                            await RefundTask(promotion: promotionEn, order: orderEn, refundOrderNo: refundOrderNo);
                            #endregion

                            #region 报名失败后推送消息通知
                            try
                            {
                                var promotion = promotionList.FirstOrDefault(x => x.ID == item.PromotionID);
                                var mall = mallList.FirstOrDefault(x => x.MallID == item.MallID);
                                //消息推送参数
                                 Dictionary<string, string> parameters = new Dictionary<string, string>();
                                 parameters.Add("activityAddress", mall != null ? mall.Address : "");
                                 parameters.Add("activityTime", promotion.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                                 parameters.Add("activityId", promotion.ID.ToString());
                                 parameters.Add("activityName", promotion.Name);

                                #region 20240913 咨询产品后 去掉 消息中心1.0
                                /* TemplateMessage templateMessage = new TemplateMessage()
                                 {
                                     BusinessId = promotion.ID.ToString(),
                                     BusinessModuleId = "activity",
                                     BusinessNodeId = "activitysignFail",
                                     MallId = (int)promotion.MallID,
                                     Parameters = parameters,
                                     UserId = item.UID
                                 };
                                 //推送消息
                                 //templateMessageService.SendAsync(templateMessage);
                                 TemplateMessageService.Instance.SendAsync(templateMessage);*/
                                #endregion

                                //推送消息
                                var msgReq = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                {
                                    Event = "activitysignFail",
                                    Module = "activity",
                                    MallId = promotion.MallID,
                                    Parameters = parameters,
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = orderEn.UserID },
                                };
                                var result = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq);
                                //推送消息
                                /*var msgReq1 = new MessageCenter2.Client.Std.contract.SendMessageRequest
                                {
                                    Event = "activitysignFail",
                                    Module = "activity",
                                    MallId = promotion.MallID,
                                    Parameters = parameters,
                                    Order = new MessageCenter2.Client.Std.contract.OrderCollection { AuthApplyId = orderEn.AuthApplyID },
                                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth { UserId = orderEn.UserID },
                                };
                                var result1 = MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(msgReq1);*/
                            }
                            catch { }
                            #endregion

                            #region 一批都审核失败 则加入退订优惠核心

                            if (promotionEn.IsJoinDiscount.HasValue && promotionEn.IsJoinDiscount.Value == true &&
                                !string.IsNullOrEmpty(promotionEn.CommpageID) &&
                                !string.IsNullOrEmpty(orderEn.RightsID) && !string.IsNullOrEmpty(orderEn.SerialNo))
                            {
                                var isHasParentOrderNo = !string.IsNullOrEmpty(orderEn.ParentOrderNo);
                                if (!isHasParentOrderNo)
                                {
                                    #region 如果没有直接退
                                    discountResetList.Add(new DiscountResetModel()
                                    {
                                        BusinessID = promotionEn.ID.ToString(),
                                        BusiType = 5,
                                        MallID = promotionEn.MallID,
                                        RightsID = orderEn.RightsID,
                                        SerialNo = orderEn.SerialNo,
                                        SceneType = 101,
                                        UserID = signEn.UID
                                    });
                                    #endregion
                                }
                                else
                                {
                                    var parentOrder = parentOList.Find(x => x.ParentOrderNo == orderEn.ParentOrderNo);
                                    if (parentOrder == null)
                                    {
                                        #region 不存在
                                        // 查询主订单数据
                                        var parentOrderEn = await orderRepo.GetOrderByOrderNo(orderNo: orderEn.ParentOrderNo);
                                        // 查询已经退款的子订单数量
                                        var count = await orderRepo.GetResetOrderCount(parentOrderNo: orderEn.ParentOrderNo);
                                        parentOList.Add(new DiscountModel()
                                        {
                                            MallID = promotionEn.MallID,
                                            ParentOrderNo = orderEn.ParentOrderNo,
                                            RecieveCount = parentOrderEn == null ? 0 : parentOrderEn.SignIDList.Count,
                                            ResetCount = count + 1,
                                            UserID = signEn.UID,
                                            BusiType = 5,
                                            SceneType = 101,
                                            BusinessID = promotionEn.ID.ToString(),
                                            RightsID = orderEn.RightsID,
                                            SerialNo = orderEn.SerialNo
                                        });
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 存在时
                                        parentOrder.ResetCount += 1;
                                        #endregion
                                    }
                                }
                            }

                            #endregion
                        }
                    }
                }

                #region 判断退订的订单数据是否满足一批次都被退了 如果是 则退优惠核心
                #region 查询是否有满足一批次都退订的
                if (parentOList != null && parentOList.Count > 0)
                {
                    var satisfyConditionList = parentOList.FindAll(x => x.ResetCount >= x.RecieveCount);
                    if (satisfyConditionList != null && satisfyConditionList.Count > 0)
                    {
                        foreach (var item in satisfyConditionList)
                        {
                            discountResetList.Add(new DiscountResetModel()
                            {
                                BusinessID = item.BusinessID,
                                BusiType = item.BusiType,
                                MallID = item.MallID,
                                RightsID = item.RightsID,
                                SceneType = item.SceneType,
                                SerialNo = item.SerialNo,
                                UserID = item.UserID
                            });
                        }
                    }
                }
                #endregion

                #region 查看是否有需要退订的 有则退优惠核心
                if (discountResetList != null && discountResetList.Count > 0)
                {
                    foreach (var item in discountResetList)
                    {
                        await ReceiveRollBack(mallID: item.MallID, businessID: item.BusinessID, userID: item.UserID, commPageRightID: item.RightsID,
                                              commPageGuid: item.SerialNo, busiType: item.BusiType, sceneID: item.SceneType);
                    }
                }
                #endregion

                #endregion

            }
            #endregion
        }
        #endregion

        #region 插入任务
        /// <summary>
        /// 插入任务
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <param name="signID">报名ID</param>
        /// <param name="tryCount">重试次数</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task InsertTask(Mall.Entity.Promotion promotion, PromotionOrder order, long signID, string refundOrderNo, int tryCount = 3)
        {
            Mall.Entity.PromotionTask proTask = new Mall.Entity.PromotionTask();
            proTask.TaskNo = refundOrderNo;
            proTask.OrderID = order.ID;
            proTask.PromotionID = promotion.ID;
            proTask.SessionID = order.SessionID;
            proTask.SignID = signID;
            proTask.UserID = order.UserID;
            proTask.TryCount = tryCount;
            proTask.RetryOverCount = tryCount;
            proTask.ActionType = ActionType.None;
            proTask.Status = PromotionTaskStatus.Queue;
            proTask.Desc = "自动过期";
            if (promotion.PayType == PromotionPayType.AllBonus)
            {
                proTask.ActionType = ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退积分+退库存";
            }
            else if (promotion.PayType == PromotionPayType.AllMoney)
            {
                proTask.ActionType = ActionType.RefundAmount | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退钱+退库存";
            }
            else if (promotion.PayType == PromotionPayType.Mixed)
            {
                proTask.ActionType = ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                proTask.ActionTypeDesc = "退钱+退积分+退库存";
            }
            else
            {
                proTask.ActionType = ActionType.RefundStock;
                proTask.ActionTypeDesc = "退库存";
            }
            await taskRepo.InsertAsync(proTask);
        }
        #endregion


        #region 增加退单日志
        /// <summary>
        /// 增加退单日志
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <returns></returns>
        private async Task RefundTask(Mall.Entity.Promotion promotion, PromotionOrder order, string refundOrderNo)
        {
            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderNo = order.OrderNo;
            refundOrder.RefundOrderNo = refundOrderNo;
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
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
            refundOrder.IsRefundStock = order.PayType == PromotionPayType.Free ? true : false;
            refundOrder.Updator = "系统任务";
            refundOrder.Reason = "自动审核不通过";
            await refundOrderRepo.InsertAsync(refundOrder);

            PromotionRefundOrderLog refundOrderLog = new PromotionRefundOrderLog();
            refundOrderLog.RefundOrderID = refundOrder.ID;
            refundOrderLog.MallID = promotion.MallID;
            refundOrderLog.RefundOrderNo = refundOrder.RefundOrderNo;
            refundOrderLog.PromotionID = promotion.ID;
            refundOrderLog.PromotionName = promotion.Name;
            refundOrderLog.SessionID = order.SessionID;
            refundOrderLog.UserID = order.UserID;
            refundOrderLog.RefundOrderStatusOld = PromotionRefundOrderStatus.Refunding;
            refundOrderLog.OperateDesc = "系统任务-->自动审核不通过退还操作";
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

        #endregion

        #region 回滚领取的优惠核心
        /// <summary>
        /// 回滚领取的优惠核心
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="commPageRightID">优惠核心回滚ID</param>
        /// <param name="commPageGuid">唯一值</param>
        /// <returns></returns>
        private async Task ReceiveRollBack(long mallID, string businessID, long userID, string commPageRightID,
            string commPageGuid, int busiType, int sceneID)
        {
            var rollBackRequest = new Discount.Service.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = mallID,
                BusiType = (Discount.Service.Enum.QualificationDiscount.BusiType)busiType,
                SceneID = (Discount.Service.Enum.QualificationDiscount.SceneType)sceneID,
                BusinessID = businessID,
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
                        await CommPageResetTask(mallID: mallID, busiType: busiType, sceneID: sceneID, businessID: businessID,
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: mallID, busiType: busiType, sceneID: sceneID, businessID: businessID,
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

    }
}
