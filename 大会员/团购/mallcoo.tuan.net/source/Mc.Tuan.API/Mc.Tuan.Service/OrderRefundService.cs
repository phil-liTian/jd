using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Refund;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Share;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using Raven.Rpc.IContractModel;
using System.Collections;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(IOrderRefundService))]
    [DependencyIoc(typeof(IRefundFlowService))]
    public class OrderRefundService : IOrderRefundService, IRefundFlowService
    {

        IOrderRepository _orderRepository = null;
        IOrderItemRepository _orderItemRepository = null;
        IRefundOrderRepository _refundOrderRepository = null;
        IRefundOrderItemRepository _refundOrderItemRepository = null;
        ICommonRepository _commonRepository = null;
        IOrderCommonService _orderCommonService = null;
        readonly ITuanRepository _tuanRep;
        readonly ICouponExpiredRepository _couponExpiredRep;
        readonly IOrderGoodsInfoRepository _goodsRep;
        Log _log = null;
        TaskCenter _taskCenter = null;
        private IDistributedCache distributedCache = null;

        ITuanService _tuanService = null;

        ITuanShareDetailRepository _tuanShareDetailRepository = null;
        ITuanShareOrderRepository _tuanShareOrderRepository = null;
        ITuanRefundMQRecordRepository _tuanRefundMQRecordRepository = null;
        IUserBuyCountRepository _userBuyCountRepository = null;

        private MallService mallService = new MallService();

        public OrderRefundService()
        {
            _log = new Log("OrderRefundService");
            _userBuyCountRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IUserBuyCountRepository>();
            _orderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _orderItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
            _refundOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundOrderRepository>();
            _refundOrderItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IRefundOrderItemRepository>();
            _commonRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICommonRepository>();
            _orderCommonService = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>();
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _couponExpiredRep = GlobalAppContext.ServiceProvider.GetRequiredService<ICouponExpiredRepository>();
            _goodsRep = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _taskCenter.OnTaskRun(TaskConstant.UnFreezeCouponTaskKey, OnUnFreezeCouponTask);
            _taskCenter.OnTaskRun(TaskConstant.FreezeCouponTaskKey, OnFreezeCouponTask);
            _taskCenter.OnTaskRun(TaskConstant.SystemRefundTaskKey, OnSystemRefundTask);
            _taskCenter.OnTaskRun(TaskConstant.CouponExpiredRefundTaskKey, OnCouponExpiredRefundTask);

            _taskCenter.OnTaskRun(TaskConstant.RefundFreezeCouponTaskKey, OnRefundFreezeCouponTask);

            _taskCenter.OnTaskRun(TaskConstant.ReturnScoreTaskKey, OnReturnScoreTask);
            //订单发券状态查询任务
            _taskCenter.OnTaskRun(TaskConstant.OrderSendCouponStatusTaskKey, OnOrderSendCouponStatusTask);

            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
            //分账明细券使用状态查询任务
            _taskCenter.OnTaskRun(TaskConstant.OrderShareDetailCouponStatusTaskKey, OnShareDetailCouponStatusTask);

            //分账退款处理任务
            _taskCenter.OnTaskRun(TaskConstant.OrderShareRefundHandleTaskKey, OnOrderShareRefundHandleTask);


            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();

            _tuanShareOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareOrderRepository>();
            _tuanRefundMQRecordRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRefundMQRecordRepository>();
        }

        public async Task<ResponseModel<RefundOrder, int>> ApplyRefundOrderItemAsync(long mallId, long userId, string orderId, int refundNum, string refundReason, OrderRefundStatus status = OrderRefundStatus.RefundApplying)
        {
            var selectedRefundOrderItemList = new List<OrderItem>();
            try
            {
                #region 参数校验
                if (mallId <= 0)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.MallIdEmpty);
                if (userId <= 0)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.UserIdEmpty);
                if (string.IsNullOrEmpty(orderId))
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderIdEmpty);
                //if (string.IsNullOrEmpty(orderItemId))
                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemIdEmpty);
                //退款数量大于0
                if (refundNum <= 0)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundNumLargerZero);
                if (string.IsNullOrWhiteSpace(refundReason))
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonEmpty);
                if (refundReason.Length > 200)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonTooLong, 200);
                #endregion
                #region 订单校验
                Order order = await _orderRepository.GetOrderAsync(orderId);
                if (order == null)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderNotFound);
                var orderItems = await _orderCommonService.GetOrderItems(orderId);
                if (orderItems == null || orderItems.Count == 0)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemNotFound);
                if (order.OrderStatus != OrderStatus.Payed)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderNotPayed);
                if (order.UserId != userId)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.UserIdError);
                if (order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundAvailableTimeExpire);
                var malEn = mallService.getMallEn(order.MallId);
                if (!(malEn != null && malEn.MallID == order.MallId))
                {
                    //return ResponseBuilder.Create<RefundOrder>(APIResponseCode.MallIdEmpty);
                    var result = new ResponseModel<RefundOrder, int>();
                    result.Code = 1406;// APIResponseCode.MallIdEmpty;
                    result.Message = "查询商场不存在";
                    return result;
                }
                #endregion
                //#region 订单详情校验
                //OrderItem orderItem = await _orderItemRepository.GetOrderItemAsync(orderItemId);
                //if (orderItem == null)
                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemNotFound);
                //if (orderItem.OrderStatus != OrderStatus.Deliveried && orderItem.OrderStatus != OrderStatus.DeliveryFailed)
                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemNotDeliveried);
                //if (orderItem.RefundStatus == OrderRefundStatus.Refunded)
                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemRefunded);
                //if (orderItem.RefundStatus == OrderRefundStatus.Auditing || orderItem.RefundStatus == OrderRefundStatus.WaitRefund || orderItem.RefundStatus == OrderRefundStatus.AuditSuccess || orderItem.RefundStatus == OrderRefundStatus.ManualRefund)
                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemRefunding);
                //#endregion

                //分页获取所有订单项对应的券数据
                const int pageSize = 10;
                //获取团购商品
                var orderItemIds = orderItems.Select(o => o.ID).ToList();
                var orderGoodsList = await _orderCommonService.GetOrderGoodsInfosByOrderItemIdsAsync(orderItemIds);
                if (orderGoodsList == null || orderGoodsList.Count <= 0)
                {
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.NoGoodsInfos);
                }
                var total = orderItemIds.Count;
                var curPage = 1;
                var totalPage = 0;
                if (total % pageSize == 0)
                {
                    totalPage = total / pageSize;
                }
                else
                {
                    totalPage = (total / pageSize) + 1;
                }

                var allCoupons = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();

                while (curPage <= totalPage)
                {
                    var coupons = await CouponService.GetCouponsByOrderIds(order.MallId, userId, orderItemIds.Skip(pageSize * (curPage - 1)).Take(pageSize));
                    if (coupons != null && coupons.Count > 0)
                    {
                        foreach (var couponItem in coupons)
                        {
                            allCoupons.Add(couponItem.Key, couponItem.Value);
                        }
                    }
                    curPage++;
                }



                //先获取所有可退的订单项
                var canSelectedRefundOrderItemList = new List<OrderItem>();
                foreach (var item in orderItems)
                {
                    if (!allCoupons.ContainsKey(item.ID)) continue;
                    //找到订单项下边的所有券列表
                    var couponList = allCoupons[item.ID];
                    if (couponList == null || couponList.Count <= 0) continue;
                    var isRefund = false || (item.RefundStatus == OrderRefundStatus.Auditing ||
                                             item.RefundStatus == OrderRefundStatus.Refunded ||
                                             item.RefundStatus == OrderRefundStatus.AuditSuccess ||
                                             item.RefundStatus == OrderRefundStatus.WaitRefund ||
                                             item.RefundStatus == OrderRefundStatus.ManualRefund ||
                                             item.RefundStatus == OrderRefundStatus.RefundApplying);
                    var isAllNormal = couponList.All(x => (x.UseState == UseCouponState.Normal || x.UseState == UseCouponState.Expire) && x.State == CouponCenter.Enum.State.Normal);

                    var orderItemGoods = orderGoodsList.Where(p => p.OrderItemId == item.ID).ToList();
                    if (!isRefund && isAllNormal && orderItemGoods != null && orderItemGoods.Count > 0 && couponList.Count == orderItemGoods.Count)
                    {
                        canSelectedRefundOrderItemList.Add(item);
                    }
                }

                //获取指定个数的订单项进行退款
                if (canSelectedRefundOrderItemList.Count < refundNum)
                {
                    //可退款数量不足
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundNumNotEnough);
                }
                else
                {
                    selectedRefundOrderItemList = canSelectedRefundOrderItemList.Skip(0).Take(refundNum).ToList();
                }

                #region 冻结卡券

                //try
                //{
                //    foreach (var orderItem in selectedRefundOrderItemList)//todo 需要提供一个批量冻结券的接口
                //    {
                //        var freezeSuccess = await FreezeCouponAsync(true, mallId, order.UserId, orderItem.ID, order.NickName);
                //        if (!freezeSuccess)
                //            return ResponseBuilder.Create<RefundOrder>(APIResponseCode.FreezeCouponFailed);
                //    }

                //}
                //catch (Exception ex)
                //{
                //    foreach (var orderItem in selectedRefundOrderItemList) //todo 需要提供一个批量冻结券的接口
                //    {
                //        OrderItemLog log = new OrderItemLog();
                //        log.OrderId = orderItem.OrderId;
                //        log.OrderItemId = orderItem.ID;
                //        log.OldCouponStatus = orderItem.CouponStatus;
                //        log.NewCouponStatus = CouponStatus.Unknow;
                //        log.Version = orderItem.Version + 1;
                //        string msg = string.Format("冻结卡券异常，{0}", ex.Message);
                //        if (msg.Length > 256)
                //            msg = msg.Substring(0, 256);
                //        log.Content = msg;
                //        orderItem.CouponStatus = CouponStatus.Unknow;
                //        if (!UpdateOrderItem(orderItem, log))
                //        {
                //            _log.Error("更新订单详情卡券状态失败，orderId:{0}, orderItemId:{1}, userId:{2}, 冻结卡券异常, {3}", orderId, orderItem.ID, userId, ex);
                //        }
                //        else
                //        {
                //            await AddFreezeCouponTaskAsync(false, mallId, userId, orderItem.ID);
                //        }
                //    }

                //    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.FreezeCouponFailed);
                //}
                #endregion
                #region 创建退款单
                //RefundOrder refundOrder = new RefundOrder();
                //refundOrder.RefundType = OrderRefundType.User;
                //refundOrder.ApplyTime = DateTime.Now;
                //refundOrder.Cash = orderItem.ItemCash;
                //refundOrder.Score = orderItem.ItemScore;
                //refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
                //refundOrder.RefundStatus = status;
                //refundOrder.RefundReason = refundReason;
                //refundOrder.PopulateOrderInfo(order);
                //string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);

                //RefundOrderItem refundOrderItem = new RefundOrderItem();
                //refundOrderItem.OrderItemId = orderItem.ID;
                //refundOrderItem.RefundOrderId = refundOrderId;

                //OrderItemLog orderItemLog = new OrderItemLog();
                //orderItemLog.OrderId = order.ID;
                //orderItemLog.OrderItemId = orderItem.ID;
                //orderItemLog.OldRefundOrderId = orderItem.RefundOrderId;
                //orderItemLog.NewRefundOrderId = refundOrderId;
                //orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                //orderItemLog.NewRefundStatus = status;
                //orderItemLog.Version = orderItem.Version + 1;

                //orderItem.RefundOrderId = refundOrderId;
                //orderItem.RefundStatus = status;
                //#endregion
                //#region 写入数据库
                //bool insertSuccess = InsertRefundOrder(refundOrder, refundOrderItem, orderItem, orderItemLog);
                var firstOrderItem = selectedRefundOrderItemList.First();
                var refundOrder = new RefundOrder
                {
                    RefundType = OrderRefundType.User,
                    ApplyTime = DateTime.Now,
                    Cash = selectedRefundOrderItemList.Select(it => it.ItemCash).Sum(),
                    RefundTarget = OrderRefundTarget.PayChannel,
                    RefundStatus = status,
                    RefundReason = refundReason
                };
                //计算退还积分
                var waitReturnScore = order.UsedScore > 0 ? selectedRefundOrderItemList.Select(it => it.ItemScore).Sum() : 0;
                if (waitReturnScore > 0)
                {
                    refundOrder.Score = waitReturnScore;
                    refundOrder.ScoreRefundStatus = OrderResourceStatus.WaitReturn;
                }
                refundOrder.PopulateOrderInfo(order);

                if (refundOrder.Cash > 0)
                {
                    refundOrder.RefundFlow = order.PayOrderCreated ? OrderRefundFlow.PayCenter : OrderRefundFlow.TuanManual;
                }
                else
                {
                    refundOrder.RefundFlow = OrderRefundFlow.FullScore;
                }

                var refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);

                var refundOrderItemList = new List<RefundOrderItem>();
                var orderItemLogList = new List<OrderItemLog>();
                var updateOrderItemList = new List<OrderItem>();
                foreach (var orderItemID in selectedRefundOrderItemList.Select(x => x.ID))
                {
                    var refundOrderItem = new RefundOrderItem
                    {
                        OrderItemId = orderItemID,
                        RefundOrderId = refundOrderId,
                        MallId = mallId,
                    };
                    refundOrderItemList.Add(refundOrderItem);

                    var updateOrderItem = selectedRefundOrderItemList.FirstOrDefault(x => x.ID == orderItemID);
                    if (updateOrderItem == null) continue;
                    var orderItemLog = new OrderItemLog
                    {
                        OrderId = order.ID,
                        OrderItemId = orderItemID,
                        OldRefundOrderId = updateOrderItem.RefundOrderId,
                        NewRefundOrderId = refundOrderId,
                        OldRefundStatus = updateOrderItem.RefundStatus,
                        NewRefundStatus = status,
                        Version = updateOrderItem.Version + 1
                    };

                    if (updateOrderItem.ItemScore > 0)
                    {
                        orderItemLog.OldScoreStatus = updateOrderItem.ScoreStatus;
                        orderItemLog.NewScoreStatus = OrderResourceStatus.WaitReturn;
                        updateOrderItem.ScoreStatus = OrderResourceStatus.WaitReturn;
                    }
                    orderItemLogList.Add(orderItemLog);
                    updateOrderItem.RefundOrderId = refundOrderId;
                    updateOrderItem.RefundStatus = status;
                    //把卡券状态改为未知
                    updateOrderItem.CouponStatus = CouponStatus.Unknow;
                    updateOrderItemList.Add(updateOrderItem);
                }
                #endregion
                var insertSuccess = InsertRefundOrder(refundOrder, refundOrderItemList, updateOrderItemList, orderItemLogList);
                if (insertSuccess)
                {
                    #region 添加冻结卡券Task

                    try
                    {
                        await AddRefundFreezeCouponTask(mallId, userId, orderId, refundNum, refundReason, refundOrderId);
                    }
                    catch (Exception ex)
                    {

                        return ResponseBuilder.Create<RefundOrder>(APIResponseCode.FreezeCouponFailed);
                    }
                    #endregion
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
                }
                else
                {
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError);
                }
            }
            catch (Exception ex)
            {
                _log.Error(
                    "CreateRefundOrderAsync exception, mallId:{0}, userId:{1}, orderId:{2}, orderItemId:{3}, refundReason:{4} {5}",
                    mallId, userId, orderId, string.Join(",", selectedRefundOrderItemList.Select(x => x.ID).ToArray()),
                    refundReason, ex);
                throw;
            }
        }

        public async Task<RefundOrder> GetRefundOrderAsync(string id)
        {
            return await _refundOrderRepository.GetRefundOrderAsync(id);
        }

        public RefundOrder GetRefundOrder(string id)
        {
            return _refundOrderRepository.GetRefundOrder(id);
        }

        public List<RefundOrderItem> GetRefundOrderItemListByRefundOrderId(string refundOrderId)
        {
            return _refundOrderItemRepository.GetRefundOrderItemListByRefundOrderId(refundOrderId);
        }


        /// <summary>
        /// 申请内部系统退款订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundReason"></param>
        /// <returns></returns>
        public ResponseModel<RefundOrder, int> ApplySystemRefundOrder(Order order, string refundReason, int? payChannel)
        {
            #region 参数校验
            if (string.IsNullOrEmpty(refundReason))
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonEmpty);
            if (refundReason.Length > 256)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonTooLong);
            #endregion
            #region 订单校验
            if (order == null)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderNotFound);
            if ((order.SystemRefundStatus == OrderRefundStatus.Auditing || order.SystemRefundStatus == OrderRefundStatus.Refunded || order.SystemRefundStatus == OrderRefundStatus.WaitRefund || order.SystemRefundStatus == OrderRefundStatus.AuditSuccess) && !string.IsNullOrEmpty(order.SystemRefundOrderId))
            {
                var data = GetRefundOrder(order.SystemRefundOrderId);
                if (data.RefundFlow == OrderRefundFlow.PayCenter)
                    return CreatePayCenterRefundOrder(data);
                else
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, data);
            }
            if (order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundAvailableTimeExpire);
            #endregion
            #region 订单详情校验
            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemNotFound);

            #endregion
            #region 创建退款单
            if (payChannel != null && order.PayChannel == (int)PayType.NoSelect)
                order.PayChannel = payChannel.Value;
            RefundOrder refundOrder = new RefundOrder();
            refundOrder.RefundType = OrderRefundType.System;
            refundOrder.ApplyTime = DateTime.Now;
            refundOrder.Cash = order.PayCash;
            refundOrder.PopulateOrderInfo(order);
            //判断退款流程
            if (refundOrder.Cash > 0)
            {
                refundOrder.RefundFlow = order.PayOrderCreated ? OrderRefundFlow.PayCenter : OrderRefundFlow.TuanManual;
            }
            else
            {
                refundOrder.RefundFlow = OrderRefundFlow.FullScore;
            }

            OrderRefundStatus refundStatus = OrderRefundStatus.Auditing;

            if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
            {
                refundStatus = OrderRefundStatus.AuditSuccess;
            }
            else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
            {
                refundStatus = OrderRefundStatus.Refunded;
            }

            refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
            refundOrder.RefundStatus = refundStatus;
            refundOrder.RefundReason = refundReason;
            if (refundStatus == OrderRefundStatus.AuditSuccess)
            {
                refundOrder.AuditTime = DateTime.Now;
            }
            //计算退积分
            if (order.UsedScore > 0 && order.ScoreStatus == OrderResourceStatus.Consumed)
            {
                refundOrder.Score = order.UsedScore;
                //退积分状态
                refundOrder.ScoreRefundStatus = OrderResourceStatus.Returning;
            }
            else
            {
                refundOrder.Score = 0;
                //退积分状态
                refundOrder.ScoreRefundStatus = OrderResourceStatus.None;
            }
            string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);
            List<RefundOrderItem> refundItemList = new List<RefundOrderItem>();
            List<OrderItemLog> logs = new List<OrderItemLog>();
            foreach (var orderItem in orderItems)
            {
                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.OrderItemId = orderItem.ID;
                refundOrderItem.RefundOrderId = refundOrderId;
                refundOrderItem.MallId = order.MallId;
                refundItemList.Add(refundOrderItem);

                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldRefundOrderId = orderItem.RefundOrderId;
                orderItemLog.NewRefundOrderId = refundOrderId;
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                orderItemLog.NewRefundStatus = refundStatus;
                logs.Add(orderItemLog);

                orderItem.RefundOrderId = refundOrderId;
                orderItem.RefundStatus = refundStatus;
            }
            OrderItemLog orderLog = new OrderItemLog(order);
            orderLog.OldRefundStatus = order.SystemRefundStatus;
            orderLog.NewRefundStatus = refundStatus;
            orderLog.OldRefundOrderId = order.SystemRefundOrderId;
            orderLog.NewRefundOrderId = refundOrderId;
            if (order.CashPayStatus != MoneyPayStatus.Payed)
            {
                orderLog.OldCashPayStatus = order.CashPayStatus;
                orderLog.NewCashPayStatus = MoneyPayStatus.Payed;
            }
            logs.Add(orderLog);

            order.SystemRefundStatus = refundStatus;
            order.SystemRefundOrderId = refundOrderId;
            order.CashPayStatus = MoneyPayStatus.Payed;
            if (order.TuanType == TuanType.Group && order.GroupId > 0 && order.OrderStatus == OrderStatus.Payed)
            {
                order.GroupStatus = GroupStatus.SpellFailed;
            }
            #endregion
            #region 写入数据库
            bool insertSuccess = InsertSystemRefundOrder(refundOrder, order, refundItemList, orderItems, logs);
            if (insertSuccess)
            {
                if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                {
                    //退积分任务
                    if (refundOrder.Score > 0)
                    {
                        AddReturnScoreTask(refundOrderId);
                    }
                    return CreatePayCenterRefundOrder(refundOrder);
                }

                else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                {
                    //退积分任务
                    if (refundOrder.Score > 0)
                    {
                        AddReturnScoreTask(refundOrderId);
                    }
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
                }
                else
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            }
            return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError);
            #endregion
        }

        public async Task<ResponseModel<RefundOrder, int>> SyncPayCenterRefundOrderAsync(Order order, string refundReason, int payChannel, string refundNumber)
        {
            #region 参数校验
            if (string.IsNullOrEmpty(refundReason))
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonEmpty);
            if (refundReason.Length > 256)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundReasonTooLong);
            if (string.IsNullOrEmpty(refundNumber))
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundNumberEmpty);
            if (refundNumber.Length > 64)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundNumberTooLong);
            #endregion
            #region 订单校验
            if (order == null)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderNotFound);
            var malEn = mallService.getMallEn(order.MallId);
            if (!(malEn != null && malEn.MallID == order.MallId))
            {
                var result = new ResponseModel<RefundOrder, int>();
                result.Code = 8888;
                result.Message = "查询商场不存在";
                return result;
            }
            if ((order.SystemRefundStatus == OrderRefundStatus.Auditing || order.SystemRefundStatus == OrderRefundStatus.Refunded || order.SystemRefundStatus == OrderRefundStatus.WaitRefund || order.SystemRefundStatus == OrderRefundStatus.AuditSuccess) && !string.IsNullOrEmpty(order.SystemRefundOrderId))
            {
                var data = await GetRefundOrderAsync(order.SystemRefundOrderId);
                if (data.RefundFlow == OrderRefundFlow.PayCenter)
                    return await CreatePayCenterRefundOrderAsync(data);
                else
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, data);
            }
            if (order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.RefundAvailableTimeExpire);
            #endregion
            #region 订单详情校验
            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.OrderItemNotFound);
            #endregion
            #region 创建退款单
            if (order.PayChannel == (int)PayType.NoSelect)
                order.PayChannel = payChannel;
            RefundOrder refundOrder = new RefundOrder();
            refundOrder.RefundType = OrderRefundType.System;
            refundOrder.ApplyTime = DateTime.Now;
            refundOrder.Cash = order.PayCash;
            refundOrder.Score = order.UsedScore;
            refundOrder.PopulateOrderInfo(order);
            refundOrder.RefundFlow = OrderRefundFlow.PayCenter;
            refundOrder.RefundNumber = refundNumber;

            OrderRefundStatus refundStatus = OrderRefundStatus.AuditSuccess;

            refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
            refundOrder.RefundStatus = refundStatus;
            refundOrder.RefundReason = refundReason;
            refundOrder.AuditTime = DateTime.Now;
            string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);
            List<RefundOrderItem> refundItemList = new List<RefundOrderItem>();
            List<OrderItemLog> logs = new List<OrderItemLog>();
            foreach (var orderItem in orderItems)
            {
                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.OrderItemId = orderItem.ID;
                refundOrderItem.RefundOrderId = refundOrderId;
                refundOrderItem.MallId = orderItem.MallId;
                refundItemList.Add(refundOrderItem);

                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldRefundOrderId = orderItem.RefundOrderId;
                orderItemLog.NewRefundOrderId = refundOrderId;
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                orderItemLog.NewRefundStatus = refundStatus;
                logs.Add(orderItemLog);

                orderItem.RefundOrderId = refundOrderId;
                orderItem.RefundStatus = refundStatus;
            }
            OrderItemLog orderLog = new OrderItemLog(order);
            orderLog.OldRefundStatus = order.SystemRefundStatus;
            orderLog.NewRefundStatus = refundStatus;
            orderLog.OldRefundOrderId = order.SystemRefundOrderId;
            orderLog.NewRefundOrderId = refundOrderId;
            if (order.CashPayStatus != MoneyPayStatus.Payed)
            {
                orderLog.OldCashPayStatus = order.CashPayStatus;
                orderLog.NewCashPayStatus = MoneyPayStatus.Payed;
            }
            logs.Add(orderLog);

            order.SystemRefundStatus = refundStatus;
            order.SystemRefundOrderId = refundOrderId;
            order.CashPayStatus = MoneyPayStatus.Payed;
            #endregion
            #region 写入数据库
            bool insertSuccess = InsertSystemRefundOrder(refundOrder, order, refundItemList, orderItems, logs);
            if (insertSuccess)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError);
            #endregion
        }


        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderId"></param>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> CancelRefundOrderItemAsync(long mallId, long userId, string orderItemId)
        {
            #region 参数校验
            if (mallId <= 0)
                return ResponseBuilder.Create(APIResponseCode.MallIdEmpty);
            if (userId <= 0)
                return ResponseBuilder.Create(APIResponseCode.UserIdEmpty);
            if (string.IsNullOrEmpty(orderItemId))
                return ResponseBuilder.Create(APIResponseCode.OrderItemIdEmpty);
            #endregion
            #region 订单详情校验
            OrderItem orderItem = await _orderItemRepository.GetOrderItemAsync(orderItemId);
            if (orderItem == null)
                return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound);
            if (orderItem.MallId != mallId)
                return ResponseBuilder.Create(APIResponseCode.ErrorMall);
            if (orderItem.UserId != userId)
                return ResponseBuilder.Create(APIResponseCode.UserIdError);
            if (orderItem.RefundStatus != OrderRefundStatus.Auditing)
                return ResponseBuilder.Create(APIResponseCode.RefundOrderNotAuditing);
            string refundOrderId = orderItem.RefundOrderId;
            if (string.IsNullOrEmpty(refundOrderId))
                return ResponseBuilder.Create(APIResponseCode.RefundOrderIdEmpty);
            #endregion
            #region 退款单校验
            RefundOrder refundOrder = await _refundOrderRepository.GetRefundOrderAsync(refundOrderId);
            if (refundOrder == null)
                return ResponseBuilder.Create(APIResponseCode.RefundOrderNotFound);
            #endregion
            #region 解冻卡券
            if (orderItem.CouponStatus == CouponStatus.Unknow)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.CouponStatusUnknow);
            try
            {
                bool unfreezeSuccess = await FreezeCouponAsync(false, mallId, userId, orderItemId, orderItem.NickName);
                if (!unfreezeSuccess)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.UnFreezeCouponFailed);
            }
            catch (Exception ex)
            {
                OrderItemLog log = new OrderItemLog(orderItem);
                log.OldCouponStatus = orderItem.CouponStatus;
                log.NewCouponStatus = CouponStatus.Unknow;
                string msg = string.Format("解冻卡券异常，{0}", ex.Message);
                if (msg.Length > 256)
                    msg = msg.Substring(0, 256);
                log.Content = msg;
                orderItem.CouponStatus = CouponStatus.Unknow;
                if (!UpdateOrderItem(orderItem, log))
                {
                    _log.Error("更新订单详情卡券状态失败, orderItemId:{0}, userId:{1}, 解冻卡券异常, {2}", orderItemId, userId, ex);
                }
                else
                {
                    await AddFreezeCouponTaskAsync(true, mallId, userId, orderItemId);
                }
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.UnFreezeCouponFailed);
            }
            #endregion
            #region 更新状态
            OrderItemLog orderItemLog = new OrderItemLog(orderItem);
            orderItemLog.OldRefundStatus = orderItem.RefundStatus;
            orderItemLog.NewRefundStatus = OrderRefundStatus.UserCancel;
            orderItem.RefundStatus = OrderRefundStatus.UserCancel;

            RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
            refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
            refundOrderLog.NewOrderRefundStatus = OrderRefundStatus.UserCancel;

            refundOrder.RefundStatus = OrderRefundStatus.UserCancel;
            refundOrder.UserCancelTime = DateTime.Now;
            #endregion
            #region 写入数据库
            bool updateSuccess = CancelRefundOrder(refundOrder, orderItem, refundOrderLog, orderItemLog);
            if (updateSuccess)
            {
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            else
            {
                return ResponseBuilder.Create(APIResponseCode.DBError);
            }
            #endregion
        }

        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ResetApply(long mallId, long userId, string orderId, string refundOrderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return ResponseBuilder.Create(APIResponseCode.OrderIdEmpty);
            //if (string.IsNullOrEmpty(orderItemId))
            //    return ResponseBuilder.Create(APIResponseCode.OrderItemIdEmpty);
            //OrderItem orderItem = await _orderItemRepository.GetOrderItemAsync(orderItemId);
            //if (orderItem == null)
            //    return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound);
            //if (orderItem.MallId != mallId)
            //    return ResponseBuilder.Create(APIResponseCode.ErrorMall);
            //if (orderItem.UserId != userId)
            //    return ResponseBuilder.Create(APIResponseCode.UserIdError);
            //if (orderItem.RefundStatus == Enum.OrderRefundStatus.None || string.IsNullOrEmpty(orderItem.RefundOrderId))
            //    return ResponseBuilder.Create(APIResponseCode.Success);
            //if (orderItem.RefundStatus != Enum.OrderRefundStatus.AuditFail)
            //    return ResponseBuilder.Create(APIResponseCode.InvalidRefundOrderStatus);
            var orderItems = await _orderItemRepository.GetOrderItemsByRefundOrderIdAsync(orderId, refundOrderId);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound);

            foreach (var orderItem in orderItems)
            {
                bool unfreezeSuccess = await FreezeCouponAsync(false, mallId, userId, orderItem.ID, orderItem.NickName);
                if (!unfreezeSuccess)
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.UnFreezeCouponFailed);
                var orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                orderItemLog.NewRefundStatus = OrderRefundStatus.None;
                orderItem.RefundStatus = OrderRefundStatus.None;
                if (!UpdateOrderItem(orderItem, orderItemLog))
                {
                    _log.Error("重置退款申请失败, orderItemId:{0}, userId:{1}", orderItem.ID, userId);
                    return ResponseBuilder.Create(APIResponseCode.DBError);
                }
            }
            return ResponseBuilder.Create(APIResponseCode.Success);
        }

        public async Task<ResponseModel> CouponExpiredNotify(string bussinessId, long couponId, DateTime expiredTime)
        {
            try
            {
                #region 订单及团购校验
                var order = await _orderItemRepository.GetOrderItemAsync(bussinessId);
                if (order == null)
                    return new ResponseModel();
                var tuan = await _tuanRep.GetTuanAsync(order.TuanId);
                if (tuan == null)
                    return new ResponseModel();
                var malEn = mallService.getMallEn(order.MallId);
                if (!(malEn != null && malEn.MallID == order.MallId))
                {
                  var result = new ResponseModel();
                    result.Code = 8888;
                    result.Message = "查询商场不存在";
                    return result;
                }

                var id = $"{bussinessId}_{couponId}";

                #region 不管团购是否支持过期自动退，只要券过期，都要创建分账过期任务
                //券过期，分账任务
                try
                {
                    //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                    if (tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true)
                    {
                        //获取订单扩展表
                        var orderExtend = await _orderCommonService.GetOrderExtendAsync(order.OrderId);

                        if (orderExtend != null && orderExtend.EnableShareProfit)
                        {
                            DateTime runTime = DateTime.Now.AddMinutes(5);
                            int autoShareHours = 0;
                            if (orderExtend.AutoShareHours > 0)
                            {
                                autoShareHours = orderExtend.AutoShareHours;
                            }
                            Hashtable context = new Hashtable();
                            context.Add("bussinessid", bussinessId);
                            context.Add("couponid", couponId);
                            context.Add("mallId", order.MallId);
                            context.Add("orderid", order.OrderId);
                            //先创建任务
                            _taskCenter.CreateTask(new TaskInfo
                            {
                                Id = id,
                                Key = TaskConstant.OrderShareRefundHandleTaskKey,
                                Context = context,
                                CustomRunTime = runTime.AddHours(autoShareHours)
                            });

                            //创建分账明细券使用状态查询任务
                            _taskCenter.CreateTask(new TaskInfo
                            {
                                Id = id,
                                Key = TaskConstant.OrderShareDetailCouponStatusTaskKey,
                                Context = context,
                                CustomRunTime = DateTime.Now.AddSeconds(10)
                            });
                        }
                    }
                }
                catch { }
                #endregion

                if (!tuan.ExpireAutoRefund)
                    return new ResponseModel();
                #endregion
                #region 过期记录校验
                if (await _couponExpiredRep.Exists(id))
                    return new ResponseModel();
                #endregion
                var coupon = new CouponExpired
                {
                    OrderItemId = bussinessId,
                    CouponId = couponId,
                    ExpiredTime = expiredTime,
                    ID = id
                };
                //先创建任务
                _taskCenter.CreateTask(new TaskInfo
                {
                    Id = bussinessId,
                    Key = TaskConstant.CouponExpiredRefundTaskKey,
                    Context = new Hashtable { { "couponid", couponId } },
                    DelayMills = 70
                });
                try
                {
                    //写入过期记录，如果失败，任务执行时会查询券接口确认是否过期
                    //只要写入任务成功就可以确认本次请求调用成功
                    await _couponExpiredRep.Save(coupon);
                }
                catch (Exception)
                {
                    //
                }

                return new ResponseModel();
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return new ResponseModel { Code = 500, Message = ex.Message };
            }
        }

        #region 退款状态流转服务
        /// <summary>
        /// 自动退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundSuccess(string refundNumber, string refundId, DateTime refundTime)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.AuditSuccess, OrderRefundStatus.Refunded, async (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
             {
                 orderItems.ForEach(o => o.RefundTime = refundTime);
                 refundOrderLog.Content = "自动退款成功";
                 refundOrder.RefundTime = refundTime;
                 bool couponDelete = true;
                 if (refundOrder.RefundType == OrderRefundType.User)
                     couponDelete = await CouponService.DeleteCouponAsyncV2(refundOrder.MallId, refundOrder.UserId, orderItems[0].ID, refundOrder.AuditUser, refundOrder.AuditUserId);
                 if (couponDelete)
                     return ResponseBuilder.Create(APIResponseCode.Success);
                 else
                     return ResponseBuilder.Create(APIResponseCode.DeleteCouponFailed);
             });
        }
        /// <summary>
        /// 手动退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ManualRefundSuccess(string refundNumber, string refundId, DateTime refundTime, string manualRefundChannel)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.ManualRefund, OrderRefundStatus.Refunded, async (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
             {
                 orderItems.ForEach(o => o.RefundTime = refundTime);
                 refundOrderLog.Content = string.Format("手动退款成功:{0}", manualRefundChannel);
                 refundOrder.RefundTime = refundTime;
                 refundOrder.ManualRefundChannel = manualRefundChannel;
                 bool couponDelete = true;
                 if (refundOrder.RefundType == OrderRefundType.User)
                     couponDelete = await CouponService.DeleteCouponAsyncV2(refundOrder.MallId, refundOrder.UserId, orderItems[0].ID, refundOrder.AuditUser, refundOrder.AuditUserId);
                 if (couponDelete)
                     return ResponseBuilder.Create(APIResponseCode.Success);
                 else
                     return ResponseBuilder.Create(APIResponseCode.DeleteCouponFailed);
             });
        }
        /// <summary>
        /// 转入手动退款
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ManualRefund(string refundNumber, string refundId, string reason)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.AuditSuccess, OrderRefundStatus.ManualRefund, (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
             {
                 if (!string.IsNullOrEmpty(reason) && reason.Length > 200)
                     reason = reason.Substring(0, 200);
                 refundOrderLog.Content = string.Format("转入手动退款:{0}", reason);
                 refundOrder.RefundRemark = reason;
                 refundOrder.ManualRefundTime = DateTime.Now;
                 refundOrder.RefundFlow = OrderRefundFlow.PayCenterManual;
                 return Task.FromResult(ResponseBuilder.Create(APIResponseCode.Success));
             });
        }
        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="failReason"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundFailed(string refundNumber, string refundId, string failReason, long opId, string opName)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.ManualRefund, OrderRefundStatus.RefundFailed, async (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
               {
                   if (!string.IsNullOrEmpty(failReason) && failReason.Length > 200)
                       failReason = failReason.Substring(0, 200);
                   refundOrderLog.Content = string.Format("退款失败:{0}", failReason);
                   refundOrder.RefundRemark = failReason;
                   bool success = true;
                   if (refundOrder.RefundType == OrderRefundType.User)
                       success = await CouponService.FreezeCouponAsyncV2(false, refundOrder.MallId, refundOrder.UserId, orderItems[0].ID, opId, opName, true);
                   if (success)
                       return ResponseBuilder.Create(APIResponseCode.Success);
                   else
                       return ResponseBuilder.Create(APIResponseCode.UnFreezeCouponFailed);
               });
        }
        /// <summary>
        /// 退款成功
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundTime"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundSuccess2(string refundNumber, string refundId, DateTime refundTime)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.AuditSuccess, OrderRefundStatus.Refunded, async (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
             {
                 orderItems.ForEach(o => o.RefundTime = refundTime);
                 refundOrderLog.Content = "退款成功";
                 refundOrder.RefundTime = refundTime;
                 bool couponDelete = true;
                 if (refundOrder.RefundType == OrderRefundType.User)
                 {
                     foreach (var orderItem in orderItems)
                     {
                         couponDelete = await CouponService.DeleteCouponAsyncV2(refundOrder.MallId, refundOrder.UserId, orderItem.ID, refundOrder.AuditUser, refundOrder.AuditUserId);
                     }
                     //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                     if (couponDelete && orderExtend != null && orderExtend.EnableShareProfit)
                     {
                         Hashtable context = new Hashtable();
                         context.Add("orderid", refundOrder.OrderId);
                         try
                         {
                             //创建分账明细券使用状态查询任务
                             _taskCenter.CreateTask(new TaskInfo
                             {
                                 Id = refundOrder.ID,
                                 Key = TaskConstant.OrderShareDetailCouponStatusTaskKey,
                                 Context = context,
                                 CustomRunTime = DateTime.Now.AddMinutes(5)
                             });
                         }
                         catch
                         { }
                     }
                 }
                 await AddTuanRefundMQ(refundNumber);
                 if (couponDelete)
                     return ResponseBuilder.Create(APIResponseCode.Success);
                 else
                     return ResponseBuilder.Create(APIResponseCode.DeleteCouponFailed);
             }, true/*暂时不检查状态，防止上线过程中有退款是中间状态，*/);//todo 流程切换完毕后需要检查状态
        }

        private async Task AddTuanRefundMQ(string refundNumber)
        {
            if (!string.IsNullOrEmpty(refundNumber))
            {
                var refundOrder = await GetRefundOrderByRefundNumberAsync(refundNumber);
                if (refundOrder != null)
                {
                    try
                    {
                        var refundMqItem = new AllClientService.RMQ.TuanRefundInfoItem();
                        refundMqItem.MallID = refundOrder.MallId;
                        refundMqItem.UserID = refundOrder.UserId;
                        refundMqItem.RefundOrderNo = refundOrder.ID;
                        refundMqItem.RefundTime = refundOrder.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                        refundMqItem.OrderNo = refundOrder.OrderId;
                        //
                        var order = _orderRepository.GetOrder(refundOrder.OrderId);
                        if (order != null)
                        {
                            refundMqItem.PayTime = order.PayTime.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        var orderExtend = await _orderCommonService.GetOrderExtendAsync(refundOrder.OrderId);
                        refundMqItem.PayOrderId = orderExtend?.PayOrderId ?? "";
                        refundMqItem.PayRefundOrderId = refundOrder.RefundNumber ?? "";
                        var tuan = await _tuanRep.GetTuanAsync(refundOrder.TuanId);
                        if (tuan != null && tuan.ID > 0)
                        {
                            refundMqItem.TuanType = (int)tuan.Type;
                            refundMqItem.TuanID = tuan.ID;
                            refundMqItem.TuanName = tuan.Name;
                        }
                        refundMqItem.Amount = refundOrder.Cash;
                        refundMqItem.Score = refundOrder.Score;
                        refundMqItem.Quantity = _refundOrderItemRepository.GetRefundOrderItemCountByRefundOrderId(refundOrder.ID);
                        refundMqItem.CanRefundQuantity = _orderItemRepository.GetOrderItemsCountByOrderId(refundOrder.OrderId);

                        Mc.Tuan.AllClientService.RMQ.TuanRefundMQ.GetInstance.Publish(refundMqItem);

                        await _tuanRefundMQRecordRepository.Insert(new TuanRefundMQRecord()
                        {
                            MallId = refundOrder.MallId,
                            RefundID = refundNumber,
                            RefundJson = refundMqItem.ToJson()
                        }) ;

                    }
                    catch (Exception ex)
                    {
                        _log.Info("增加退款成功入MQ失败:" + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="failReason"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundFailed2(string refundNumber, string refundId, string failReason)
        {
            return await UpdateRefundOrderStatus(refundNumber, refundId, OrderRefundStatus.ManualRefund, OrderRefundStatus.RefundFailed, async (refundOrder, refundOrderLog, order, orderItems, logs, orderExtend) =>
             {
                 if (!string.IsNullOrEmpty(failReason) && failReason.Length > 200)
                     failReason = failReason.Substring(0, 200);
                 refundOrderLog.Content = string.Format("退款失败:{0}", failReason);
                 refundOrder.RefundRemark = failReason;
                 bool success = true;
                 if (refundOrder.RefundType == OrderRefundType.User)
                 {
                     foreach (var orderItem in orderItems)
                     {
                         success = await CouponService.FreezeCouponAsyncV2(false, refundOrder.MallId, refundOrder.UserId, orderItem.ID, 1, "system", true);
                     }
                 }
                 if (success)
                     return ResponseBuilder.Create(APIResponseCode.Success);
                 else
                     return ResponseBuilder.Create(APIResponseCode.UnFreezeCouponFailed);
             }, true/*暂时不检查状态，防止上线过程中有退款是中间状态，*/);//todo 流程切换完毕后需要检查状态
        }
        /// <summary>
        /// 更新退款单状态
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="oldStatus"></param>
        /// <param name="newStatus"></param>
        /// <param name="beforeUpdate"></param>
        /// <returns></returns>
        async Task<Raven.Rpc.IContractModel.ResponseModel<int>> UpdateRefundOrderStatus(string refundNumber, string refundId, OrderRefundStatus oldStatus, OrderRefundStatus newStatus, Func<RefundOrder, RefundOrderLog, Order, List<OrderItem>, List<OrderItemLog>, OrderExtend, Task<Raven.Rpc.IContractModel.ResponseModel<int>>> beforeUpdate, bool skipStatusCheck = false)
        {
            try
            {
                if (string.IsNullOrEmpty(refundNumber))
                    return ResponseBuilder.Create(APIResponseCode.RefundOrderIdEmpty);
                var refundOrder = await GetRefundOrderByRefundNumberAsync(refundNumber);
                if (refundOrder == null)
                    return ResponseBuilder.Create(APIResponseCode.RefundOrderNotFound);
                if (refundOrder.RefundStatus == newStatus)
                    return ResponseBuilder.Create(APIResponseCode.Success);
                if (!skipStatusCheck && refundOrder.RefundStatus != oldStatus)
                    return ResponseBuilder.Create(APIResponseCode.InvalidRefundOrderStatus);

                List<OrderItem> orderItems = null;
                Order order = null;
                List<OrderItemLog> logs = new List<OrderItemLog>();
                order = await _orderRepository.GetOrderAsync(refundOrder.OrderId);
                if (order == null)
                    return ResponseBuilder.Create(APIResponseCode.OrderNotFound);
                //2017-12-18 去除退款成功order的日志，避免同一订单多笔退款单同时通知时，并发导致异常。 by minghao.
                //if (refundOrder.RefundType == OrderRefundType.System)
                //{
                //    order = await _orderRepository.GetOrderAsync(refundOrder.OrderId);
                //    if (order == null)
                //        return ResponseBuilder.Create(APIResponseCode.OrderNotFound);
                //    //OrderItemLog orderLog = new OrderItemLog(order);
                //    //orderLog.OldRefundStatus = order.SystemRefundStatus;
                //    //orderLog.NewRefundStatus = newStatus;
                //    //logs.Add(orderLog);
                //    order.SystemRefundStatus = newStatus;
                //    //orderItems = await _orderItemRepository.GetOrderItemsByOrderIdAsync(order.ID);
                //}
                //else
                //{
                //    //orderItems = await _orderItemRepository.GetOrderItemsByRefundOrderIdAsync(refundOrder.OrderId, refundOrder.ID);
                //}

                OrderExtend orderExtend = await _orderCommonService.GetOrderExtendAsync(refundOrder.OrderId);

                orderItems = await _orderItemRepository.GetOrderItemsByRefundOrderIdAsync(refundOrder.OrderId, refundOrder.ID);
                if (orderItems == null || orderItems.Count == 0)
                    return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound);
                foreach (OrderItem orderItem in orderItems)
                {
                    OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                    orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                    orderItemLog.NewRefundStatus = newStatus;
                    logs.Add(orderItemLog);
                    orderItem.RefundStatus = newStatus;
                }
                RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
                refundOrderLog.NewOrderRefundStatus = newStatus;
                refundOrder.RefundStatus = newStatus;
                refundOrder.RefundNumber = refundId ?? refundOrder.RefundNumber;
                var res = await beforeUpdate(refundOrder, refundOrderLog, order, orderItems, logs, orderExtend);
                if (res.Code != (int)APIResponseCode.Success)
                    _log.Info($"cacel coupon failed,code:{res.Code},msg:{res.Message}");
                bool success = UpdateRefundOrder(refundOrder, refundOrderLog, order, orderItems, logs);
                if (success)
                {
                    // await RefundBuyLimit(order);
                    return ResponseBuilder.Create(APIResponseCode.Success);
                }

                else
                    return ResponseBuilder.Create(APIResponseCode.DBError);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }
        #endregion

        private async Task RefundBuyLimit(Order order)
        {
            try
            {
                var orderItemList = await _orderItemRepository.GetOrderItemsByOrderIdAsync(order.ID);
                var isExists = orderItemList.Exists(x => string.IsNullOrEmpty(x.RefundOrderId));
                if (!isExists)
                {
                    // 退限制
                    await _userBuyCountRepository.DecreBuyCountAsync(order.TuanId, order.UserId, order.TuanBuyLimit);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 创建支付中心退款单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        ResponseModel<RefundOrder, int> CreatePayCenterRefundOrder(RefundOrder refundOrder)
        {
            if (!string.IsNullOrEmpty(refundOrder.RefundNumber))
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            var commitRes = CommitRefund(refundOrder);
            if (commitRes.Code != (int)APIResponseCode.Success)
                return new ResponseModel<RefundOrder, int> { Code = commitRes.Code, Message = commitRes.Message, Data = refundOrder };
            RefundOrderLog log = new RefundOrderLog(refundOrder);
            log.Content = "create paycenter refundorder";
            //refundOrder.RefundNumber = refundOrder.ID;
            bool success = UpdateRefundOrder(refundOrder, log, null, null, null);
            if (success)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            else
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError, refundOrder);
        }

        async Task<ResponseModel<RefundOrder, int>> CreatePayCenterRefundOrderAsync(RefundOrder refundOrder)
        {
            if (!string.IsNullOrEmpty(refundOrder.RefundNumber))
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            var commitRes = await CommitRefundAsync(refundOrder);
            if (commitRes.Code != (int)APIResponseCode.Success)
                return new ResponseModel<RefundOrder, int> { Code = commitRes.Code, Message = commitRes.Message, Data = refundOrder };
            RefundOrderLog log = new RefundOrderLog(refundOrder);
            log.Content = "create paycenter refundorder";
            refundOrder.RefundNumber = refundOrder.ID;
            bool success = await UpdateRefundOrderAsync(refundOrder, log, null, null, null);
            if (success)
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success, refundOrder);
            else
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError, refundOrder);
        }

        Raven.Rpc.IContractModel.ResponseModel<int> CommitRefund(RefundOrder refundOrder)
        {
            //合单支付，支持分账，采用合单退款
            //团购在分账以后不支持退分账，但是团购退款还是要继续下去，所以这里还是这么判断，后面有问题再改
            if (refundOrder.PayChannel == (int)PayChannel.WxBusinessCirclePay)

            //var tuan = _tuanRep.GetTuanAsync(refundOrder.TuanId).Result;
            //if (tuan != null && tuan.ID > 0)
            //{
            //    return new Raven.Rpc.IContractModel.ResponseModel<int> { Code = 110, Message = "合单退款失败" };
            //}
            ////增加是否分账的判断
            //if (tuan.EnableShareProfit.HasValue && tuan.EnableShareProfit == true)
            {
                //普通支付
                NewRefundRequest request = new NewRefundRequest();
                request.RefundNo = refundOrder.ID;
                request.OrderNo = refundOrder.OrderId;
                request.Amount = refundOrder.Cash;
                request.RefundDes = refundOrder.RefundReason;
                request.OperatorUserId = 1;
                request.OperatorName = "团购系统";
                request.SharingReturnData = new List<SharingReturn>();
                request.SubsidyReturnEntity = new SubsidyReturnEntity();
                var res = PayCenter.Client.PayService.Instance.Refund(request);
                if (res.Code == 1 && res.Data != null)
                    refundOrder.RefundNumber = res.Data.RefundId;
                return new Raven.Rpc.IContractModel.ResponseModel<int> { Code = res.Code, Message = res.Message };
            }
            else
            {
                //普通支付
                PayCenter.Protocol.Std.RefundRequest request = new PayCenter.Protocol.Std.RefundRequest();
                request.RefundNo = refundOrder.ID;
                request.OrderNo = refundOrder.OrderId;
                request.Amount = refundOrder.Cash;
                request.RefundDes = refundOrder.RefundReason;
                request.OperatorUserId = 1;
                request.OperatorName = "团购系统";
                var res = PayCenter.Client.PayService.Instance.Refund(request);
                if (res.Code == 1 && res.Data != null)
                    refundOrder.RefundNumber = res.Data.RefundId;
                return new Raven.Rpc.IContractModel.ResponseModel<int> { Code = res.Code, Message = res.Message };
            }
        }

        async Task<Raven.Rpc.IContractModel.ResponseModel<int>> CommitRefundAsync(RefundOrder refundOrder)
        {
            PayCenter.Protocol.Std.RefundRequest request = new PayCenter.Protocol.Std.RefundRequest();
            request.RefundNo = refundOrder.ID;
            request.OrderNo = refundOrder.OrderId;
            request.Amount = refundOrder.Cash;
            request.RefundDes = refundOrder.RefundReason;
            request.OperatorUserId = 1;
            request.OperatorName = "团购系统";
            var res = await PayCenter.Client.PayService.Instance.RefundAsync(request);
            return new Raven.Rpc.IContractModel.ResponseModel<int> { Code = res.Code, Message = res.Message };
        }

        async Task<RefundOrder> GetRefundOrderByRefundNumberAsync(string refundNumber)
        {
            //return await _refundOrderRepository.GetRefundOrderByRefundNumberAsync(refundNumber);
            return await _refundOrderRepository.GetRefundOrderAsync(refundNumber);
        }

        bool InsertRefundOrder(RefundOrder refundOrder, RefundOrderItem refundOrderItem, OrderItem orderItem, OrderItemLog orderItemLog)
        {
            try
            {
                orderItemLog.GenerateId();
                orderItemLog.Time = DateTime.Now;
                object[] insert = new object[] { orderItemLog, refundOrder, refundOrderItem };
                object[] update = new object[] { orderItem };
                return _commonRepository.InsertAndUpdates(insert, update);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        bool InsertRefundOrder(RefundOrder refundOrder, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> orderItemLogs)
        {
            try
            {
                foreach (var orderItemLog in orderItemLogs)
                {
                    orderItemLog.GenerateId();
                    orderItemLog.Time = DateTime.Now;
                }

                List<object> insert = new List<object>(orderItemLogs);
                insert.Add(refundOrder);
                insert.AddRange(refundOrderItems);
                List<object> update = new List<object>(orderItems);

                return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        bool InsertSystemRefundOrder(RefundOrder refundOrder, Order order, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> insert = new List<object>(logs);
                insert.Add(refundOrder);
                insert.AddRange(refundOrderItems);
                List<object> update = new List<object>(orderItems);
                update.Add(order);
                return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        bool UpdateOrderItem(OrderItem orderItem, OrderItemLog log)
        {
            try
            {
                log.GenerateId();
                log.Time = DateTime.Now;
                return _commonRepository.InsertAndUpdate(log, orderItem);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        bool CancelRefundOrder(RefundOrder refundOrder, OrderItem orderItem, RefundOrderLog refundOrderLog, OrderItemLog orderItemLog)
        {
            try
            {
                orderItemLog.GenerateId();
                orderItemLog.Time = DateTime.Now;

                refundOrderLog.GenerateId();
                refundOrderLog.CreateTime = DateTime.Now;

                object[] insert = new object[] { orderItemLog, refundOrderLog };
                object[] update = new object[] { refundOrder, orderItem };
                return _commonRepository.InsertAndUpdates(insert, update);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        bool UpdateRefundOrder(RefundOrder refundOrder, RefundOrderLog log, Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> insert = new List<object>(logs == null ? 0 : logs.Count + 1);
                insert.Add(log);
                if (logs != null)
                    insert.AddRange(logs);

                List<object> update = new List<object>(orderItems == null ? 0 : orderItems.Count + 2);
                update.Add(refundOrder);
                if (order != null)
                    update.Add(order);
                if (orderItems != null)
                    update.AddRange(orderItems);
                return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        async Task<bool> UpdateRefundOrderAsync(RefundOrder refundOrder, RefundOrderLog log, Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> insert = new List<object>(logs == null ? 0 : logs.Count + 1);
                insert.Add(log);
                if (logs != null)
                    insert.AddRange(logs);

                List<object> update = new List<object>(orderItems == null ? 0 : orderItems.Count + 2);
                update.Add(refundOrder);
                if (order != null)
                    update.Add(order);
                if (orderItems != null)
                    update.AddRange(orderItems);
                return await _commonRepository.InsertAndUpdatesAsync(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        async Task<bool> FreezeCouponAsync(bool isFreeze, long mallId, long userId, string orderItemId, string userName)
        {
            return await CouponService.FreezeCouponAsyncV2(isFreeze, mallId, userId, orderItemId, userId, userName);
        }

        async Task<bool> AddFreezeCouponTaskAsync(bool isFreeze, long mallId, long userId, string orderItemId)
        {
            TaskInfo task = new TaskInfo();
            task.Id = orderItemId;
            if (isFreeze)
                task.Key = TaskConstant.FreezeCouponTaskKey;
            else
                task.Key = TaskConstant.UnFreezeCouponTaskKey;
            task.Context = new System.Collections.Hashtable();
            task.Context.Add("mallId", mallId);
            task.Context.Add("userId", userId);
            return await _taskCenter.CreateTaskAsync(task);
        }
        bool AddFreezeCouponTask(bool isFreeze, long mallId, long userId, string orderItemId)
        {
            TaskInfo task = new TaskInfo();
            task.Id = orderItemId;
            if (isFreeze)
                task.Key = TaskConstant.FreezeCouponTaskKey;
            else
                task.Key = TaskConstant.UnFreezeCouponTaskKey;
            task.Context = new System.Collections.Hashtable();
            task.Context.Add("mallId", mallId);
            task.Context.Add("userId", userId);
            return _taskCenter.CreateTask(task);
        }
        bool OnUnFreezeCouponTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return FreezeCouponFailed(false, message);
            else
                return RunFreezeCouponTask(false, message);
        }

        bool OnFreezeCouponTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return FreezeCouponFailed(true, message);
            else
                return RunFreezeCouponTask(true, message);
        }

        bool FreezeCouponFailed(bool isFreeze, TaskRunInfo message)
        {
            OrderItem orderItem = _orderItemRepository.GetOrderItem(message.InfoId);
            if (orderItem.CouponStatus != CouponStatus.Unknow)
                return true;
            OrderItemLog log = new OrderItemLog(orderItem);
            log.OldCouponStatus = orderItem.CouponStatus;
            log.NewCouponStatus = CouponStatus.Normal;
            log.Content = isFreeze ? "冻结失败" : "解冻失败";
            orderItem.CouponStatus = CouponStatus.Normal;
            return UpdateOrderItem(orderItem, log);
        }

        bool RunFreezeCouponTask(bool isFreeze, TaskRunInfo message)
        {
            string mallIdStr = message.Context["mallId"].ToString();
            string userIdStr = message.Context["userId"].ToString();
            string resourceId = string.Format("{0}{1}{2}{3}", isFreeze ? "freeze" : "unfreeze", mallIdStr, userIdStr, message.InfoId);
            int expire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                    return false;
                long mallId = long.Parse(mallIdStr);
                long userId = long.Parse(userIdStr);
                OrderItem orderItem = null;
                bool success = CheckAndFreezeCoupon(isFreeze, mallId, userId, message.InfoId, out orderItem);
                if (!success)
                    return success;
                OrderItemLog log = new OrderItemLog();
                log.OrderId = orderItem.OrderId;
                log.OrderItemId = orderItem.ID;
                log.OldCouponStatus = orderItem.CouponStatus;
                log.NewCouponStatus = CouponStatus.Normal;
                log.Version = orderItem.Version + 1;
                orderItem.CouponStatus = CouponStatus.Normal;
                success = UpdateOrderItem(orderItem, log);
                return success;
            }
        }

        bool CheckAndFreezeCoupon(bool isFreeze, long mallId, long userId, string orderItemId, out OrderItem orderItem)
        {
            try
            {
                orderItem = _orderItemRepository.GetOrderItem(orderItemId);
                if (orderItem.CouponStatus != CouponStatus.Unknow)
                    return true;

                bool success = CouponService.FreezeCouponV2(isFreeze, mallId, userId, orderItemId, userId, orderItem.NickName);
                return success;
            }
            catch
            {
                orderItem = null;
                return false;
            }
        }

        bool OnSystemRefundTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            string refundReason = message.Context["refundReason"] as string;
            int channel = 0;
            object c = null;
            if (message.Context.ContainsKey("channel") && (c = message.Context["channel"]) != null)
            {
                int v = (int)PayType.NoSelect;
                if (int.TryParse(c.ToString(), out v))
                    channel = v;
            }
            _log.Info("OnSystemRefundTask, orderId:{0}, refundReason:{1}, channel:{2}", orderId, refundReason, channel);
            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return true;
            string resourceId = "sysrefund_" + orderId;
            int expire = 500;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                    return false;
                var res = ApplySystemRefundOrder(order, refundReason, channel);
                return res.Code == (int)APIResponseCode.Success;
            }
        }

        bool OnCouponExpiredRefundTask(TaskRunInfo message)
        {
            var orderItemId = message.InfoId;
            var orderItem = _orderItemRepository.GetOrderItem(orderItemId);
            var couponId = (long)message.Context["couponid"];
            string resourceId = "sysrefund_couponexpire_" + orderItem.OrderId;
            int expire = 500;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                //未取到锁，返回待下一次执行
                if (!lockResult.GetLockResult())
                    return false;
                //如果订单项已经生成了退款订单项，直接返回
                var existedRefundOrderItem = _refundOrderItemRepository.GetRefundOrderItemByOrderItemId(orderItemId);
                if (existedRefundOrderItem != null)
                {
                    //考虑手动退款后，驳回的情况，退款单处于退款失败状态以及审核通过，可能上次执行时创建退款单成功，但请求支付中心出错情况
                    OrderRefundStatus[] allowRefundStatus = { OrderRefundStatus.AuditFail, OrderRefundStatus.None, OrderRefundStatus.RefundFailed, OrderRefundStatus.AuditSuccess };
                    if (!allowRefundStatus.Contains(orderItem.RefundStatus))
                    {
                        return true;
                    }
                }
                //如果订单项退款状态为待审核，则直接返回
                if (orderItem.RefundStatus == OrderRefundStatus.Auditing)
                    return true;
                RefundOrder refundOrder = null;
                //如果订单详情已经审核过，且有退款单ID，则直接查原有退款单进行退款
                if (orderItem.RefundStatus == OrderRefundStatus.AuditSuccess && !string.IsNullOrEmpty(orderItem.RefundOrderId))
                {
                    refundOrder = _refundOrderRepository.GetRefundOrder(orderItem.RefundOrderId);
                }
                //如果查到已有退款单，且审核通过，表示有可能上次执行时创建退款单成功，但请求支付中心出错
                if (refundOrder != null && refundOrder.Cash > 0)
                {
                    //创建支付中心退款单，这里如果出现异常，由外层捕获，然后等待下次执行
                    //无论支付中心返回任何结果，视为任务执行完成
                    var res1 = CreatePayCenterRefundOrder(refundOrder);
                    if (res1.Code == 1)
                        return true;
                    _log.Error($"create paycenter refundorder failed.code:{res1.Code},msg:{res1.Message}");
                    throw new Exception("create paycenter refundorder failed:" + res1.Message);
                }
                //未找到订单项，直接删除任务
                //if (orderItem?.RefundStatus != OrderRefundStatus.None)
                //    return true;
                //取订单
                var order = _orderRepository.GetOrder(orderItem.OrderId);
                //未找到订单，直接删除任务
                if (order == null)
                    return true;

                var orderItemList = _orderItemRepository.GetOrderItemsByOrderId(orderItem.OrderId);
                if (orderItemList == null || orderItemList.Count == 0)
                    return true;
                List<string> orderItemIds = orderItemList.Select(x => x.ID).ToList();


                //取全部订单项的已购买的券信息
                var orderGoodsList = _goodsRep.GetGoodsInfosByOrderItemIds(orderItemIds);
                //取该订单项已购买的券信息
                var coupons = orderGoodsList.Where(c => c.OrderItemId == orderItemId && c.CouponId != 0).ToList();
                //如果未找到券，则直接删除任务
                if (coupons.Count == 0)
                    return true;

                //var expireOrderItemIdList = new List<string>();
                var expireOrderItemList = new List<OrderItem>();
                //如果调用卡券服务失败，则直接返回，待下一次执行
                var orginCoupons = CouponService.GetCouponListSync(orderItem.MallId, orderItem.UserId, orderItemList.Select(x => x.ID).ToList());
                if (orginCoupons == null)
                    return false;

                var refundItemList = _refundOrderItemRepository.GetRefundOrderItemsByOrderItemIds(orginCoupons.Keys.ToList());//是否生成退款订单项

                foreach (var orginCouponsItem in orginCoupons)
                {
                    var refundAble = orginCouponsItem.Value.All(c => c.UseState == UseCouponState.Expire && c.State == CouponCenter.Enum.State.Normal);
                    if (refundAble)
                    {
                        //var refundOrderItem = _refundOrderItemRepository.GetRefundOrderItemByOrderItemId(orginCouponsItem.Key);//是否生成退款订单项
                        var refundOrderItem = refundItemList.Where(a => a.OrderItemId == orginCouponsItem.Key).FirstOrDefault();//是否生成退款订单项
                        var existOrderItem = orderItemList.Where(a => a.ID == orginCouponsItem.Key).FirstOrDefault();
                        if (existOrderItem != null)
                        {
                            var itemGoodsList = orderGoodsList.Where(c => c.OrderItemId == orginCouponsItem.Key).ToList();
                            //发券数量和商品数量一致，才可以发券
                            if (itemGoodsList != null && itemGoodsList.Count > 0 && itemGoodsList.Count == orginCouponsItem.Value.Count)
                            {
                                if (refundOrderItem == null)//没有生成才是需要退款的订单项
                                {
                                    //expireOrderItemIdList.Add(orginCouponsItem.Key);

                                    expireOrderItemList.Add(existOrderItem);
                                }

                                else
                                {
                                    //var existOrderItem = _orderItemRepository.GetOrderItem(orginCouponsItem.Key);
                                    if (existOrderItem.RefundStatus == OrderRefundStatus.AuditFail || existOrderItem.RefundStatus == OrderRefundStatus.None || existOrderItem.RefundStatus == OrderRefundStatus.RefundFailed)//考虑手动退款后，驳回的情况，退款单处于退款失败状态
                                    {
                                        //expireOrderItemIdList.Add(orginCouponsItem.Key);
                                        expireOrderItemList.Add(existOrderItem);
                                    }
                                }
                            }
                        }
                    }
                }
                //refundAble = orginCoupons.All(c => c.UseState == UseCouponState.Expire&&c.State==State.Normal);
                ////如果订单的券只有一张，且券ID与通知过期的ID一致，可退款
                //if (coupons.Count == 1 && coupons[0].CouponId == couponId)
                //{
                //    refundAble = true;
                //}
                //else
                //{
                //    //取通知券过期的记录，这张表需要加索引orderitemId
                //    var logs = _couponExpiredRep.GetListByOrderItemId(orderItemId);
                //    //这里要判断是否订单所有券，都在券过期记录中存在，如果都有，则表示券全部过期
                //    refundAble = coupons.All(c => logs.Select(l => l.CouponId).Contains(c.CouponId));
                //    //如果上一步未查到部分券（有可能通知记录丢失），则需要去卡券服务取订单项的所有券
                //    if (!refundAble)
                //    {
                //        //如果调用卡券服务失败，则直接返回，待下一次执行
                //        var orginCoupons = CouponService.GetCouponListSync(orderItem.MallId, orderItem.UserId, orderItemId);
                //        if (orginCoupons == null)
                //            return false;
                //        //是否全部过期
                //        refundAble = orginCoupons.All(c => c.UseState == UseCouponState.Expire);
                //    }
                //}
                //如果未全部过期且没有生成过退款单，返回true，删除任务
                //if (!refundAble)
                //    return true;


                #region 创建退款单

                if (expireOrderItemList.Count == 0)
                    return true;

                refundOrder = new RefundOrder();
                refundOrder.RefundType = OrderRefundType.System;
                refundOrder.ApplyTime = DateTime.Now;

                refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
                refundOrder.RefundReason = "团购券过期，自动退款";

                refundOrder.PopulateOrderInfo(order);

                refundOrder.Cash = expireOrderItemList.Select(it => it.ItemCash).Sum();

                //判断退款流程
                if (refundOrder.Cash > 0)
                {
                    refundOrder.RefundFlow = order.PayOrderCreated ? OrderRefundFlow.PayCenter : OrderRefundFlow.TuanManual;
                }
                else
                {
                    refundOrder.RefundFlow = OrderRefundFlow.FullScore;
                }
                //判断退款状态
                OrderRefundStatus refundOrderStatus = OrderRefundStatus.None;
                if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                {
                    refundOrderStatus = OrderRefundStatus.Refunded;
                }
                else
                {
                    refundOrderStatus = OrderRefundStatus.AuditSuccess;
                }
                refundOrder.RefundStatus = refundOrderStatus;

                string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);

                var refundOrderItemList = new List<RefundOrderItem>();
                var orderItemLogList = new List<OrderItemLog>();
                var updateOrderItemList = new List<OrderItem>();
                foreach (var orderItemID in expireOrderItemList.Select(x => x.ID))
                {
                    RefundOrderItem refundOrderItem = new RefundOrderItem();
                    refundOrderItem.OrderItemId = orderItemID;
                    refundOrderItem.RefundOrderId = refundOrderId;
                    refundOrderItem.MallId = order.MallId;
                    refundOrderItemList.Add(refundOrderItem);

                    var updateOrderItem = orderItemList.FirstOrDefault(x => x.ID == orderItemID);
                    if (updateOrderItem != null)
                    {
                        OrderItemLog orderItemLog = new OrderItemLog();
                        orderItemLog.OrderId = order.ID;
                        orderItemLog.OrderItemId = orderItemID;
                        orderItemLog.OldRefundOrderId = updateOrderItem.RefundOrderId;
                        orderItemLog.NewRefundOrderId = refundOrderId;
                        orderItemLog.OldRefundStatus = updateOrderItem.RefundStatus;
                        orderItemLog.NewRefundStatus = refundOrderStatus;
                        orderItemLog.Version = updateOrderItem.Version + 1;
                        orderItemLogList.Add(orderItemLog);

                        updateOrderItem.RefundOrderId = refundOrderId;
                        updateOrderItem.RefundStatus = refundOrderStatus;
                        updateOrderItemList.Add(updateOrderItem);
                        refundOrder.Score += updateOrderItem.ItemScore;
                    }
                }
                refundOrder.ScoreRefundStatus = refundOrder.Score > 0 ? OrderResourceStatus.Returning : OrderResourceStatus.None;
                #endregion
                bool insertSuccess = InsertRefundOrder(refundOrder, refundOrderItemList, updateOrderItemList, orderItemLogList);
                if (!insertSuccess)
                {
                    return false;
                }

                ResponseModel<RefundOrder, int> res = new ResponseModel<RefundOrder, int>
                {
                    Code = -1
                };

                //退积分任务
                if (refundOrder.Score > 0)
                {
                    AddReturnScoreTask(refundOrderId);
                }

                //创建支付中心退款单，这里如果出现异常，由外层捕获，然后等待下次执行
                //无论支付中心返回任何结果，视为任务执行完成
                if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                {
                    res = CreatePayCenterRefundOrder(refundOrder);
                    if (res.Code == 1)
                        return true;

                    _log.Error($"create paycenter refundorder failed.code:{res.Code},msg:{res.Message}");
                    throw new Exception("create paycenter refundorder failed:" + res.Message);
                }
                else
                {
                    return true;
                }
            }
        }

        public async Task<AuditingOrderCountModel> GetAdudingOrderCount(long mallId)
        {
            var data = new AuditingOrderCountModel()
            {
                AuditingOrderCount = await _refundOrderRepository.GetAudingCount(mallId),
                RefundOrderListUrl = "http:" + string.Format(ConfigContainer.RefundOrderListUrl, mallId)
            };
            return data;
        }




        /// <summary>
        /// 团购退款，添加冻结卡券任务
        /// </summary>
        /// <param name="orderItem"></param>
        /// <returns></returns>
        async Task<bool> AddRefundFreezeCouponTask(long mallId, long uerId, string orderItemId, int refundNum, string refundReason, string refundOrderId)
        {

            Hashtable context = new Hashtable();
            context.Add("mallId", mallId);
            context.Add("userId", uerId);
            context.Add("refundNum", refundNum);
            context.Add("refundReason", refundReason);
            context.Add("refundOrderId", refundOrderId);

            return await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RefundFreezeCouponTaskKey,
                Id = orderItemId,
                IsNeedGuid = true,
                Context = context,

            });
        }

        /// <summary>
        /// 冻结卡券
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnRefundFreezeCouponTask(TaskRunInfo message)
        {
            _log.Info("进入冻结卡券");
            var selectedRefundOrderItemList = new List<OrderItem>();
            string mallIdStr = message.Context["mallId"].ToString();
            string userIdStr = message.Context["userId"].ToString();
            string refundNumStr = message.Context["refundNum"].ToString();
            string refundReason = message.Context["refundReason"].ToString();
            string refundOrderId = message.Context["refundOrderId"].ToString();
            string orderId = message.InfoId;
            try
            {
                long mallId = long.Parse(mallIdStr);
                long userId = long.Parse(userIdStr);
                int refundNum = int.Parse(refundNumStr);

                #region 参数校验
                if (mallId <= 0 || userId <= 0 || string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(refundOrderId) || refundNum <= 0 || string.IsNullOrWhiteSpace(refundReason) || refundReason.Length > 200)
                    return false;
                #endregion
                #region 订单校验
                Order order = _orderRepository.GetOrder(orderId);
                if (order == null || order.OrderStatus != OrderStatus.Payed || order.UserId != userId || order.MallId != mallId)
                    return false;
                if (order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now)
                    return false;
                #endregion

                string resourceId = "refundfreezecoupon_" + refundOrderId;
                int expire = 1000;
                using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
                {
                    //未取到锁，返回待下一次执行
                    if (!lockResult.GetLockResult())
                        return false;
                    var result = DoRefundOrderFreezeCoupon(order, refundOrderId, message.IsExpire(), refundNum);
                    return result;
                }
            }
            catch (Exception ex)
            {
                _log.Error(
                    "CreateRefundOrderAsync exception, mallId:{0}, userId:{1}, orderId:{2}, orderItemId:{3}, refundReason:{4} {5}",
                    mallIdStr, userIdStr, orderId, string.Join(",", selectedRefundOrderItemList.Select(x => x.ID).ToArray()),
                    refundReason, ex);
                return false;
            }
        }
        /// <summary>
        /// 退还积分失败
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        bool ReturnScoreFailed(RefundOrder refundOrder)
        {
            var success = true;
            if (refundOrder.ScoreRefundStatus == OrderResourceStatus.Returned || refundOrder.ScoreRefundStatus == OrderResourceStatus.ReturnFailed)
                return success;

            var orderItems = _orderItemRepository.GetOrderItemsByRefundOrderId(refundOrder.OrderId, refundOrder.ID);
            if (orderItems == null || orderItems.Count == 0)
                return success;
            List<OrderItemLog> logs = new List<OrderItemLog>(orderItems.Count + 1);
            foreach (OrderItem orderItem in orderItems)
            {
                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldScoreStatus = orderItem.ScoreStatus;
                orderItemLog.NewScoreStatus = OrderResourceStatus.ReturnFailed;
                orderItemLog.Content = "积分退还失败";
                orderItemLog.Version = orderItemLog.Version + 1;
                logs.Add(orderItemLog);
                orderItem.ScoreStatus = OrderResourceStatus.ReturnFailed;
            }
            RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
            refundOrderLog.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
            refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.ReturnFailed;
            refundOrder.ScoreRefundStatus = OrderResourceStatus.ReturnFailed;
            success = UpdateRefundOrder(refundOrder, refundOrderLog, null, orderItems, logs);
            return success;
        }
        /// <summary>
        /// 运行退还积分Task
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        bool RunReturnScoreTask(RefundOrder refundOrder)
        {
            bool isRollBackScore = false;

            var refundOrderItems = _orderItemRepository.GetOrderItemsByRefundOrderId(refundOrder.OrderId, refundOrder.ID);
            if (refundOrderItems == null || refundOrderItems.Count == 0)
                return false;
            if (refundOrder.Score > 0 && refundOrder.ScoreRefundStatus != OrderResourceStatus.Returned)
            {
                //var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest
                //{
                //    MallID = refundOrder.MallId,
                //    Bonus = Convert.ToDouble(refundOrder.Score),
                //    UserID = refundOrder.UserId,
                //    BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu_Return,
                //    BonusTime = DateTime.Now,
                //    RefID = refundOrder.ID,
                //    Reason = "积分抵团购退还",
                //};
                var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
                {
                    MallID = refundOrder.MallId,
                    Bonus = Convert.ToDouble(refundOrder.Score),
                    UserID = refundOrder.UserId,
                    BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu,
                    //BonusTime = DateTime.Now,
                    RefID = refundOrder.OrderId,
                    Reason = "积分抵团购返还[回滚]",
                    RollBackRefID = refundOrder.ID
                };
                //退还积分接口
                //var bonusResponse = ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonus(bonusRequest);
                var bonusResponse = ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevoke(bonusRevokeRequest);
                if (bonusResponse.Code == CodeEnum.Success.GetValue() || bonusResponse.Code == CodeEnum.RepeatSubmit.GetValue())
                {
                    List<OrderItemLog> logs = new List<OrderItemLog>(refundOrderItems.Count);
                    foreach (OrderItem item in refundOrderItems)
                    {
                        OrderItemLog itemLog = new OrderItemLog(item);
                        itemLog.Content = "积分抵团购退还积分";
                        itemLog.OldScoreStatus = item.ScoreStatus;
                        itemLog.NewScoreStatus = OrderResourceStatus.Returned;
                        logs.Add(itemLog);
                        item.ScoreStatus = OrderResourceStatus.Returned;
                        //全积分流程，添加退款时间
                        if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                        {
                            item.RefundTime = DateTime.Now;
                        }
                    }
                    refundOrder.ScoreRefundStatus = OrderResourceStatus.Returned;
                    RefundOrderLog log = new RefundOrderLog(refundOrder);
                    log.Content = "积分抵团购退还积分";
                    log.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
                    log.NewScoreRefundStatus = OrderResourceStatus.Returned;
                    //全积分流程，添加退款时间
                    if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        refundOrder.RefundTime = DateTime.Now;
                        AddTuanRefundMQ(refundOrder);
                    }
                    isRollBackScore = UpdateRefundOrder(refundOrder, log, null, refundOrderItems, logs);
                }
            }
            else
            {
                isRollBackScore = true;
            }
            return isRollBackScore;
        }

        private void AddTuanRefundMQ(RefundOrder refundOrder)
        {
            if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
            {
                try
                {
                    var refundMqItem = new AllClientService.RMQ.TuanRefundInfoItem();
                    refundMqItem.MallID = refundOrder.MallId;
                    refundMqItem.UserID = refundOrder.UserId;
                    refundMqItem.RefundOrderNo = refundOrder.ID;
                    refundMqItem.RefundTime = refundOrder.RefundTime.ToString("yyyy-MM-dd HH:mm:ss");
                    refundMqItem.OrderNo = refundOrder.OrderId;
                    //
                    var order = _orderRepository.GetOrder(refundOrder.OrderId);
                    if (order != null)
                    {
                        refundMqItem.PayTime = order.PayTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(refundOrder.OrderId);
                    refundMqItem.PayOrderId = orderExtend?.PayOrderId ?? "";
                    refundMqItem.PayRefundOrderId = refundOrder.RefundNumber ?? "";
                    var tuan = _tuanRep.GetTuanSync(mallId: refundOrder.MallId, tuanId: refundOrder.TuanId);
                    if (tuan != null && tuan.ID > 0)
                    {
                        refundMqItem.TuanType = (int)tuan.Type;
                        refundMqItem.TuanID = tuan.ID;
                        refundMqItem.TuanName = tuan.Name;
                    }
                    refundMqItem.Amount = refundOrder.Cash;
                    refundMqItem.Score = refundOrder.Score;
                    refundMqItem.Quantity = _refundOrderItemRepository.GetRefundOrderItemCountByRefundOrderId(refundOrder.ID);
                    refundMqItem.CanRefundQuantity = _orderItemRepository.GetOrderItemsCountByOrderId(refundOrder.OrderId);
                    
                    Mc.Tuan.AllClientService.RMQ.TuanRefundMQ.GetInstance.Publish(refundMqItem);

                    _tuanRefundMQRecordRepository.InsertSync(new TuanRefundMQRecord()
                    {
                        MallId = refundOrder.MallId,
                        RefundID = refundOrder.ID,
                        RefundJson = refundMqItem.ToJson()
                    });

                }
                catch(Exception ex)
                {
                    _log.Info("增加全积分退还成功入MQ失败:" + ex.Message);
                }
            }
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool OnReturnScoreTask(TaskRunInfo message)
        {
            var refundOrder = _refundOrderRepository.GetRefundOrder(message.InfoId);

            if (refundOrder == null || refundOrder.Score <= 0 || refundOrder.ScoreRefundStatus == OrderResourceStatus.Returned)
            {
                return true;
            }
            if (message.IsExpire())
            {
                return ReturnScoreFailed(refundOrder);
            }
            else
            {
                return RunReturnScoreTask(refundOrder);
            }
        }
        /// <summary>
        /// 添加退积分task
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        bool AddReturnScoreTask(string refundOrderId)
        {
            try
            {
                return _taskCenter.CreateTask(new TaskInfo
                {
                    Key = TaskConstant.ReturnScoreTaskKey,
                    Id = refundOrderId,
                    IsNeedGuid = true
                });
            }
            catch (Exception ex)
            {

                _log.Info("添加退积分任务异常:" + ex.Message);
            }
            return false;
        }
        /// <summary>
        /// 根据订单号获取退款单
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<RefundOrder>> GetRefundOrderByMallIdOrderId(string orderId, long mallId)
        {
            return await _refundOrderRepository.GetRefundOrderByMallIdOrderId(orderId, mallId);
        }


        /// <summary>
        /// 冻结卡券失败
        /// </summary>
        /// <param name="infoId"></param>
        /// <returns></returns>
        public bool RefundFreezeCouponFailed(long mallId, long userId, OrderItem orderItem)
        {
            string resourceId = string.Format("unfreeze{0}{1}{2}", "unfreeze", mallId, userId, orderItem.ID);
            int expire = 100;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                //未取到锁，返回待下一次执行
                if (!lockResult.GetLockResult())
                    return false;

                if (orderItem.CouponStatus != CouponStatus.Unknow)
                    return true;
                OrderItemLog log = new OrderItemLog(orderItem);
                log.OldCouponStatus = orderItem.CouponStatus;
                log.NewCouponStatus = CouponStatus.Normal;
                log.Content = "冻结失败";
                orderItem.CouponStatus = CouponStatus.Normal;
                log.OldRefundStatus = orderItem.RefundStatus;
                log.NewRefundStatus = OrderRefundStatus.AuditFail;
                orderItem.RefundStatus = OrderRefundStatus.AuditFail;
                return UpdateOrderItem(orderItem, log);
            }
        }

        /// <summary>
        /// 运行冻结卡券Task
        /// </summary>
        /// <param name="isFreeze"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItem"></param>
        /// <returns></returns>
        bool RunRefundFreezeCouponTask(bool isFreeze, long mallId, long userId, OrderItem orderItem)
        {
            string resourceId = string.Format("{0}{1}{2}{3}", "freeze", mallId, userId, orderItem.ID);
            int expire = 1000;

            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                //未取到锁，返回待下一次执行
                if (!lockResult.GetLockResult())
                    return false;
                if (orderItem.CouponStatus != CouponStatus.Unknow)
                    return true;

                bool success = RefundFreezeCoupon(true, mallId, userId, orderItem.ID, orderItem.NickName);
                if (!success)
                    return success;
                OrderItemLog log = new OrderItemLog();
                log.OrderId = orderItem.OrderId;
                log.OrderItemId = orderItem.ID;
                log.Version = orderItem.Version + 1;
                log.OldRefundStatus = orderItem.RefundStatus;
                log.NewRefundStatus = OrderRefundStatus.Auditing;
                orderItem.RefundStatus = OrderRefundStatus.Auditing;
                success = UpdateOrderItem(orderItem, log);
                return success;
            }
        }

        /// <summary>
        /// 卡券冻结/解冻操作
        /// </summary>
        /// <param name="isFreeze">true冻结,false解冻</param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="orderItemId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        bool RefundFreezeCoupon(bool isFreeze, long mallId, long userId, string orderItemId, string userName)
        {
            return CouponService.FreezeCouponV2(isFreeze, mallId, userId, orderItemId, userId, userName);
        }

        /// <summary>
        /// 异步冻结卡券
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrderId"></param>
        /// <param name="isExpire"></param>
        /// <param name="refundNum"></param>
        /// <returns></returns>
        public bool DoRefundOrderFreezeCoupon(Order order, string refundOrderId, bool isExpire, int refundNum)
        {
            //获取本次申请退款的订单子项
            var orderItems = _orderItemRepository.GetOrderItemsByRefundOrderId(order.ID, refundOrderId);
            if (orderItems == null || orderItems.Count == 0)
                return false;
            var refundOrder = _refundOrderRepository.GetRefundOrder(refundOrderId);
            if (refundOrder == null)
            {
                return false;
            }
            RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
            refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
            List<OrderItemLog> logs = new List<OrderItemLog>();

            if (isExpire)
            {
                if (refundOrder.RefundStatus == OrderRefundStatus.Auditing)
                {
                    return true;
                }

                foreach (var orderItem in orderItems)
                {
                    OrderItemLog log = new OrderItemLog(orderItem);
                    log.OldCouponStatus = orderItem.CouponStatus;
                    log.NewCouponStatus = CouponStatus.Normal;
                    log.Content = "冻结失败";
                    orderItem.CouponStatus = CouponStatus.Normal;
                    log.OldRefundStatus = orderItem.RefundStatus;
                    log.NewRefundStatus = OrderRefundStatus.AuditFail;
                    orderItem.RefundStatus = OrderRefundStatus.AuditFail;
                    logs.Add(log);
                }
                refundOrderLog.NewOrderRefundStatus = OrderRefundStatus.AuditFail;
                refundOrder.RefundStatus = OrderRefundStatus.AuditFail;
                refundOrderLog.Content = "冻结卡券异常";

                bool IsSuccess = UpdateRefundOrder(refundOrder, refundOrderLog, null, orderItems, logs);
                return IsSuccess;
            }
            else
            {
                //获取团购信息
                var tuanInfo = _tuanRep.GetTuanSync(order.MallId, order.TuanId);
                //在进行任务重试得时候，如果是审核中，则可以直接退款
                if (refundOrder.RefundStatus == OrderRefundStatus.Auditing)
                {
                    if (tuanInfo != null && tuanInfo.NeedRefundAudit.HasValue && tuanInfo.NeedRefundAudit == false)
                    {
                        //走支付中心自动退款流程
                        var refundResult = AutoAuditRefundOrderBusinessProcessing(refundOrderId, OrderRefundStatus.Auditing, OrderRefundStatus.AuditSuccess);
                        return refundResult != null && refundResult.Code == (int)APIResponseCode.Success;
                    }
                }

                var selectedRefundOrderItemList = new List<OrderItem>();
                //分页获取所有订单项对应的券数据
                const int pageSize = 10;
                var orderItemIds = orderItems.Select(o => o.ID).ToList();
                //本次冻结卡券总数
                var total = orderItems.Count;
                var curPage = 1;
                var totalPage = 0;
                if (total % pageSize == 0)
                {
                    totalPage = total / pageSize;
                }
                else
                {
                    totalPage = (total / pageSize) + 1;
                }

                var allCoupons = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();

                while (curPage <= totalPage)
                {
                    var coupons = CouponService.GetCouponListSync(order.MallId, order.UserId, orderItemIds.Skip(pageSize * (curPage - 1)).Take(pageSize).ToList());
                    if (coupons != null && coupons.Count > 0)
                    {
                        foreach (var couponItem in coupons)
                        {
                            allCoupons.Add(couponItem.Key, couponItem.Value);
                        }
                    }
                    curPage++;
                }
                //先获取所有可退的订单项
                var canSelectedRefundOrderItemList = new List<OrderItem>();
                foreach (var item in orderItems)
                {
                    if (!allCoupons.ContainsKey(item.ID)) continue;
                    //找到订单项下边的所有券列表
                    var couponList = allCoupons[item.ID];
                    if (couponList == null || couponList.Count <= 0) continue;
                    var isRefund = false || (item.RefundStatus == OrderRefundStatus.Auditing ||
                                             item.RefundStatus == OrderRefundStatus.Refunded ||
                                             item.RefundStatus == OrderRefundStatus.AuditSuccess ||
                                             item.RefundStatus == OrderRefundStatus.WaitRefund ||
                                             item.RefundStatus == OrderRefundStatus.ManualRefund
                                             );
                    var isAllNormal = couponList.All(x => (x.UseState == UseCouponState.Normal || x.UseState == UseCouponState.Expire) && x.State == CouponCenter.Enum.State.Normal);
                    if (!isRefund && isAllNormal)
                    {
                        canSelectedRefundOrderItemList.Add(item);
                    }
                }
                //获取指定个数的订单项进行退款
                if (canSelectedRefundOrderItemList.Count < refundNum)
                {
                    //可退款数量不足
                    return false;
                }
                else
                {
                    selectedRefundOrderItemList = canSelectedRefundOrderItemList.Skip(0).Take(refundNum).ToList();
                }
                try
                {
                    //冻结券
                    foreach (var orderItem in selectedRefundOrderItemList)
                    {
                        //if (orderItem.CouponStatus != CouponStatus.Unknow)
                        //    return false;

                        bool success = RefundFreezeCoupon(true, order.MallId, order.UserId, orderItem.ID, orderItem.NickName);
                        if (!success)
                            return success;
                        OrderItemLog log = new OrderItemLog(orderItem);
                        log.OldRefundStatus = orderItem.RefundStatus;
                        log.NewRefundStatus = OrderRefundStatus.Auditing;
                        orderItem.RefundStatus = OrderRefundStatus.Auditing;
                        logs.Add(log);
                    }
                    refundOrderLog.NewOrderRefundStatus = OrderRefundStatus.Auditing;
                    refundOrder.RefundStatus = OrderRefundStatus.Auditing;
                    refundOrderLog.Content = "冻结卡券成功";

                    bool IsSuccess = UpdateRefundOrder(refundOrder, refundOrderLog, null, selectedRefundOrderItemList, logs);
                    if (IsSuccess)
                    {
                        _log.Info("进入自动审核流程");
                        if (tuanInfo != null && tuanInfo.NeedRefundAudit.HasValue && tuanInfo.NeedRefundAudit == false)
                        {
                            _log.Info("进入自动审核流程22");
                            //走支付中心自动退款流程
                            var refundResult = AutoAuditRefundOrderBusinessProcessing(refundOrderId, OrderRefundStatus.Auditing, OrderRefundStatus.AuditSuccess);
                            return refundResult != null && refundResult.Code == (int)APIResponseCode.Success;
                        }
                    }
                    return IsSuccess;
                }
                catch (Exception ex)
                {
                    foreach (var orderItem in selectedRefundOrderItemList) //todo 需要提供一个批量冻结券的接口
                    {
                        OrderItemLog log = new OrderItemLog();
                        log.OrderId = orderItem.OrderId;
                        log.OrderItemId = orderItem.ID;
                        log.OldCouponStatus = orderItem.CouponStatus;
                        log.NewCouponStatus = CouponStatus.Unknow;
                        log.Version = orderItem.Version + 1;
                        string msg = string.Format("冻结卡券异常，{0}", ex.Message);
                        if (msg.Length > 256)
                            msg = msg.Substring(0, 256);
                        log.Content = msg;
                        orderItem.CouponStatus = CouponStatus.Unknow;
                        if (!UpdateOrderItem(orderItem, log))
                        {
                            _log.Error("更新订单详情卡券状态失败，orderId:{0}, orderItemId:{1}, userId:{2}, 冻结卡券异常, {3}", orderItem.OrderId, orderItem.ID, order.UserId, ex);
                        }
                        else
                        {
                            RefundFreezeCoupon(false, orderItem.MallId, order.UserId, orderItem.ID, orderItem.NickName);
                        }
                    }
                }
                return true;
            }
        }


        /// <summary>
        /// 订单项卡券发放状态查询任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool OnOrderSendCouponStatusTask(TaskRunInfo message)
        {
            //查询订单
            Order order = _orderRepository.GetOrder(message.InfoId);
            if (order == null)
            {
                return false;
            }
            if (order.SendCouponStatus == SendCouponStatus.Success || order.OrderStatus != OrderStatus.Payed)
            {
                return true;
            }

            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(message.InfoId);
            if (orderItems == null || orderItems.Count == 0)
            {
                return false;
            }

            List<string> orderItemIds = orderItems.Select(o => o.ID).ToList();
            var orderGoodsInfoList = _orderCommonService.GetOrderGoodsInfosByOrderItemIds(orderItemIds);
            if (orderGoodsInfoList == null || orderGoodsInfoList.Count == 0)
            {
                return false;
            }

            //未发券的订单项
            List<OrderItem> deliveringOrderItems = orderItems.Where(g => g.OrderStatus == OrderStatus.Delivering).ToList();

            //发券中，直接返回
            if (deliveringOrderItems != null && deliveringOrderItems.Count > 0)
            {
                //更新发券状态
                order.SendCouponStatus = SendCouponStatus.Delivering;

                List<object> update = new List<object>(1);
                update.Add(order);
                return _commonRepository.Update(update.ToArray());
            }
            else
            {
                //待发券的订单状态
                var waitDeliveryOrderStatusList = new OrderStatus[] { OrderStatus.Payed, OrderStatus.WaitDelivery };
                //未发券的订单项
                List<OrderItem> toDeliveryOrderItems = orderItems.Where(g => waitDeliveryOrderStatusList.Contains(g.OrderStatus)).ToList();
                //待发券数量
                int waitDeliveryNum = toDeliveryOrderItems != null && toDeliveryOrderItems.Count > 0 ? toDeliveryOrderItems.Count : 0;
                //存在待发券的订单项，直接返回
                if (waitDeliveryNum > 0)
                {
                    return false;
                }

                //获取订单扩展表
                var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(order.ID);
                //发券状态调整
                var deliverySuccessOrderGoods = orderGoodsInfoList.Where(p => p.CouponId > 0).ToList();
                if (deliverySuccessOrderGoods.Count > 0)
                {
                    if (deliverySuccessOrderGoods.Count == orderGoodsInfoList.Count)
                    {
                        order.SendCouponStatus = SendCouponStatus.Success;
                    }
                    else
                    {
                        order.SendCouponStatus = SendCouponStatus.Partial;
                    }

                    if (orderExtend.EnableShareProfit)
                    {
                        _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, TuanShareStatus.Waiting);
                    }
                }
                else
                {
                    order.SendCouponStatus = SendCouponStatus.Fail;
                }

                //发券失败订单项
                List<OrderItem> deliveryFailOrderItems = orderItems.Where(g => g.OrderStatus == OrderStatus.DeliveryFailed && (g.RefundOrderId == "" || g.RefundOrderId == null)).ToList();
                try
                {
                    if (deliveryFailOrderItems != null && deliveryFailOrderItems.Any())
                    {
                        string resourceId = "sendCouponFailedAutoRefund_" + order.ID;
                        int expire = 1000;
                        using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
                        {
                            //未取到锁，返回待下一次执行
                            if (!lockResult.GetLockResult())
                                return false;

                            var doResult = DoSendCouponFailedAutoRefund(order, deliveryFailOrderItems, orderItemIds);
                            return doResult.Code == (int)APIResponseCode.Success;
                        }
                    }
                    else
                    {
                        List<object> update = new List<object>(1);
                        update.Add(order);
                        return _commonRepository.Update(update.ToArray());
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("订单{0}发券状态查询任务执行异常:{1}", order.ID, ex);
                    return false;
                }
            }
        }


        /// <summary>
        /// 处理发券失败自动退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="deliveryFailOrderItems"></param>
        /// <returns></returns>
        public ResponseModel<RefundOrder, int> DoSendCouponFailedAutoRefund(Order order, List<OrderItem> deliveryFailOrderItems, List<string> orderItemIds)
        {
            //var orderItemIds = deliveryFailOrderItems.Select(p => p.ID).ToList();
            //查询全部的订单商品
            var orderGoodsInfoList = _orderCommonService.GetOrderGoodsInfosByOrderItemIds(orderItemIds);
            List<OrderItem> canRefundOrderItem = new List<OrderItem>();

            var existRefundItemList = _refundOrderItemRepository.GetRefundOrderItemsByOrderItemIds(orderItemIds);//是否生成退款订单项

            //分页获取所有订单项对应的券数据
            const int pageSize = 10;
            var total = deliveryFailOrderItems.Count;
            var curPage = 1;
            var totalPage = 0;
            if (total % pageSize == 0)
            {
                totalPage = total / pageSize;
            }
            else
            {
                totalPage = (total / pageSize) + 1;
            }

            var allCoupons = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();

            while (curPage <= totalPage)
            {
                var coupons = CouponService.GetCouponListSync(order.MallId, order.UserId, orderItemIds.Skip(pageSize * (curPage - 1)).Take(pageSize).ToList());
                if (coupons != null && coupons.Count > 0)
                {
                    foreach (var couponItem in coupons)
                    {
                        allCoupons.Add(couponItem.Key, couponItem.Value);
                    }
                }
                curPage++;
            }

            foreach (var orderItem in deliveryFailOrderItems)
            {
                //如果存在已发券的订单项，过滤
                if (allCoupons != null && allCoupons.Count > 0 && allCoupons.ContainsKey(orderItem.ID)) continue;

                var itemOrderGoodsInfoList = orderGoodsInfoList.Where(p => p.OrderItemId == orderItem.ID).ToList();
                var refundOrderItem = existRefundItemList.Where(a => a.OrderItemId == orderItem.ID).FirstOrDefault();//是否生成退款订单项

                //去除CouponId>0的订单项,并且没有退款单，才是可以退款的单子
                if (itemOrderGoodsInfoList != null && itemOrderGoodsInfoList.Any(p => p.CouponId > 0) == false && refundOrderItem == null)
                {
                    canRefundOrderItem.Add(orderItem);
                }
            }
            //没有可以退款的单子
            if (canRefundOrderItem == null || canRefundOrderItem.Count <= 0)
            {
                return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success);
            }
            RefundOrder refundOrder = new RefundOrder();
            refundOrder.RefundType = OrderRefundType.System;
            refundOrder.ApplyTime = DateTime.Now;
            refundOrder.PopulateOrderInfo(order);

            //判断退款流程
            if (canRefundOrderItem.Any(o => o.ItemCash > 0))
            {
                refundOrder.RefundFlow = order.PayOrderCreated ? OrderRefundFlow.PayCenter : OrderRefundFlow.TuanManual;
            }
            else
            {
                refundOrder.RefundFlow = OrderRefundFlow.FullScore;
            }

            OrderRefundStatus refundStatus = OrderRefundStatus.None;
            if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
            {
                refundStatus = OrderRefundStatus.AuditSuccess;
            }
            else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
            {
                refundStatus = OrderRefundStatus.Refunded;
            }

            refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
            refundOrder.RefundStatus = refundStatus;
            refundOrder.RefundReason = "发券失败，自动退款";

            if (refundStatus == OrderRefundStatus.AuditSuccess)
            {
                refundOrder.AuditTime = DateTime.Now;
            }
            string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);
            List<RefundOrderItem> refundItemList = new List<RefundOrderItem>();
            List<OrderItemLog> logs = new List<OrderItemLog>();


            //需要返还库存
            int needReturnStock = 0;

            foreach (var orderItem in canRefundOrderItem)
            {
                if (!string.IsNullOrEmpty(orderItem.RefundOrderId))
                {
                    continue;
                }
                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.OrderItemId = orderItem.ID;
                refundOrderItem.RefundOrderId = refundOrderId;
                refundOrderItem.MallId = orderItem.MallId;
                refundItemList.Add(refundOrderItem);

                //退款退积分累加
                refundOrder.Cash += orderItem.ItemCash;
                refundOrder.Score += orderItem.ItemScore;

                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldRefundOrderId = orderItem.RefundOrderId;
                orderItemLog.NewRefundOrderId = refundOrderId;
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                orderItemLog.NewRefundStatus = refundStatus;
                logs.Add(orderItemLog);

                orderItem.RefundOrderId = refundOrderId;
                orderItem.RefundStatus = refundStatus;

                //返还库存加1
                needReturnStock++;
            }
            OrderItemLog orderLog = new OrderItemLog(order);
            orderLog.OldRefundStatus = order.SystemRefundStatus;
            orderLog.NewRefundStatus = refundStatus;
            orderLog.OldRefundOrderId = order.SystemRefundOrderId;
            orderLog.NewRefundOrderId = refundOrderId;
            if (order.CashPayStatus != MoneyPayStatus.Payed)
            {
                orderLog.OldCashPayStatus = order.CashPayStatus;
                orderLog.NewCashPayStatus = MoneyPayStatus.Payed;
            }
            logs.Add(orderLog);

            order.SystemRefundStatus = refundStatus;
            order.SystemRefundOrderId = refundOrderId;

            //计算退款单的回退积分
            if (order.UsedScore > 0 && order.ScoreStatus == OrderResourceStatus.Consumed && refundOrder.Score > 0)
            {
                //退积分状态
                refundOrder.ScoreRefundStatus = OrderResourceStatus.Returning;
            }
            else
            {
                refundOrder.Score = 0;
                //退积分状态
                refundOrder.ScoreRefundStatus = OrderResourceStatus.None;
            }

            #region 写入数据库
            bool insertSuccess = InsertSystemRefundOrder(refundOrder, order, refundItemList, canRefundOrderItem, logs);
            if (insertSuccess)
            {
                //退积分任务
                if (refundOrder.Score > 0)
                {
                    AddReturnScoreTask(refundOrderId);
                }

                //默认创建退款单成功
                bool isCreateRefundOrder = true;
                if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                {
                    var createPayCenterResult = CreatePayCenterRefundOrder(refundOrder);
                    if (createPayCenterResult.Code != (int)APIResponseCode.Success)
                    {
                        isCreateRefundOrder = false;
                    }
                }

                if (isCreateRefundOrder)
                {
                    if (needReturnStock > 0)
                    {
                        //返还团购库存
                        _tuanService.RollbackStock(order.TuanId, needReturnStock, order.ID);

                        //获取订单扩展表
                        var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(order.ID);

                        if (orderExtend != null)
                        {
                            if (orderGoodsInfoList.Any(p => p.CouponId > 0) == false)
                            {
                                //创建营销活动回滚订单任务
                                if (orderExtend.ActivityRuleIds != null && orderExtend.ActivityRuleIds.Count() > 0)
                                {
                                    _tuanService.CreateRollbackActivityOrderAsync(order.TuanId, order.UserId, order.MallId, order.ID);
                                }
                            }
                            //团购用户购买数
                            if (orderExtend.BuyLimitExtend != null)
                            {
                                //全局限购
                                if (orderExtend.BuyLimitExtend.GeneralDeducted)
                                {
                                    _tuanService.CreateRollbackUserBuyLimitTaskAsync(order.TuanId, order.UserId, needReturnStock, order.ID, OrderStatus.Payed);
                                }
                                //每月限购
                                if (orderExtend.BuyLimitExtend.MonthDeducted)
                                {
                                    _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, needReturnStock, order.ID, OrderStatus.Payed, BuyLimitType.Month);
                                }
                                else if (orderExtend.BuyLimitExtend.WeekDeducted)
                                {
                                    _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, needReturnStock, order.ID, OrderStatus.Payed, BuyLimitType.Week);
                                }
                                else if (orderExtend.BuyLimitExtend.DayDeducted)
                                {
                                    _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, needReturnStock, order.ID, OrderStatus.Payed, BuyLimitType.Day);
                                }
                            }
                        }
                    }
                    return ResponseBuilder.Create<RefundOrder>(APIResponseCode.Success);
                }
            }
            #endregion

            return ResponseBuilder.Create<RefundOrder>(APIResponseCode.DBError);
        }


        #region   退款自动审核处理相关

        /// <summary>
        /// 自动审核退款单业务处理
        /// </summary>
        /// <param name="refundNumber"></param>
        /// <param name="refundId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private Raven.Rpc.IContractModel.ResponseModel<int> AutoAuditRefundOrderBusinessProcessing(string refundOrderId, OrderRefundStatus oldStauts, OrderRefundStatus newStauts)
        {
            try
            {
                if (string.IsNullOrEmpty(refundOrderId))
                    return ResponseBuilder.Create(APIResponseCode.RefundOrderIdEmpty);
                var refundOrder = GetRefundOrder(refundOrderId);
                if (refundOrder == null)
                    return ResponseBuilder.Create(APIResponseCode.RefundOrderNotFound);
                if (refundOrder.RefundStatus != oldStauts)
                    return ResponseBuilder.Create(APIResponseCode.InvalidRefundOrderStatus);

                List<OrderItem> orderItems = null;
                Order order = null;
                List<OrderItemLog> logs = new List<OrderItemLog>();
                order = _orderRepository.GetOrder(refundOrder.OrderId);
                if (order == null)
                    return ResponseBuilder.Create(APIResponseCode.OrderNotFound);

                orderItems = _orderItemRepository.GetOrderItemsByRefundOrderId(refundOrder.OrderId, refundOrder.ID);
                if (orderItems == null || orderItems.Count == 0)
                    return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound);

                string content = string.Empty;
                bool isReturnScore = false;
                foreach (var orderItem in orderItems)
                {
                    //走支付中心自动退款流程
                    if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                    {
                        CommitRefund(refundOrder);
                        content = string.Format("{0} 审核成功,提交支付中心退款成功了", "团购系统");
                    }
                    else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        content = string.Format("{0} 审核成功,提交用户中心退积分成功了", "团购系统");
                    }

                    //退还积分
                    if (refundOrder.Score > 0 && !isReturnScore)
                    {
                        isReturnScore = CommitReturnScore(refundOrder);
                    }

                    //todo 如果是系统退款，此处需要更新所有订单项和订单的退款状态
                    OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                    orderItemLog.OldRefundStatus = orderItem.RefundStatus;

                    OrderRefundStatus currentStatus = newStauts;
                    //全积分退款流程，并且退款审核成功
                    if (newStauts == OrderRefundStatus.AuditSuccess && refundOrder.Cash <= 0 && refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        currentStatus = OrderRefundStatus.Refunded;
                    }

                    orderItemLog.NewRefundStatus = currentStatus;
                    orderItemLog.Content = content;
                    orderItem.RefundStatus = currentStatus;

                    RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                    refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
                    refundOrderLog.NewOrderRefundStatus = currentStatus;
                    refundOrderLog.Content = content;
                    //记录积分状态
                    if (refundOrder.Score > 0 && newStauts != OrderRefundStatus.AuditFail)
                    {
                        refundOrderLog.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
                        orderItemLog.OldScoreStatus = orderItem.ScoreStatus;
                        if (isReturnScore == true)
                        {
                            refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.Returned;
                            refundOrder.ScoreRefundStatus = OrderResourceStatus.Returned;
                            if (orderItem.ItemScore > 0)
                            {
                                orderItemLog.NewScoreStatus = OrderResourceStatus.Returned;
                                orderItem.ScoreStatus = OrderResourceStatus.Returned;

                                if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                                {
                                    orderItem.RefundTime = DateTime.Now;
                                    refundOrder.RefundTime = DateTime.Now;
                                }
                            }
                        }
                        else
                        {
                            refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.ReturnFailed;
                            refundOrder.ScoreRefundStatus = OrderResourceStatus.ReturnFailed;
                            if (orderItem.ItemScore > 0)
                            {
                                orderItemLog.NewScoreStatus = OrderResourceStatus.ReturnFailed;
                                orderItem.ScoreStatus = OrderResourceStatus.ReturnFailed;
                            }
                        }
                    }
                    refundOrder.AuditUser = "团购系统";
                    refundOrder.AuditUserId = 1;
                    refundOrder.AuditTime = DateTime.Now;
                    refundOrder.RefundStatus = currentStatus;

                    bool success = RefundSuccessSingleUpdate(orderItem, orderItemLog, refundOrder, refundOrderLog);
                    //全积分退款流程，用户退款删除卡券
                    if (newStauts == OrderRefundStatus.AuditSuccess && refundOrder.RefundFlow == OrderRefundFlow.FullScore && refundOrder.RefundType == OrderRefundType.User)
                    {
                        CouponService.DeleteCouponV2(refundOrder.MallId, refundOrder.UserId, orderItem.ID, refundOrder.AuditUser, refundOrder.AuditUserId);

                    }

                    try
                    {
                        //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                        if (newStauts == OrderRefundStatus.AuditSuccess)
                        {
                            _log.Info("创建OrderShareRefundHandleTaskKey任务");
                            var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(refundOrder.OrderId);
                            DateTime runTime = DateTime.Now.AddMinutes(5);
                            int autoShareHours = 0;
                            if (orderExtend.AutoShareHours > 0)
                            {
                                autoShareHours = orderExtend.AutoShareHours;
                            }
                            Hashtable context = new Hashtable();
                            context.Add("mallId", order.MallId);
                            context.Add("orderid", order.ID);
                            //先创建任务
                            _taskCenter.CreateTask(new TaskInfo
                            {
                                Id = refundOrder.ID,
                                Key = TaskConstant.OrderShareRefundHandleTaskKey,
                                Context = context,
                                CustomRunTime = runTime.AddHours(autoShareHours)
                            });
                        }
                    }
                    catch
                    { }

                }
                if(isReturnScore && refundOrder.RefundFlow == OrderRefundFlow.FullScore && refundOrder.RefundType == OrderRefundType.User)
                {
                    // 如果是全积分
                    AddTuanRefundMQ(refundOrder);
                }
                    //if (success)
                    //    return ResponseBuilder.Create(APIResponseCode.Success);

                    //else
                    //    return ResponseBuilder.Create(APIResponseCode.DBError);

                
                return ResponseBuilder.Create(APIResponseCode.Success);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return ResponseBuilder.Create(APIResponseCode.Fail);
            }
        }


        private bool RefundSuccessSingleUpdate(OrderItem orderItem, OrderItemLog orderItemLog, RefundOrder refundOrder, RefundOrderLog refundOrderLog)
        {
            try
            {
                List<object> insert = new List<object>();

                if (orderItemLog != null)
                {
                    insert.Add(orderItemLog);
                }

                if (refundOrderLog != null)
                {
                    insert.Add(refundOrderLog);
                }

                List<object> update = new List<object>();
                update.Add(refundOrder);
                if (orderItem != null)
                    update.Add(orderItem);
                return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// 提交退还积分
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        private bool CommitReturnScore(RefundOrder refundOrder)
        {
            bool isDeductScore = false;

            OrderResourceStatus[] allowRefundStatus = { OrderResourceStatus.ReturnFailed, OrderResourceStatus.Returning, OrderResourceStatus.WaitReturn, OrderResourceStatus.None };
            if (refundOrder.Score > 0)
            {
                if (refundOrder.ScoreRefundStatus == OrderResourceStatus.Returned)
                {
                    isDeductScore = true;
                }
                else if (allowRefundStatus.Contains(refundOrder.ScoreRefundStatus))
                {
                    var i = 0;
                    do
                    {
                        i++;
                        try
                        {
                            //var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest
                            //{
                            //    MallID = refundOrder.MallId,
                            //    Bonus = Convert.ToDouble(refundOrder.Score),
                            //    UserID = refundOrder.UserId,
                            //    BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu_Return,
                            //    BonusTime = DateTime.Now,
                            //    RefID = refundOrder.ID,
                            //    Reason = "积分抵团购退还",
                            //};
                            var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
                            {
                                MallID = refundOrder.MallId,
                                Bonus = Convert.ToDouble(refundOrder.Score),
                                UserID = refundOrder.UserId,
                                BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu,
                                //BonusTime = DateTime.Now,
                                RefID = refundOrder.OrderId,
                                Reason = "积分抵团购返还[回滚]",
                                RollBackRefID = refundOrder.ID
                            };
                            //退还积分接口
                            //var bonusResponse = ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonus(bonusRequest);
                            var bonusResponse = ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevoke(bonusRevokeRequest);
                            if (bonusResponse.Code == CodeEnum.Success.GetValue() || bonusResponse.Code == CodeEnum.RepeatSubmit.GetValue())
                            {
                                isDeductScore = true;
                                break;
                            }
                        }
                        catch (Exception ex)
                        {
                            isDeductScore = false;
                        }
                    } while (i < 2);
                }
            }
            return isDeductScore;
        }

        #endregion


        #region 团购分账



        /// <summary>
        /// 分账明细券使用状态查询任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool OnShareDetailCouponStatusTask(TaskRunInfo message)
        {
            if (message.RetryCount > 5)
                return true;

            APIResponseCode code = APIResponseCode.Success;
            //获取订单号
            var orderId = message.Context["orderid"].ToString();

            code = DoQueryShareDetailCouponStatusProcess(orderId);
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 执行查询分账明细券使用状态处理任务
        /// </summary>
        /// <param name="detailId"></param>
        /// <returns></returns>
        public APIResponseCode DoQueryShareDetailCouponStatusProcess(string orderId)
        {
            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return APIResponseCode.OrderNotFound;
            var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(orderId);

            if (orderExtend == null || !orderExtend.EnableShareProfit)
                return APIResponseCode.OrderNotFound;

            //获取全部订单项
            var orderItems = _orderCommonService.GetOrderItemsByOrderId(orderId);
            if (orderItems == null || orderItems.Count == 0)
                return APIResponseCode.OrderItemNotFound;

            var tuan = _tuanRep.GetTuanSync(order.MallId, order.TuanId);

            //获取订单下全部订单项
            var orderItemList = _orderItemRepository.GetOrderItemsByOrderId(order.ID);

            //资源Id
            string resourceId = string.Format("sharedetailcouponstatus_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }

                //获取券分账明细
                var shareDetailList = _tuanShareDetailRepository.GetListByTuanOrderIdSync(order.MallId, order.ID);
                if (shareDetailList == null || shareDetailList.Count <= 0)
                {
                    return APIResponseCode.TuanGoodsInfoNotFound;
                }
                //如果调用卡券服务失败，则直接返回，待下一次执行
                var orginCoupons = CouponService.GetCouponListSync(order.MallId, order.UserId, orderItems.Select(x => x.ID).ToList());
                if (orginCoupons == null || orginCoupons.Count <= 0)
                    return APIResponseCode.TuanGoodsInfoNotFound;

                foreach (var itemDetail in shareDetailList)
                {

                    if (itemDetail.ShareStatus == TuanShareStatus.Sharing || itemDetail.ShareStatus == TuanShareStatus.Success || itemDetail.ShareStatus == TuanShareStatus.NotNeedShare)
                    {
                        continue;
                    }
                    if (!orginCoupons.ContainsKey(itemDetail.TuanOrderItemId)) continue;
                    //找到订单项下边的所有券列表
                    var couponList = orginCoupons[itemDetail.TuanOrderItemId];
                    if (couponList == null || couponList.Count <= 0) continue;
                    var couponInfo = couponList.Where(x => x.CouponID == itemDetail.CouponId).FirstOrDefault();


                    if (couponInfo == null) continue;

                    var currentOrderItem = orderItemList.Where(p => p.ID == itemDetail.TuanOrderItemId).FirstOrDefault();

                    var tuanCouponUseStatus = GetTuanCouponUseStatus(couponInfo.UseState);
                    //获取本订单项下所有的分账明细
                    var currentOrderItemShareDetailList = shareDetailList.Where(p => p.TuanOrderItemId == itemDetail.TuanOrderItemId).ToList();
                    var tuanShareStatus = GetTuanShareStatus(couponInfo.UseState, tuan, currentOrderItem, currentOrderItemShareDetailList);
                    if (tuanCouponUseStatus == itemDetail.CouponStatus && tuanShareStatus == itemDetail.ShareStatus)
                    {
                        continue;
                    }
                    itemDetail.CouponStatus = tuanCouponUseStatus;
                    itemDetail.ShareStatus = tuanShareStatus;
                    itemDetail.UpdateTime = DateTime.Now;
                    _tuanShareDetailRepository.InsertOrUpdateSync(itemDetail);
                }


                if (shareDetailList.Any(p => p.ShareStatus == TuanShareStatus.Sharing))
                {
                    return APIResponseCode.NotShareFinalState;
                }

                #region 处理订单分账状态

                if (orderExtend.ShareStatus == TuanShareStatus.Success || orderExtend.ShareStatus == TuanShareStatus.NotNeedShare)
                {
                    return APIResponseCode.Success;
                }

                //不许退款
                if (!tuan.CanRefund && !tuan.ExpireAutoRefund)
                {
                    //存在分账成功的
                    if (shareDetailList.Any(p => p.ShareStatus == TuanShareStatus.Success))
                    {
                        //1:部分券分账完成，其余券全部过期
                        if (shareDetailList.Where(p => p.ShareStatus == TuanShareStatus.Waiting || p.ShareStatus == TuanShareStatus.NotNeedShare).All(x => x.CouponStatus == TuanCouponUseStatus.Expire))
                        {
                            orderExtend.ShareStatus = TuanShareStatus.Success;
                            _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                        }
                    }
                    else
                    {
                        // 2.不存在分账中的，并且券全部过期，无需分账
                        if (orginCoupons.All(p => p.Value.All(x => x.UseState == UseCouponState.Expire)))
                        {
                            orderExtend.ShareStatus = TuanShareStatus.NotNeedShare;
                            _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                        }
                    }
                }
                else
                {
                    //存在分账成功的
                    if (shareDetailList.Any(p => p.ShareStatus == TuanShareStatus.Success))
                    {

                        //部分券分账完成，其余券全部过期或者退款
                        //获取没有分账完成的项
                        var notSharedList = shareDetailList.Where(p => p.ShareStatus != TuanShareStatus.Success).ToList();
                        if (notSharedList.Any())
                        {
                            //去重,获取未分账完成的订单项Id，
                            var orderItemIdlist = notSharedList.Select(p => p.TuanOrderItemId).Distinct().ToList();
                            //获取非退款完成的订单项
                            var notFinalStateOrderItemList = orderItemList.Where(x => orderItemIdlist.Contains(x.ID) && x.RefundStatus != OrderRefundStatus.Refunded && x.RefundStatus != OrderRefundStatus.AuditSuccess);

                            if (notFinalStateOrderItemList.Any())
                            {
                                var notFinalStateShareDetailList = notSharedList.Where(p => notFinalStateOrderItemList.Select(t => t.ID).Contains(p.TuanOrderItemId));

                                if (notFinalStateShareDetailList.Any() && notFinalStateShareDetailList.All(p => p.CouponStatus == TuanCouponUseStatus.Expire))
                                {
                                    orderExtend.ShareStatus = TuanShareStatus.Success;
                                    _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                                }
                            }
                            else
                            {
                                //分账完成，其余退款完成
                                orderExtend.ShareStatus = TuanShareStatus.Success;
                                _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                            }
                        }
                        else
                        {
                            orderExtend.ShareStatus = TuanShareStatus.Success;
                            _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                        }
                    }
                    else
                    {
                        //全部退款，无需分账
                        if (orderItemList.All(p => p.RefundStatus == OrderRefundStatus.Refunded || p.RefundStatus == OrderRefundStatus.AuditSuccess))
                        {
                            orderExtend.ShareStatus = TuanShareStatus.NotNeedShare;
                            _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                        }
                        else
                        {
                            //券全部过期
                            if (shareDetailList.Where(p => p.ShareStatus == TuanShareStatus.Waiting || p.ShareStatus == TuanShareStatus.NotNeedShare).All(x => x.CouponStatus == TuanCouponUseStatus.Expire))
                            {
                                orderExtend.ShareStatus = TuanShareStatus.NotNeedShare;
                                _orderCommonService.UpdateOrderExtendShareStatusSync(order.ID, orderExtend.ShareStatus);
                            }
                        }
                    }
                }

                #endregion

                return APIResponseCode.Success;
            }
        }




        /// <summary>
        /// 卡券过期订单分账任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool OnOrderShareRefundHandleTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;

            APIResponseCode code = APIResponseCode.Success;

            var orderId = message.Context["orderid"].ToString();
            code = DoOrderShareRefundHandle(orderId);
            _log.Info("卡券过期订单分账任务:" + code);
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 处理卡券过期订单分账业务
        /// </summary>
        /// <param name="detailId"></param>
        /// <returns></returns>
        public APIResponseCode DoOrderShareRefundHandle(string orderId)
        {
            _log.Info("进入卡券过期订单分账业务");
            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return APIResponseCode.OrderNotFound;
            //获取全部订单项
            var orderItems = _orderCommonService.GetOrderItemsByOrderId(orderId);
            if (orderItems == null || orderItems.Count == 0)
                return APIResponseCode.OrderItemNotFound;

            var orderExtend = _orderCommonService.GetOrderExtendByOrderIdSync(orderId);

            if (orderExtend == null)
                return APIResponseCode.OrderNotFound;

            //资源Id
            string resourceId = string.Format("sharerefund_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }
                bool isAllFinalState = true;
                //获取券分账明细
                var shareDetailList = _tuanShareDetailRepository.GetListByTuanOrderIdSync(order.MallId, order.ID);

                var notFinalStateShareDetailList = shareDetailList.Where(p => p.ShareStatus == TuanShareStatus.Waiting || p.ShareStatus == TuanShareStatus.CreateFailed).ToList();
                if (notFinalStateShareDetailList != null && notFinalStateShareDetailList.Count > 0)
                {
                    //如果调用卡券服务失败，则直接返回，待下一次执行
                    var orginCoupons = CouponService.GetCouponListSync(order.MallId, order.UserId, notFinalStateShareDetailList.Select(x => x.TuanOrderItemId).Distinct().ToList());
                    if (orginCoupons == null)
                        return APIResponseCode.TuanGoodsInfoNotFound;

                    foreach (var itemDetail in notFinalStateShareDetailList)
                    {
                        var currentOrderItem = orderItems.Where(p => p.ID == itemDetail.TuanOrderItemId).FirstOrDefault();
                        if (currentOrderItem != null && (currentOrderItem.RefundStatus == OrderRefundStatus.Refunded || currentOrderItem.RefundStatus == OrderRefundStatus.AuditSuccess))
                        {
                            continue;
                        }
                        if (!orginCoupons.ContainsKey(itemDetail.TuanOrderItemId)) continue;
                        //找到订单项下边的所有券列表
                        var couponItemList = orginCoupons[itemDetail.TuanOrderItemId];
                        var couponDetail = couponItemList.Where(p => p.CouponID == itemDetail.CouponId).FirstOrDefault();
                        if (couponDetail == null || (couponDetail.UseState != UseCouponState.Expire && couponDetail.UseState != UseCouponState.Abandoned && couponDetail.UseState != UseCouponState.GroupbuyCancel))
                        {
                            isAllFinalState = false;
                            break;
                        }
                    }
                }

                //如果券状态不是终结状态，则终结此次任务
                if (!isAllFinalState)
                {
                    return APIResponseCode.NotShareFinalState;
                }
                //支付中心抽佣支付账号Id
                long mallCommissionMchId = 0;

                //是否继续执行下一步
                bool isExecuteNextStep = true;

                //如果不存在商场抽佣，则终结
                bool isExistCommission = shareDetailList.Any(p => p.MallCommissionAmount > 0 && p.MallCommissionRate > 0 && p.VerificationType == CouponVerificationType.ShopVerification
                 && (p.ShareStatus == TuanShareStatus.Success || p.ShareStatus == TuanShareStatus.Sharing));

                //存在商场需要抽佣得
                if (isExistCommission)
                {
                    var shareOrderList = _tuanShareOrderRepository.GetListByTuanOrderIdSync(order.MallId, order.ID);

                    var commissionShareOrder = shareOrderList.Where(p => p.ShareType == TuanShareType.Commission).FirstOrDefault();
                    if (commissionShareOrder == null || commissionShareOrder.ShareStatus == TuanShareStatus.CreateFailed)
                    {
                        //获取团购全局配置
                        var globalConfig = _orderCommonService.GetGlobalConfigSync(order.MallId);
                        if (globalConfig != null && globalConfig.SharingConfig != null)
                        {
                            mallCommissionMchId = globalConfig.SharingConfig.MallCommissionMchId;
                        }
                        if (mallCommissionMchId <= 0)
                        {
                            return APIResponseCode.ShareFailed;
                        }

                        long commissionAmount = shareDetailList.Where(p => p.MallCommissionAmount > 0 && p.MallCommissionRate > 0 && p.VerificationType == CouponVerificationType.ShopVerification
                           && (p.ShareStatus == TuanShareStatus.Sharing || p.ShareStatus == TuanShareStatus.Success)).Select(x => x.MallCommissionAmount).Sum();
                        if (commissionAmount > 0)
                        {

                            if (commissionShareOrder == null)
                            {
                                commissionShareOrder = new TuanShareOrder()
                                {
                                    ID = IdBuilder.CreateTuanShareOrderId(order.UserId),
                                    TuanId = order.TuanId,
                                    ShareAmount = commissionAmount,
                                    ShareType = TuanShareType.Commission,
                                    CreateTime = DateTime.Now,
                                    ShopId = 0,
                                    ShareStatus = TuanShareStatus.Waiting,
                                    TuanOrderId = order.ID,
                                    MallId = order.MallId,
                                    MchId = mallCommissionMchId
                                };
                            }

                            AsyncShareOrderRequest request = new AsyncShareOrderRequest()
                            {
                                SharingDataExtend = new AsyncSharingDataExtend() { },
                                PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan
                            };
                            request.MallId = order.MallId;
                            request.OrderNo = order.ID;

                            request.MchId = mallCommissionMchId;

                            request.SharingDataExtend.SharingData = new List<SharingData>();
                            //添加抽佣账号
                            request.SharingDataExtend.SharingData.Add(new SharingData()
                            {
                                Amount = Convert.ToDecimal(commissionAmount * 0.01),
                                Type = PayCenter.Enum.Std.ProfitShareType.Commission,
                                Description = ProfitShareType.Commission.GetDesc() ?? "商场抽佣",
                                MchId = mallCommissionMchId,
                                ShopId = 0,
                                ShareOrderNo = commissionShareOrder.ID
                            });

                            var res = PayCenter.Client.PayService.Instance.AsyncCreateShareOrder(request);

                            if (res.Code == 1 && res.Data != null && res.Data.IsSuccess && res.Data.ShareOrderList != null && res.Data.ShareOrderList.Count > 0)
                            {
                                string payShareOrderId = res.Data.ShareOrderList.FirstOrDefault(p => p.OrderNo == commissionShareOrder.ID)?.PayShareOrderId ?? "";
                                commissionShareOrder.PayShareOrderId = payShareOrderId;
                                commissionShareOrder.ShareStatus = TuanShareStatus.Sharing;
                            }
                            else
                            {
                                commissionShareOrder.ErrMsg = $"{res.Code}:{res.Message}";
                                commissionShareOrder.ShareStatus = TuanShareStatus.CreateFailed;
                                isExecuteNextStep = false;
                            }
                            commissionShareOrder.UpdateTime = DateTime.Now;
                            _tuanShareOrderRepository.InsertOrUpdateSync(commissionShareOrder, true);
                        }
                    }
                }
                if (isExecuteNextStep&& orderExtend.EnableShareProfit && orderExtend.FreezeStatus != FundFreezeStatus.UnFreezing && orderExtend.FreezeStatus != FundFreezeStatus.UnFreezed)
                {

                    //TODO是否每次都要换团购完结分账单
                    string tuanFinishShareOrderId = IdBuilder.CreateTuanFinishShareOrderId(order.UserId);
                    var finishRequest = new SharingFinishOrderRequest()
                    {

                        MallId = order.MallId,
                        OrderNo = order.ID,
                        SharingOrderNo = tuanFinishShareOrderId,
                        Description = "团购解冻",
                        PayTarget = (int)Mc.PayCenter.Enum.Std.PayApp.Tuan
                    };
                    //调用完结分账接口
                    var resFinish = PayCenter.Client.PayService.Instance.SharingFinishOrder(finishRequest);

                    if (resFinish.Code == 1 && resFinish.Data != null && !string.IsNullOrEmpty(resFinish.Data.PayFinishSharingOrderId))
                    {
                        orderExtend.PayFinishShareOrderId = resFinish.Data.PayFinishSharingOrderId;
                        orderExtend.FreezeStatus = FundFreezeStatus.UnFreezing;
                        orderExtend.TuanFinishShareOrderId = tuanFinishShareOrderId;
                        _orderCommonService.UpdateUnFreezeInfo(orderExtend);
                        return APIResponseCode.Success;
                    }
                    else
                    {
                        orderExtend.TuanFinishShareOrderId = tuanFinishShareOrderId;
                        _orderCommonService.UpdateUnFreezeInfo(orderExtend);
                        return APIResponseCode.ShareFailed;
                    }
                }
                return APIResponseCode.Success;
            }
        }


        /// <summary>
        /// 根据券使用状态获取团购券的状态
        /// </summary>
        /// <param name="useCouponState"></param>
        /// <returns></returns>
        private TuanCouponUseStatus GetTuanCouponUseStatus(UseCouponState useCouponState)
        {
            TuanCouponUseStatus tuanCouponUseStatus = TuanCouponUseStatus.Normal;

            switch (useCouponState)
            {

                case UseCouponState.Expire:
                    tuanCouponUseStatus = TuanCouponUseStatus.Expire; break;
                case UseCouponState.Used:
                    tuanCouponUseStatus = TuanCouponUseStatus.Used; break;
                case UseCouponState.Abandoned:
                    tuanCouponUseStatus = TuanCouponUseStatus.Abandoned; break;
                case UseCouponState.GroupbuyCancel:
                    tuanCouponUseStatus = TuanCouponUseStatus.GroupbuyCancel; break;

                default:
                    tuanCouponUseStatus = TuanCouponUseStatus.Normal; break;
            }
            return tuanCouponUseStatus;
        }

        /// <summary>
        /// 获取团购分账
        /// </summary>
        /// <param name="useCouponState"></param>
        /// <param name="tuan"></param>
        /// <returns></returns>
        private TuanShareStatus GetTuanShareStatus(UseCouponState useCouponState, TuanOffer tuan, OrderItem orderItem, List<TuanShareDetail> orderItemShareDetailLsit)
        {
            TuanShareStatus status = TuanShareStatus.Waiting;

            switch (useCouponState)
            {
                case UseCouponState.Expire:

                    if (!tuan.ExpireAutoRefund)
                    {
                        status = TuanShareStatus.NotNeedShare;
                    }
                    else
                    {
                        if (orderItem != null && (orderItem.RefundStatus == OrderRefundStatus.Refunded || orderItem.RefundStatus == OrderRefundStatus.AuditSuccess))
                        {
                            status = TuanShareStatus.NotNeedShare;
                        }
                        else
                        {
                            status = TuanShareStatus.NotNeedShare;
                        }
                    }
                    break;
                case UseCouponState.Used:
                    status = TuanShareStatus.Waiting; break;
                case UseCouponState.Abandoned:
                    status = TuanShareStatus.NotNeedShare; break;
                case UseCouponState.GroupbuyCancel:
                    status = TuanShareStatus.NotNeedShare; break;

                case UseCouponState.Normal:
                    if (orderItem != null && (orderItem.RefundStatus == OrderRefundStatus.Refunded || orderItem.RefundStatus == OrderRefundStatus.AuditSuccess))
                    {
                        status = TuanShareStatus.NotNeedShare;
                    }
                    else
                    {
                        status = TuanShareStatus.Waiting;
                    }
                    break;

                default:
                    status = TuanShareStatus.Waiting; break;
            }
            return status;
        }



        #endregion
    }
}
