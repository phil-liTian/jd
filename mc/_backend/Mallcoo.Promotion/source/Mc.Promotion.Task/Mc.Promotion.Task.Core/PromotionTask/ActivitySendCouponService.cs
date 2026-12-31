using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Service;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 活动发券
    /// </summary>
    public class ActivitySendCouponService
    {
        #region 仓储
        /// <summary>
        /// 任务仓储
        /// </summary>
        private static PromotionTaskRepo promotionTaskRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionTaskRepo>();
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
        /// 提醒
        /// </summary>
        private static ActivityRemindRepo activityRemindRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityRemindRepo>();
            }
        }
        private static PromotionCategoryRepo cgRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionCategoryRepo>();
            }
        }
        #endregion


        public static async System.Threading.Tasks.Task ExcuteSendJob()
        {
            var taskCount = await promotionTaskRepo.IsSendCouponExists();
            if (taskCount < 1)
            {
                return;
            }
            //查询一条发券的任务
            var promotionTaskEn = await promotionTaskRepo.GetSendCouponQueueTask();
            if (promotionTaskEn == null)
            {
                return;
            }
            #region 查询活动
            var promotionEn = await promotionRepo.GetAsync(id: promotionTaskEn.PromotionID);
            if (promotionEn == null)
            {
                return;
            }
            #endregion

            #region 通过订单id查询数据
            var orderEn = await promotionOrderRepo.Get(id: promotionTaskEn.OrderID);
            if (orderEn == null)
            {
                return;
            }
            #endregion

            #region 查询场次
            var sessionEn = await promotionSessionRepo.GetAsync(id: promotionTaskEn.SessionID);
            if (sessionEn == null)
            {
                return;
            }
            #endregion

            if ((promotionTaskEn.ActionType & ActionType.SendCoupon) == ActionType.SendCoupon)
            {
                #region 发券

                #region 发券参数
                var coupReq = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                coupReq.IsAllSuccess = true;
                coupReq.MallID = orderEn.MallID;
                coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;
                coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                var userCouponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                {
                    BussinessID = orderEn.OrderNo,
                    //NickName = nickName,
                    UserName = orderEn.UserName,
                    //CardNo =request.CardNo,
                    Mobile = orderEn.Mobile,
                    PICMID = promotionEn.RewardPlanList[0].RefID,
                    TraceID = orderEn.OrderNo,
                    UserID = orderEn.UserID,
                    EnableTimeC = sessionEn.EnterStartTime,
                    OverdueTimeC = sessionEn.SessionEndTime>DateTime.Now.AddYears(3)? DateTime.Now.AddYears(3).AddSeconds(-1): sessionEn.SessionEndTime,
                    EntranceVoucherInfo = string.Format("{0}-{1}", sessionEn.SessionStartTime, sessionEn.SessionEndTime)                    
                };
                if(GetNameChart(orderEn.RealName)!="")
                {
                    userCouponRequest.RemarkNodeList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode>
                                {
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "姓名",
                                        DescValue =GetNameChart(orderEn.RealName)
                                    },
                                    new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.RemarkNode
                                    {
                                        DescName = "身份证号",
                                        DescValue =GetCardChart(orderEn.IDCard)
                                    }
                    };
                }


                coupReq.UserList.Add(userCouponRequest);
                #endregion

                #region 调用发券接口
                try
                {
                    Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                           sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);

                    if (sendResult.Code == Coupon.API.ClientCode.APIClientCode.Success && sendResult.Data != null && sendResult.Data.Count > 0
                        && (sendResult.Data[0].Code == Coupon.API.ClientCode.APIClientCode.Success
                            || sendResult.Data[0].Code == Coupon.API.ClientCode.APIClientCode.CouponReceive))
                    {
                        #region 成功

                        #region 发券成功之后更新报名记录状态为正常
                        await signRepo.ModifySignStatus(id: promotionTaskEn.SignID, status: Status.Normal, couponID: sendResult.Data[0].CVIID);
                        //任务结束
                        await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

                        #region 发券成功修改订单状态
                        //更改订单状态
                        var tupleOrder = await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, type: 6, couponStatus: PromotionCouponStatus.SendSuccess, orderStatus: PromotionOrderStatus.AuditSuccess);
                        //增加订单日志
                        await promotionOrderLogRepo.InsertAsync(tupleOrder.Item1);

                        #endregion

                        #endregion

                        #region 推送消息通知
                        try
                        {
                            var request = new Promotion.Service.ContractModel.GetMallListRequest()
                            {
                                MallIDList = new List<long> { promotionEn.MallID }
                            };
                            var mallListResponse = await MallInfoService.GetMallList(request);
                            var mallName = mallListResponse.Data?.FirstOrDefault()?.Address;
                            //消息推送参数
                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                            parameters.Add("activityAddress", mallName);
                            parameters.Add("activityTime", string.Format("{0:F}", sessionEn.SessionStartTime));
                            parameters.Add("activityId", promotionEn.ID.ToString());
                            parameters.Add("activityName", promotionEn.Name);

                            TemplateMessage templateMessage = new TemplateMessage()
                            {
                                BusinessId = promotionEn.ID.ToString(),
                                BusinessModuleId = "activity",
                                BusinessNodeId = "activitysignsuccess",
                                MallId = (int)promotionEn.MallID,
                                Parameters = parameters,
                                UserId = orderEn.UserID
                            };
                            //推送消息
                            TemplateMessageService.Instance.SendAsync(templateMessage);

                            var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                            {
                                Event = "activitysignsuccess",
                                Module = "activity",
                                MallId = promotionEn.MallID,
                                Parameters = parameters,
                                UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = orderEn.UserID },
                            };
                            var result = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
                            //推送消息
                        }
                        catch (Exception ex) { }
                        #endregion

                        if (orderEn.IsEmpower && !string.IsNullOrEmpty(orderEn.AuthApplyID))
                        {
                            var parentCategory = await cgRepo.GetParentCategory(mallid: promotionEn.MallID);
                            if (parentCategory != null)
                            {
                                // 活动开始提醒预计推送时间
                                var estimateTime = DateTime.Now;
                                if (parentCategory.SendTimeType == 1)
                                {
                                    #region 活动前多少天
                                    var parentPreTime = parentCategory.PreTime.Value;
                                    estimateTime = sessionEn.EnterStartTime.AddDays(-parentCategory.PreDays)
                                                            .AddHours(parentPreTime.Hour)
                                                            .AddMinutes(parentPreTime.Minute)
                                                            .AddSeconds(parentPreTime.Second);
                                    #endregion
                                }
                                else
                                {
                                    #region 活动前多少小时
                                    estimateTime = sessionEn.EnterStartTime.AddHours(-parentCategory.PreHours);
                                    #endregion
                                }
                                await ActivityRemindFunc(activityEn: promotionEn, sessionID: sessionEn.ID, userID: orderEn.UserID,estimateTime: estimateTime);
                            }
                            
                        }

                        #endregion
                    }
                    else
                    {
                        var msg = "发券失败";
                        if (sendResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            msg = sendResult.Message;
                        }
                        else
                        {
                            if (sendResult.Data != null && sendResult.Data.Count > 0)
                            {
                                msg = sendResult.Data[0].CodeMsg;
                            }
                        }
                        #region 发券失败 超过3次 关闭任务
                        if (promotionTaskEn.RetryOverCount <= 0)
                        {
                            //修改订单状态 【如何处理】
                            //await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, couponStatus: PromotionCouponStatus.SendFaile, orderStatus: PromotionOrderStatus.AuditFaile);
                            //发券失败 订单状态更改为已支付
                            //更改订单状态
                            var tupleOrder = await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, type: 6, couponStatus: PromotionCouponStatus.SendFaile, orderStatus: PromotionOrderStatus.Payed);
                            //增加订单日志
                            await promotionOrderLogRepo.InsertAsync(tupleOrder.Item1);

                            //虽然3次都是失败 但是当前任务已执行完成
                            await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

                        }
                        else
                        {
                            //发券失败重启任务
                            await promotionTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: msg);
                        }
                        #endregion
                    }

                }
                catch (Exception ex)
                {
                    #region 调用发券接口报错 若已经超过3次 则关闭任务
                    if (promotionTaskEn.RetryOverCount <= 0)
                    {
                        //修改订单状态 【如何处理】
                        //await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, couponStatus: PromotionCouponStatus.SendFaile, orderStatus: PromotionOrderStatus.AuditFaile);

                        //更改订单状态
                        var tupleOrder = await promotionOrderRepo.ModifyOrderStatus(id: orderEn.ID, type: 6, couponStatus: PromotionCouponStatus.SendFaile, orderStatus: PromotionOrderStatus.Payed);
                        //增加订单日志
                        tupleOrder.Item1.OperateDesc = tupleOrder.Item1.OperateDesc + ex.Message;
                        await promotionOrderLogRepo.InsertAsync(tupleOrder.Item1);
                        //虽然3次都是失败 但是当前任务已执行完成
                        await promotionTaskRepo.CompleteTask(id: promotionTaskEn.ID, taskStatus: PromotionTaskStatus.Success);

                    }
                    else
                    {
                        //发券失败重启任务
                        await promotionTaskRepo.ResetTask(id: promotionTaskEn.ID, msg: ex.Message);
                    }
                    #endregion 
                }
                #endregion

                #endregion
            }

        }



        #region 活动提醒【活动开始、报名成功、报名失败】
        /// <summary>
        /// 活动提醒【报名成功[活动开始]、报名失败】
        /// </summary>
        /// <param name="activityEn">活动数据</param>
        /// <param name="sessionID">场次ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="isSuccess">是否报名成功</param>
        /// <param name="count">报名成功时使用【场次报名成功次数】</param>
        /// <returns></returns>
        private static async Task<ResponseModel> ActivityRemindFunc(Mall.Entity.Promotion activityEn, long sessionID, long userID, bool isSuccess = true, int count = 1,DateTime? estimateTime =null)
        {
            var result = new ResponseModel();
            bool isTimely = true; // 是否及时通知
            int remindType = 0;  //提醒类型【1、报名开始提醒；2、活动开始提醒；3、报名成功提醒；4、报名失败提醒；】
            #region 报名失败
            if (!isSuccess)
            {
                isTimely = true;
                remindType = 4;
            }
            #endregion
            #region 报名成功
            else
            {
                isTimely = true;
                remindType = 3;
            }
            #endregion

            // 报名成功与失败直接增加数据 任务推送
            var remindEn = new ActivityRemind()
            {
                IsTimely = isTimely,
                RemindType = remindType,
                MallID = activityEn.MallID,
                ActivityID = activityEn.ID,
                IsNeedSign = activityEn.IsNeedSign,
                SessionID = sessionID,
                UserID = userID
            };
            await activityRemindRepo.InsertAsync(entity: remindEn);

            #region 报名成功的情况下需要活动场次开始提醒
            if (isSuccess)
            {
                isTimely = false;
                remindType = 2;
                var isExists = await activityRemindRepo.IsExists(activityID: activityEn.ID, userID: userID, sessionID: sessionID, isTimely: isTimely,
                                                             remindType: remindType, isNeedSign: activityEn.IsNeedSign);
                if (!isExists)
                {
                    remindEn = new ActivityRemind()
                    {
                        IsTimely = isTimely,
                        RemindType = remindType,
                        MallID = activityEn.MallID,
                        ActivityID = activityEn.ID,
                        IsNeedSign = activityEn.IsNeedSign,
                        SessionID = sessionID,
                        UserID = userID,
                        EstimateTime = estimateTime,
                        TotalCount = count,
                        RemindCount = count
                    };
                    await activityRemindRepo.InsertAsync(entity: remindEn);
                }
                else
                {
                    // 新增 默认成功
                    await activityRemindRepo.PlusSuccessCount(activityID: activityEn.ID, userID: userID, sessionID: sessionID, count: count);
                }
            }
            #endregion

            return result;
        }
        #endregion

 		#region 打*号

        #region 姓名
        private static string GetNameChart(string userName)
        {
            try
            {
                if (string.IsNullOrEmpty(userName))
                {
                    return "";
                }
                else
                {
                    //return $"{userName.Substring(0, 1)}**";
                    //return userName;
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
            }
            catch
            {
                return userName;
            }
        }
        #endregion

        #region 身份证
        private static string GetCardChart(string idCard)
        {
            //return idCard;
            //if (string.IsNullOrEmpty(idCard) || idCard.Length < 8)
            //{
            //    return "";
            //}
            //else
            //{
            //    return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
            //}
            try
            {
                if (string.IsNullOrEmpty(idCard))
                {
                    return idCard;
                }
                else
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
            }catch
            {
                return idCard;
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private static string GetDZCardHideChart(string[] idCardArr)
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

    }
}
