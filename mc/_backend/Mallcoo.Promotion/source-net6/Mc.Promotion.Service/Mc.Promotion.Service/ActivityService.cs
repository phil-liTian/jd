using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel.Activity;
using Mc.Promotion.Service.Interf;
using MongoDB.Driver;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SpActivity = Mc.Mall.Entity.Promotion;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;
using RabbitMQ.Client.Impl;
using Mc.Mall.Repository;
using Mc.Promotion.Service.ContractModel.Activity.Param;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 活动服务层
    /// </summary>
    public class ActivityService
    {
        #region 仓储
        /// <summary>
        /// 活动仓储
        /// </summary>
        private readonly ActivityRepo activityRepo;
        /// <summary>
        /// 商场仓储
        /// </summary>
        private readonly MallRepo mallRepo;
        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly PromotionOrderRepo orderRepo;
        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly PromotionSessionRepo promotionSessionRepo;
        /// <summary>
        /// 报名记录
        /// </summary>
        private readonly PromotionSignRepo promotionSignRepo;
        /// <summary>
        /// 退款任务
        /// </summary>
        private readonly ActivityRefundTaskRepo refundTaskRepo;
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
        /// <summary>
        /// 
        /// </summary>
        private readonly PromotionSessionRedisRepo proSessionRepo_Redis;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityService(ActivityRepo activityRepo, PromotionOrderRepo orderRepo, PromotionSessionRepo promotionSessionRepo,
            MallRepo mallRepo, PromotionSignRepo promotionSignRepo, ActivityRefundTaskRepo refundTaskRepo, PromotionOrderLogRepo orderLogRepo,
            PromotionRefundOrderRepo refundOrderRepo, PromotionRefundOrderLogRepo refundOrderLogRepo, PromotionSessionRedisRepo proSessionRepo_Redis)
        {
            this.activityRepo = activityRepo;
            this.orderRepo = orderRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.mallRepo = mallRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.refundTaskRepo = refundTaskRepo;
            this.orderLogRepo = orderLogRepo;
            this.refundOrderRepo = refundOrderRepo;
            this.refundOrderLogRepo = refundOrderLogRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
        }
        #endregion

        /// <summary>
        /// 根据活动ID列表或集团ID查找活动
        /// </summary>
        /// <param name="activiIDList">活动ID列表</param>
        /// <param name="groupMallID">集团ID</param>
        /// <returns></returns>
        public async Task<ActivityBatchResponse> GetActivityListByIDList(List<long> activiIDList, long? groupMallID)
        {
            if (activiIDList == null || activiIDList.Count == 0)
            {
                //不传参你查什么
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            if (activiIDList.Count > 100)
            {
                //太多了查不了
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = "请求ID不能超过一百"
                };
            }
            var mallIDList = new List<long>();
            if (groupMallID != null)
            {
                //查集团下的所有商场
                mallIDList = await mallRepo.GetMallIDByGroupID(groupMallID.Value);
            }
            var activityList = await activityRepo.GetActivityListByIDList(activiIDList, mallIDList);

            if (activityList.Count == 0)
            {
                return new ActivityBatchResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }
            var data = new List<ActivityModel>();
            foreach (var activity in activityList)
            {
                data.Add(Util.ModelConverter.ConvertObject<Mall.Entity.Promotion, ActivityModel>(activity));
            }
            return new ActivityBatchResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };
        }

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderByOrderNoResponse> GetOrderByOrderNo(string orderNo)
        {
            var order = await orderRepo.GetOrderByOrderNo(orderNo);
            var data = Util.ModelConverter.ConvertObject<Mall.Entity.PromotionOrder, PromotionOrderModel>(order);
            if (data == null)
            {
                return new GetOrderByOrderNoResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }  
            return new GetOrderByOrderNoResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };
        }

        public async Task<GetOrderDetailResponse> GetOrderDetail(long orderID,long userID,bool isSearchSignInfo = false)
        {
            var order = await orderRepo.GetAsync(id: orderID,readPreference: ReadPreference.PrimaryPreferred);
            var data = Util.ModelConverter.ConvertObject<Mall.Entity.PromotionOrder, PromotionOrderModel>(order);
            if (data == null)
            {
                return new GetOrderDetailResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc(),
                };
            }
            if(order.UserID != userID)
            {
                return new GetOrderDetailResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = "用户不匹配",
                };
            }
            var signItems = new List<SignItemModel>();
            var signSessions = new List<SignSessionItemModel>();
            if (isSearchSignInfo)
            {
                signItems = await GetSignItemModels(order);
                signSessions = await GetSignSessionItems(order);
            }
            data.SignItems = signItems;
            data.SignSessionItems = signSessions;

            return new GetOrderDetailResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = data
            };
        }

        #region 获取报名信息 -- 填写的报名字段数据
        #region 填写的报名字段数据
        private async Task<List<SignItemModel>> GetSignItemModels(PromotionOrder order)
        {
            var signItems = new List<SignItemModel>();
            if (order.IsParentOrder == 1)
            {
                if (order.SignIDList != null && order.SignIDList.Count > 0)
                {
                    var signList = await promotionSignRepo.GetSignsByIds(order.SignIDList);
                    if (signList != null && signList.Count > 0)
                    {
                        // 不过一次报名多少个场次 报名填写的字段是一样的
                        var defaultSign = signList.FirstOrDefault();
                        if (defaultSign.PSingleFieldValueList != null && defaultSign.PSingleFieldValueList.Count > 0)
                        {
                            foreach (var item in defaultSign.PSingleFieldValueList)
                            {
                                signItems.Add(new SignItemModel()
                                {
                                    Question = item.Desc,
                                    Answer = item.Value
                                });
                            }
                        }
                    }
                }
            }
            else
            {
                var signEn = await promotionSignRepo.GetSignDetail(signID: order.SignID);
                if (signEn != null && signEn.ID > 0)
                {
                    if (signEn.PSingleFieldValueList != null && signEn.PSingleFieldValueList.Count > 0)
                    {
                        foreach (var item in signEn.PSingleFieldValueList)
                        {
                            signItems.Add(new SignItemModel()
                            {
                                Question = item.Desc,
                                Answer = item.Value
                            });
                        }
                    }
                }
            }
            return signItems;
        }
        #endregion

        #region 获取报名的场次信息
        private async Task<List<SignSessionItemModel>> GetSignSessionItems(PromotionOrder order)
        {
            var sessionItems = new List<SignSessionItemModel>();
            if(order.IsParentOrder == 1)
            {
                if(order.SignSessions != null && order.SignSessions.Count > 0)
                {
                    var sessions = await promotionSessionRepo.GetSessionDetails(order.SignSessions.Select(o=>o.SessionID).ToList());
                    if(sessions != null && sessions.Count > 0)
                    {
                        foreach(var item in sessions)
                        {
                            sessionItems.Add(new SignSessionItemModel()
                            {
                                SessionID = item.ID,
                                SessionStartTime = item.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                SessionEndTime = item.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                EnterSessionStartTime = item.EnterStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                EnterSessionEndTime = item.EnterEndTime.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                    }
                }
            }
            else
            {
                if(order.SessionID > 0)
                {
                    var sessionEn = await promotionSessionRepo.GetSessionDetail(sessionID: order.SessionID);
                    if(sessionEn != null && sessionEn.ID > 0)
                    {
                        sessionItems.Add(new SignSessionItemModel()
                        {
                            SessionID = order.SessionID,
                            SessionStartTime = sessionEn.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            SessionEndTime = sessionEn.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            EnterSessionStartTime = sessionEn.EnterStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            EnterSessionEndTime = sessionEn.EnterEndTime.ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    }
                }
            }

            return sessionItems;
        }
        #endregion

        #endregion

        #region 根据ID查询活动-优惠
        public async Task<InformationResponse> GetInformation(InformationRequest request)
        {
            var result = new InformationResponse();
            var modelList = new List<InformationModel>();
            if (request.MallID < 1 || request.PromotionIDList == null || request.PromotionIDList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var entityList = await activityRepo.GetByIDList(mallID: request.MallID, idList: request.PromotionIDList);
            if (entityList == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "获取商场活动异常";
                return result;
            }
            List<PromotionSession> sessionList = new List<PromotionSession>();
            var findActivityList = entityList.FindAll(x => x.UsedForType == PromotionUsedForType.Activity);
            if (findActivityList != null && findActivityList.Count > 0)
            {
                var activityIdList = findActivityList.Select(o => o.ID).ToList();
                sessionList = await promotionSessionRepo.GetIFSSessionList(mallID: request.MallID, activityIdList: activityIdList);

            }
            InformationModel model;
            foreach (var item in entityList)
            {
                model = new InformationModel();
                model.ID = item.ID;
                model.Name = item.Name;
                model.UsedForType = item.UsedForType;
                model.IsNeedSign = item.IsNeedSign;
                model.Photo = string.IsNullOrEmpty(item.PhotoForList) ? item.Photo : item.PhotoForList;
                model.PayAmount = Math.Round(item.PayAmount, 2);
                model.DeductionBonus = Math.Round(item.DeductionBonus, 2);
                if (item.UsedForType == PromotionUsedForType.Activity && item.IsNeedSign)
                {
                    var itemSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                    if (itemSessionList != null && itemSessionList.Count > 0)
                    {
                        model.TotalCount = itemSessionList.Sum(o => o.TotalCount);
                        var surplusQuota = itemSessionList.Sum(o => o.RemainCount);
                        model.JoinCount = model.TotalCount - surplusQuota;
                        var effectSessionList = itemSessionList.FindAll(o => o.EnterEndTime > DateTime.Now);
                        if (effectSessionList != null && effectSessionList.Count > 0)
                        {
                            model.EffectCount = effectSessionList.Sum(o => o.RemainCount);
                        }
                    }
                }
                modelList.Add(model);
            }

            result.Data = modelList;
            return result;
        }
        #endregion

        #region 申请退单
        /// <summary>
        /// 申请退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RefundOrderResponose> RefundOrder(RefundOrderRequest request)
        {
            var orderEn = await orderRepo.GetAsync(request.OrderID);
            var orderResult = DeclareOrder(orderEn, request);
            if(orderResult.Code != 1)
            {
                return orderResult;
            }
            var promotionEn = await activityRepo.GetAsync(orderEn.PromotionID);
            var sessionEn = await promotionSessionRepo.GetAsync(orderEn.SessionID);
            var signEn = await promotionSignRepo.GetAsync(orderEn.SignID);
            var result = DeclareSignSession(promotionEn, sessionEn,signEn);
            if (result.Code != 1)
            {
                return result;
            }
            #region 查询券是否正常状态
            // 申请退款时调用
            var couponStatusRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
            {
                MallID = request.MallID,
                CouponID = signEn.CouponID
            };
            var couponStatusResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(couponStatusRequest);
            if (couponStatusResult.Code != Coupon.API.ClientCode.APIClientCode.Success || couponStatusResult.Data == null)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = couponStatusResult.Message;
                return result;
            }
            if (couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Normal && couponStatusResult.Data.UseState != CouponCenter.Enum.UseCouponState.Expire)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = "当前券为非未使用状态,无法申请退款";
                return result;
            }
            #endregion

            #region 所有判断通过后 券操作
            var freezeRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.FreezeAndThawParam()
            {
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                ChangePeopleID = 1,
                ChangePeople = "定制内部调用",
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin,
                CouponID = signEn.CouponID,
                IsFreeze = true,
                MallID = request.MallID,
                UserID = request.UserID
            }; 
            // 冻结券
            var freezeResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw(freezeRequest);
            if (freezeResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = freezeResult.Message;
                return result;
            }

            #endregion

            #region 退单记录、退单日志
            var refundTaskNo = IdBuilder.CreateRefundTaskNo(request.UserID);
            var refundOrderNo = IdBuilder.CreateRefundOrderId(request.UserID);
            var refundOrder = new PromotionRefundOrder()
            {
                MallID = promotionEn.MallID,
                OrderID = orderEn.ID,
                OrderNo = orderEn.OrderNo,
                RefundOrderNo = refundOrderNo,
                IsRefundStock = false,
                PayCenterRefundOrderID = "",
                PromotionID = promotionEn.ID,
                PromotionName = promotionEn.Name,
                SessionID = orderEn.SessionID,
                UserID = orderEn.UserID,
                UserName = orderEn.UserName,
                Mobile = orderEn.Mobile,
                Bonus = orderEn.Bonus,
                Amount = orderEn.IsUseDiscount ? orderEn.ActualPayAmount : orderEn.Amount,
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
                RefundOrderNo = refundOrderNo,
                PayCenterRefundOrderID = "",
                PromotionID = promotionEn.ID,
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
                PromotionName = promotionEn.Name,
                SessionID = orderEn.SessionID,
                UserID = request.UserID
            };
            #endregion

            #region 需要审核
            if (promotionEn.IsRefundAudit)
            {
                #region 把订单退款状态改为待审核
                var orderRefundStatusEn = await orderRepo.ModifyRefundAuditStatus(orderId: orderEn.ID);
                if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                {
                    result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                    result.Message = "退款正在进行中，无法再次申请退款";
                    return result;
                }
                #endregion
                orderLog.OperateDesc = "被动操作--> 定制申请退款--待审核";
                refundOrder.RefundOrderStatus = Mc.Mall.Enum.PromotionRefundOrderStatus.RefundAudit;
                refundOrder.Reason = "定制申请退款";
                refundOrderLog.OperateDesc = "被动操作-->定制申请退款--待审核";
                refundOrder.AutoRefundTime = (orderEn.Version > 1 && orderEn.IsAutoPassAudit) ? orderEn.AutoAuditEndTime : null;
            }
            #endregion

            #region 不需要审核
            else
            {
                #region 把订单退款状态改为退款中
                var orderRefundStatusEn = await orderRepo.ModifyRefundStatus(orderId: orderEn.ID, refundTaskNo: refundTaskNo);
                if (orderRefundStatusEn == null || orderRefundStatusEn.ID < 1)
                {
                    result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                    result.Message = "退款正在进行中，无法再次申请退款";
                    return result;
                }
                #endregion
                orderLog.OperateDesc = "被动操作-->定制申请退款";
                refundOrder.RefundOrderStatus = Mc.Mall.Enum.PromotionRefundOrderStatus.RefundAuditing;
                refundOrder.Reason = "定制申请退款";
                refundOrderLog.OperateDesc = "被动操作-->定制申请退款";

                #region 增加退款任务
                var refundTask = new ActivityRefundTask()
                {
                    TaskNo = IdBuilder.CreateInitiativeRefundOrderId(request.UserID),
                    OrderID = orderEn.ID,
                    PromotionID = orderEn.PromotionID,
                    SessionID = orderEn.SessionID,
                    SignID = orderEn.SignID,
                    UserID = orderEn.UserID,
                    IsExpire = false,
                    RefundTaskNo = refundTaskNo,
                    TryCount = 3,
                    RetryOverCount = 3,
                    Status = Mc.Mall.Enum.PromotionTaskStatus.Queue,
                    IsEmpower = orderEn.IsEmpower
                };
                if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.AllBonus)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退积分|退库存";
                }
                else if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.AllMoney)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱|退库存";
                }
                else if (orderEn.PayType == Mc.Mall.Enum.PromotionPayType.Mixed)
                {
                    refundTask.ActionType = ActionType.RefundCoupon | ActionType.RefundAmount | ActionType.RefundBonus | ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退券|退钱|退积分|退库存";
                }
                else if (orderEn.PayType == PromotionPayType.Free)
                {
                    refundTask.ActionType = ActionType.RefundStock;
                    refundTask.ActionTypeDesc = "退库存";
                }
                refundTask.IsRefundStock = orderEn.IsRefundStock;
                await refundTaskRepo.InsertAsync(refundTask);
                #endregion
            }
            #endregion

            #region 增加订单日志
            await orderLogRepo.InsertAsync(orderLog);
            #endregion

            #region 增加退单、以及退单日志
            var refundEn = await refundOrderRepo.ModifyRefundOrder(entity: refundOrder);
            if (refundEn != null && refundEn.ID > 0)
            {
                refundOrderLog.RefundOrderID = refundEn.ID;
                refundOrderLog.RefundOrderNo = refundEn.RefundOrderNo;
                await refundOrderLogRepo.InsertAsync(refundOrderLog);
            }
            else
            {
                await refundOrderRepo.InsertAsync(refundOrder);
                refundOrderLog.RefundOrderID = refundOrder.ID;
                await refundOrderLogRepo.InsertAsync(refundOrderLog);
            }
            #endregion

            return result;
        }

        #region 私有
        /// <summary>
        /// 判断订单
        /// </summary>
        /// <param name="order">订单</param>
        /// <param name="request">入参</param>
        /// <returns></returns>
        private RefundOrderResponose DeclareOrder(PromotionOrder order, RefundOrderRequest request)
        {
            var result = new RefundOrderResponose();
            if(order == null || order.ID < 1)
            {
                result.Code = 0;
                result.Message = "订单不存在";
                return result;
            }
            if(request.MallID != request.MallID)
            {
                result.Code = 0;
                result.Message = "订单商场如入参不一致";
                return result;
            }
            if (request.UserID != request.UserID)
            {
                result.Code = 0;
                result.Message = "订单用户与入参不一致";
                return result;
            }
            if (!order.IsSupportRefund)
            {
                result.Code = 0;
                result.Message = "订单不支持退款";
                return result;
            }
            if(order.IsParentOrder == 1)
            {
                result.Code = 0;
                result.Message = "主订单不支持退款";
                return result;
            }
            if (order.OrderStatus != PromotionOrderStatus.AuditSuccess || order.SessionID < 1)
            {
                result.Code = Mc.Mall.Code.CodeEnum.NotSupportRefund.GetValue();
                result.Message = "订单未完成，无法申请退款";
                return result;
            }
            if (order.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunding)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = "退款进行中,无需重复退款";
                return result;
            }
            if (order.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.RefundAudit)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = "退款审核中,无需重复退款";
                return result;
            }
            if (order.RefundStatus == Mc.Mall.Enum.PromotionRefundStatus.Refunded)
            {
                result.Code = Mc.Mall.Code.CodeEnum.Toast.GetValue();
                result.Message = "订单已退款,无需重复退款";
                return result;
            }
            return result;
        }

        private RefundOrderResponose DeclareSignSession(SpActivity activity, PromotionSession session,PromotionSign sign)
        {
            var result = new RefundOrderResponose();
            if(activity == null || activity.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动不存在";
                return result;
            }
            if(session  == null || session.ID < 1)
            {
                result.Code = 0;
                result.Message = "场次信息不存在";
                return result;
            }
            if(sign == null  || sign.ID < 1)
            {
                result.Code = 0;
                result.Message = "报名信息不存在";
                return result;
            }
            if(sign.Status != Status.Normal)
            {
                result.Code = 0;
                result.Message = "报名信息不存在";
                return result;
            }
            if (sign.IsConsumed)
            {
                result.Code = 0;
                result.Message = "券已使用无法退款";
                return result;
            }
            if (!activity.IsSupportRefund)
            {
                result.Code = 0;
                result.Message = "活动不支持退款";
                return result;
            }
            if(activity.RefundDateType == 2)
            {
                // 任意时段是 场次结束后15天
                if (session.SessionEndTime.AddDays(15) < DateTime.Now.AddMinutes(5))
                {
                    result.Code = 0;
                    result.Message = "已过退款有效期";
                    return result;
                }
            }else if(activity.RefundDateType == 1)
            {
                if(session.SessionStartTime.AddHours(-activity.CountDownHour) < DateTime.Now.AddMonths(2))
                {
                    result.Code = 0;
                    result.Message = "已过退款有效期";
                    return result;
                }
            }

            return result;
        }
        #endregion

        #endregion

        public async Task<ExecuteRedisResponse> ExecuteRedis()
        {
            var result = new ExecuteRedisResponse();
            var dateTime = DateTime.Now;
            
            // 每次查询50条活动
            var pageSize = 50;
            var totalCount = await activityRepo.GetNormalListCount();
            if(totalCount > 0)
            {
                //先查询场次的Redis库存是否存在，如果不存在则新建
                var sessionDayTs = DateTime.Now.Date.AddDays(1).AddSeconds(-5) - DateTime.Now; //当天有效
                var actId = 0l;
                var page = (totalCount - 1) / pageSize + 1;
                for(var i = 0;i < totalCount; i++)
                {
                    var actList = await activityRepo.GetNormalList(actId: actId, pageSize: pageSize,dateTime);
                    if(actList != null && actList.Count > 0)
                    {
                        actId = actList[actList.Count - 1].ID;
                        var actIdList = actList.Select(o => o.ID).ToList();
                        var sessionList = await promotionSessionRepo.GetSessionListByActIds(actIdList, dateTime);
                        if(sessionList != null && sessionList.Count > 0)
                        {
                            foreach (var sessionEn in sessionList)
                            {
                                var session_Key = string.Format("HD_{0}_{1}", sessionEn.PromotionID, sessionEn.ID);
                                proSessionRepo_Redis.IsKeyExists(key: session_Key, value: sessionEn.RemainCount, ts: sessionDayTs);
                            }
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            result.Message = $"执行时间：{dateTime.ToString("yyyy-MM-dd HH:mm:dd")},有效活动：{totalCount}场";
            return result;
        }

    }
}