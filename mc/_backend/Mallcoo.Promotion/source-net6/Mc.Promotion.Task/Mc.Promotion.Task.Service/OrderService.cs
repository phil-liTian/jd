using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Protocol.Std;
using Mc.Promotion.Code;
using Mc.Promotion.Service.ContractModel;
using Mc.Promotion.TaskCore.Repository;
using MongoDB.Driver;
using NPOI.XWPF.UserModel;
using RabbitMQ.Client.Impl;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActivityItemEntity = Mc.Mall.Entity.Promotion;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 订单通知处理
    /// </summary>
    public class OrderService
    {
        #region 仓储
        private readonly PromotionOrderRepo orderRepo;
        private readonly PromotionRepo promotionRepo;
        private readonly PromotionSessionRepo sessionRepo;
        private readonly PromotionSignRepo promotionSignRepo;
        private readonly ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo;
        private readonly PromotionTaskRepo taskRepo;
        private readonly PromotionOrderLogRepo orderLogRepo;
        private readonly PromotionCategoryRepo ptRepo;
        private readonly ActivitySearchPayRemindService activityRemindService;
        private readonly PromotionRefundOrderRepo refundOrderRepo;
        private readonly PromotionRefundOrderLogRepo refundOrderLogRepo;
        public OrderService(PromotionOrderRepo orderRepo, PromotionRepo promotionRepo, PromotionSessionRepo sessionRepo,
            ActivityExpiredRrefundTaskRepo activityExpiredRrefundTaskRepo, PromotionOrderLogRepo orderLogRepo, PromotionTaskRepo taskRepo,
            PromotionCategoryRepo ptRepo, ActivitySearchPayRemindService activityRemindService, PromotionRefundOrderRepo refundOrderRepo,
            PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionSignRepo promotionSignRepo)
        {
            this.orderRepo = orderRepo;
            this.promotionRepo = promotionRepo;
            this.sessionRepo = sessionRepo;
            this.activityExpiredRrefundTaskRepo = activityExpiredRrefundTaskRepo;
            this.orderLogRepo = orderLogRepo;
            this.taskRepo = taskRepo;
            this.ptRepo = ptRepo;
            this.activityRemindService = activityRemindService;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.promotionSignRepo = promotionSignRepo;
        }
        #endregion

        #region 支付成功
        public async Task<ResponseModel> PayNotify(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify)
        {
            ResponseModel response = new ResponseModel();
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
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已支付完成，无需重复通知";
                return response;
            }
            #region 查询活动信息
            var promotionEn = await promotionRepo.GetAsync(x => x.ID == order.PromotionID && x.MallID == order.MallID);
            if (promotionEn == null)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "活动不存在";
                return response;
            }
            #endregion

            if (order.OrderStatus == PromotionOrderStatus.Payed)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "此订单已通知，无需重复通知";
                return response;
            }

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
                response.Code = CodeEnum.Error.GetValue();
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
            #region 判断是否需要审核
            if (promotionEn.IsAudit)
            {
                //修改审核状态
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == promotionSignEn.ID,
                    PromotionSignRepo.Update.Set(nameof(PromotionSign.AuditStatus), AuditStatus.NotAudit).Set(nameof(PromotionSign.IsInValidate), false));
                //待审核之后再修改报名状态

            }
            else
            {
                #region 成功则发券
                await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == promotionSignEn.ID,
                   PromotionSignRepo.Update.Set(nameof(PromotionSign.IsInValidate), false));
                var coupReq = GetSendCouponParam(order, promotionEn, sessionEn);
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
                        ///增加消息提醒到任务
                        await PushMessTask(promotionEn: promotionEn, order: order, sessionEn: sessionEn);
                        // 增加报名成功到队列
                        PushToQueue(promotionEn:promotionEn,order:order,promotionSignEn:promotionSignEn);
                    }
                    #endregion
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

        #region 多场次形式

        public async Task<ResponseModel> PayOrderCallBackV3(Mc.PayCenter.Protocol.Std.AppPayNotify payNotify, PromotionOrder order, ActivityItemEntity promotionEn)
        {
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

            #region 把订单状态改为已支付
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
                response.Code = CodeEnum.Error.GetValue();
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

                return response;
                #endregion
            }
            else
            {
                #region 不需要审核 直接发券
                //把报名记录里面的是否无效数据改为false                   
                await promotionSignRepo.ModifySignInValidate(mallID: order.MallID, promotionID: order.PromotionID, userID: order.UserID,
                                                                     signIdList: order.SignIDList);
                var coupReq = GetSendCouponV3Param(order:order,promotionEn:promotionEn,sessionList:sessionList,childOrderList:childOrderList);
                #region 发券
                try
                {
                    Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                                   sendResult = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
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

                    await SendCouponV3Success(sendResult: sendResult, childOrderList: childOrderList, sessionList: sessionList, signList: signList, promotionEn: promotionEn, order: order);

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

        #endregion


        #region 私有方法
        #region 获取发券入参
        private Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam GetSendCouponParam(PromotionOrder order, ActivityItemEntity promotionEn,PromotionSession sessionEn)
        {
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

            return coupReq;
        }
        #endregion

        #region 拼接多场次发券入参
        /// <summary>
        /// 拼接多场次发券入参
        /// </summary>
        /// <param name="order"></param>
        /// <param name="promotionEn"></param>
        /// <param name="sessionList"></param>
        /// <param name="childOrderList"></param>
        /// <returns></returns>
        private Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam GetSendCouponV3Param(PromotionOrder order, ActivityItemEntity promotionEn, List<PromotionSession> sessionList,List<PromotionOrder> childOrderList)
        {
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
            return coupReq;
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

        #region 增加提醒
        /// <summary>
        /// 增加提醒到任务
        /// </summary>
        /// <param name="promotionEn"></param>
        /// <param name="order"></param>
        /// <param name="sessionEn"></param>
        /// <returns></returns>
        public async Task PushMessTask(ActivityItemEntity promotionEn, PromotionOrder order,PromotionSession sessionEn)
        {
            if (order.IsEmpower)
            {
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
            }
        }
        #endregion

        #region 增加报名成功入队列
        private void PushToQueue(ActivityItemEntity promotionEn,PromotionOrder order,PromotionSign promotionSignEn)
        {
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

        #region 拆单  
        /// <summary>
        /// 拆单
        /// </summary>
        /// <param name="order">父类订单</param>
        /// <param name="signList">此次报名记录</param>
        /// <returns></returns>
        private async Task<List<PromotionOrder>> SplitTheOrder(PromotionOrder order, List<Mc.Promotion.ActivityEntity.PromotionSign> signList, Mc.Mall.Entity.Promotion activityEntity, List<PromotionSession> sessionList)
        {
            var orderList = new List<PromotionOrder>();
            var num = order.SignSessions.Sum(o => o.Count);
            // 获取父类订单日志列表记录
            var orderLogList = await orderLogRepo.GetOrderLogList(userID: order.UserID, activityID: order.PromotionID, orderNo: order.OrderNo);
            var realName = "";
            var idCard = "";
            var sessionRealNameList = new List<SessionRealNameModel>();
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
                                    sessionRealNameList.Add(new SessionRealNameModel()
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

        #region 发券成功

        private async Task SendCouponV3Success(Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> sendResult,
                                               List<PromotionOrder> childOrderList,List<PromotionSession> sessionList,List<Mc.Promotion.ActivityEntity.PromotionSign> signList, ActivityItemEntity promotionEn,
                                               PromotionOrder order)
        {
            // 需要提醒的场次集合
            var remindModelList = new List<RemindModel>();
            #region 循环发放集合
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

                    }//报名成功 修改报名状态以及券ID
                    await promotionSignRepo.FindOneAndUpdateAsync(x => x.ID == childOrderEn.SignID,
                    PromotionSignRepo.Update.Set(nameof(PromotionSign.CouponID), itemRep.CVIID).Set(nameof(PromotionSign.Status), Status.Normal));
                    #endregion
                    #region 报名成功后推送消息通知（前提是不需要审核）
                    if (!promotionEn.IsAudit)
                    {
                        #region 报名成功需要提醒的场次 -- 每次报名每个场次只提醒一次
                        if (childOrderEn.IsEmpower)
                        {
                            if (remindModelList.Count < 1)
                            {
                                remindModelList.Add(new RemindModel()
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
                                    remindModelList.Add(new RemindModel()
                                    {
                                        SessionID = childOrderEn.SessionID,
                                        EnterStartTime = sessionEn.EnterStartTime,
                                        Count = 1
                                    });
                                }
                            }
                        }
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
                #region 领取失败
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
            #endregion
            #region 发放成功 已授权 增加提醒
            if (order.IsEmpower && !string.IsNullOrEmpty(order.AuthApplyID) && remindModelList.Count > 0)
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

        }

        #endregion

        #endregion
    }
}
