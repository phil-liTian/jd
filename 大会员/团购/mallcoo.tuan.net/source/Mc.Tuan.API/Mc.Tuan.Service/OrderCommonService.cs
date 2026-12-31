using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponCenter.Enum;
using Mc.PayCenter.Enum.Std;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Collections;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(IOrderCommonService))]
    public class OrderCommonService : IOrderCommonService
    {
        IOrderItemRepository _orderItemRepository = null;
        IOrderGoodsInfoRepository _orderGoodsInfoRepository = null;
        IOrderRepository _orderRepository = null;
        ICommonRepository _commonRepository = null;
        ITuanService _tuanService = null;
        IOrderExtendRepository _orderExtendRepository = null;
        ITuanRepository _tuanRepository = null;
        IOrderRecordRepository _orderRecordRepository = null;

        IGroupFoundRepository _groupFoundRepository = null;
        IGroupItemRepository _groupItemRepository = null;

        IDeliveryCouponRecordRepository _batchDeliveryCouponRecordRep = null;

        ITuanShareDetailRepository _tuanShareDetailRepository = null;


        private IDistributedCache distributedCache = null;


        IGoodsInfoRepository _goodsInfoRepository = null;
        IGlobalConfigRepository _globalConfigRepository = null;

        Log _log = null;
        TaskCenter _taskCenter = null;


        private static string MarketRouteKey = "tuan_automatemarket";

        //单次发放卡券最大限制
        readonly int SingleDeliveryCouponMaxLimit = 20;

        public OrderCommonService()
        {
            _log = new Log("OrderCommonService");

            _orderItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderItemRepository>();
            _orderGoodsInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderGoodsInfoRepository>();
            _orderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRepository>();
            _commonRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICommonRepository>();
            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
            _orderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderExtendRepository>();
            _tuanRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _orderRecordRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderRecordRepository>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _taskCenter.OnTaskRun(TaskConstant.DeliveryCouponTaskKey, OnDeliveryCouponTask);
            _taskCenter.OnTaskRun(TaskConstant.DeleteCouponTaskKey, OnDeleteCouponTask);
            _taskCenter.OnTaskRun(TaskConstant.RollbackStockTaskKey, OnRollbackStockTask);
            _taskCenter.OnTaskRun(TaskConstant.RollbackUserBuyCountTaskKey, OnRollbackUserBuyCountTask);
            _taskCenter.OnTaskRun(TaskConstant.ExpireOrderTaskKey, OnExpireOrderTask);
            _taskCenter.OnTaskRun(TaskConstant.ExpireFlushOrderTaskKey, OnExpireOrderTask);
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            _taskCenter.OnTaskRun(TaskConstant.AutomatemarketTaskKey, OnAutomatemarketTask);

            _groupItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupItemRepository>();
            _groupFoundRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupFoundRepository>();


            _tuanShareDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanShareDetailRepository>();

            _goodsInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGoodsInfoRepository>();
            _globalConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGlobalConfigRepository>();


            _taskCenter.OnTaskRun(TaskConstant.OfferedGroupSucceedTaskKey, OnOfferedGroupTask);
            _taskCenter.OnTaskRun(TaskConstant.RollbackOfferedNumberTaskKey, OnRollbackOfferedNumberTask);
            _taskCenter.OnTaskRun(TaskConstant.ClosedOrderAtOnceTaskKey, OnClosedOrderAtOnceTask);

            _taskCenter.OnTaskRun(TaskConstant.OfferedGroupFailTaskKey, OnOfferedGroupFailTask);
            //_taskCenter.OnTaskRun(TaskConstant.EnoughPeopleToFoundGroupTaskKey, OnEnoughPeopleGroupTask);

            _taskCenter.OnTaskRun(TaskConstant.RollbackActivityBuyCountTaskKey, OnRollbackActivityBuyCountTask);
            //批次发券任务
            _taskCenter.OnTaskRun(TaskConstant.BatchDeliveryCouponTaskKey, OnBatchDeliveryCouponTask);

            //订单项卡券发放状态查询任务
            _taskCenter.OnTaskRun(TaskConstant.CouponDeliveryStatusTaskKey, OnCouponDeliveryStatusTask);

            _taskCenter.OnTaskRun(TaskConstant.RollbackCyclicBuyCountTaskKey, OnRollbackCyclicUserBuyCountTask);

            _batchDeliveryCouponRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<IDeliveryCouponRecordRepository>();

        }







        public Order GetOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return _orderRepository.GetOrder(orderId);
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<Order> GetOrderAsync(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return await _orderRepository.GetOrderAsync(orderId);
        }
        /// <summary>
        /// 根据订单号查询订单详情(异步)
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetOrderItems(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return await _orderItemRepository.GetOrderItemsByOrderIdAsync(orderId);
        }

        /// <summary>
        /// 根据订单号查询订单详情(同步)
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderItem> GetOrderItemsByOrderId(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return _orderItemRepository.GetOrderItemsByOrderId(orderId);
        }



        public async Task<List<OrderItem>> GetOrderItemsByRefundOrderIdAsync(string orderId, string refundOrderId)
        {
            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(refundOrderId))
                return null;
            return await _orderItemRepository.GetOrderItemsByRefundOrderIdAsync(orderId, refundOrderId);
        }

        #region 订单扩展表相关操作


        /// <summary>
        /// 获取订单扩展表（异步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<Entity.Tuan.OrderExtend> GetOrderExtendAsync(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return await _orderExtendRepository.GetById(orderId);
        }

        /// <summary>
        /// 获取订单扩展表（同步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Entity.Tuan.OrderExtend GetOrderExtendByOrderIdSync(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            return _orderExtendRepository.GetByIdSync(orderId);
        }

        /// <summary>
        /// 同步设置订单扩展表分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        public void UpdateOrderExtendShareStatusSync(string orderId, TuanShareStatus status)
        {
            _orderExtendRepository.UpdateOrderShareStatusSync(orderId, status);
        }

        /// <summary>
        /// 变更解冻信息字段
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public void UpdateUnFreezeInfo(OrderExtend orderExtend)
        {
            _orderExtendRepository.UpdateUnFreezeInfo(orderExtend);
        }

        #endregion




        /// <summary>
        /// 异步获取订单商品详情
        /// </summary>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        public async Task<List<OrderGoodsInfo>> GetOrderGoodsInfosByOrderItemIdsAsync(List<string> orderItemIds)
        {
            return await _orderGoodsInfoRepository.GetGoodsInfosByOrderItemIdsAsync(orderItemIds);
        }


        /// <summary>
        /// 获取订单商品详情
        /// </summary>
        /// <param name="orderItemIds"></param>
        /// <returns></returns>
        public List<OrderGoodsInfo> GetOrderGoodsInfosByOrderItemIds(List<string> orderItemIds)
        {
            return _orderGoodsInfoRepository.GetGoodsInfosByOrderItemIds(orderItemIds);
        }

        /// <summary>
        /// 回滚券库存
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="stock"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public bool RollbackTuanStock(long tuanId, int stock, string orderId)
        {
            var rollbackResult = _tuanService.RollbackStock(tuanId, stock, orderId);
            return rollbackResult.Code == (int)APIResponseCode.Success;
        }

        /// <summary>
        /// 根据订单号Id获取
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<BatchDeliveryCouponRecord> GetDeliveryCouponRecordsByOrderId(string orderId)
        {
            return _batchDeliveryCouponRecordRep.GetListByOrderIdSync(orderId);
        }

        /// <summary>
        /// 获取团购全局配置（异步）
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<GlobalConfig> GetGlobalConfigAsync(long mallId)
        {
            if (mallId <= 0)
                return null;
            return await _globalConfigRepository.GetGlobalConfig(mallId);
        }

        /// <summary>
        /// 获取团购全局配置（同步）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public GlobalConfig GetGlobalConfigSync(long mallId)
        {
            if (mallId <= 0)
                return null;
            return _globalConfigRepository.GetGlobalConfigSync(mallId);
        }


        /// <summary>
        /// 为订单发券
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        APIResponseCode DeliveryCoupon(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return APIResponseCode.OrderIdEmpty;
            //List<string> caclTime=new List<string>();
            //caclTime.Add($"Get OrderItemIds Step0:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(orderId);
            //caclTime.Add($"Get OrderItemIds Step1:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            if (orderItems == null || orderItems.Count == 0)
                return APIResponseCode.OrderItemNotFound;

            //允许发券的状态列表
            var allowDeliveryStateList = new OrderStatus[] { OrderStatus.Payed, OrderStatus.Delivering };
            List<OrderItem> toDeliveryItems = orderItems.Where(o => allowDeliveryStateList.Contains(o.OrderStatus)).ToList();
            if (toDeliveryItems.Count == 0)
                return APIResponseCode.Success;
            List<string> itemIds = toDeliveryItems.Select(o => o.ID).ToList();
            //caclTime.Add($"Get GetGoodsInfosByOrderItemIds Step0:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            List<OrderGoodsInfo> goodsInfoList = _orderGoodsInfoRepository.GetGoodsInfosByOrderItemIds(itemIds);
            //caclTime.Add($"Get GetGoodsInfosByOrderItemIds Step1:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            if (goodsInfoList == null || goodsInfoList.Count == 0)
                return APIResponseCode.NoGoodsInfos;
            List<OrderItem> deliveriedItems = new List<OrderItem>();
            string resourceId = GetDeliveryResourceId(orderId);
            int expire = toDeliveryItems.Count * 100;//锁过期时间
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }
                foreach (var toDeliveryItem in toDeliveryItems)
                {
                    List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.Where(g => g.OrderItemId == toDeliveryItem.ID).ToList();

                    if (toDeliveryGoodsList != null && toDeliveryGoodsList.Count > 0)
                    {
                        //添加批次放券任务
                        AddBatchDeliveryCouponTask(toDeliveryItem, toDeliveryGoodsList);
                    }
                }
                return APIResponseCode.Success;
            }
        }

        /// <summary>
        /// 过期订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        APIResponseCode ExpireOrder(Order order, string reason, OrderStatus orderStatus = OrderStatus.Expire)
        {
            string resourceId = string.Format("exp_{0}", order.ID);
            int lockExpire = 1000;
            int deductStock = order.BuyCount;
            bool isGroupOrder = false;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }
                List<OrderItemLog> logs = new List<OrderItemLog>();
                OrderItemLog orderLog = new OrderItemLog();
                orderLog.OrderId = order.ID;
                orderLog.Time = DateTime.Now;
                orderLog.OldOrderStatus = order.OrderStatus;
                orderLog.NewOrderStatus = orderStatus;
                orderLog.Content = reason;
                orderLog.Version = order.Version + 1;
                if (orderStatus == OrderStatus.ScoreDeductFailed)
                {
                    orderLog.OldScoreStatus = order.ScoreStatus;
                    orderLog.NewScoreStatus = OrderResourceStatus.ConsumeFailed;
                    order.ScoreStatus = OrderResourceStatus.ConsumeFailed;
                }
                else if (orderStatus == OrderStatus.GroupExpire)
                {
                    orderLog.OldGroupStatus = order.GroupStatus;
                    orderLog.NewGroupStatus = GroupStatus.SpellFailed;
                }

                logs.Add(orderLog);
                order.OrderStatus = orderStatus;

                bool isNeedRollBackOfferedNumber = false;

                if (order.TuanType == TuanType.Group && order.GroupId > 0)
                {
                    //获取拼团信息
                    var groupInfo = _groupFoundRepository.GetGroupFoundSync(order.MallId, order.TuanId, order.GroupId);
                    if (groupInfo == null)
                    {
                        return APIResponseCode.GroupIsNotExist;
                    }
                    isGroupOrder = true;
                    order.GroupStatus = GroupStatus.None;
                    //拼团处于拼单中需回滚参团人数
                    if (groupInfo.GroupStatus == GroupStatus.Spelling)
                    {
                        isNeedRollBackOfferedNumber = true;
                    }

                    if (order.UserId == groupInfo.UserId)
                    {
                        deductStock = deductStock + groupInfo.GroupPeopleNumber - 1;
                    }
                    else
                    {
                        deductStock = deductStock - 1;
                    }
                }
                List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(order.ID);
                if (orderItems == null || orderItems.Count == 0)
                    return APIResponseCode.OrderItemNotFound;
                foreach (var orderItem in orderItems)
                {
                    OrderItemLog itemLog = new OrderItemLog();
                    itemLog.OrderId = orderItem.OrderId;
                    itemLog.OrderItemId = orderItem.ID;
                    itemLog.Time = DateTime.Now;
                    itemLog.OldOrderStatus = orderItem.OrderStatus;
                    itemLog.NewOrderStatus = orderStatus;
                    itemLog.Content = reason;
                    itemLog.Version = orderItem.Version + 1;
                    itemLog.OldScoreStatus = orderItem.ScoreStatus;
                    itemLog.NewScoreStatus = OrderResourceStatus.ConsumeFailed;
                    logs.Add(itemLog);
                    orderItem.OrderStatus = orderStatus;
                    orderItem.ScoreStatus = OrderResourceStatus.ConsumeFailed;
                }
                bool success = UpdateOrderExpire(order, orderItems, logs);
                if (success)
                {
                    //获取订单扩展表
                    var orderExtend = _orderExtendRepository.GetByIdSync(order.ID);
                    if (deductStock > 0)
                    {
                        _tuanService.CreateRollbackStockTaskAsync(order.TuanId, deductStock, order.ID, orderStatus);
                    }
                    //团购用户购买数
                    if (orderExtend != null && orderExtend.BuyLimitExtend != null)
                    {
                        //全局限购
                        if (orderExtend.BuyLimitExtend.GeneralDeducted)
                        {
                            _tuanService.CreateRollbackUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, orderStatus);
                        }
                        //每月限购
                        if (orderExtend.BuyLimitExtend.MonthDeducted)
                        {
                            _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, orderStatus, BuyLimitType.Month);
                        }
                        else if (orderExtend.BuyLimitExtend.WeekDeducted)
                        {
                            _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, orderStatus, BuyLimitType.Week);
                        }
                        else if (orderExtend.BuyLimitExtend.DayDeducted)
                        {
                            _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, orderStatus, BuyLimitType.Day);
                        }
                    }

                    //拼团订单回滚参团人数(拼团已过期不需回滚参团人数)
                    if (isNeedRollBackOfferedNumber)
                    {
                        _tuanService.CreateRollbackOfferedNumberTaskAsync(order.GroupId, order.ID, orderStatus);
                    }
                    //回滚拼团参团人数任务
                    if (isGroupOrder)
                    {
                        _tuanService.CreateOfferedGroupFailedTaskAsync(order.GroupId, order.TuanId, order.ID, order.MallId);
                    }

                    //创建营销活动回滚订单任务
                    if (orderExtend != null && orderExtend.ActivityRuleIds != null && orderExtend.ActivityRuleIds.Count() > 0)
                    {
                        _tuanService.CreateRollbackActivityOrderAsync(order.TuanId, order.UserId, order.MallId, order.ID);
                    }

                    return APIResponseCode.Success;
                }
                return APIResponseCode.DBError;
            }
        }
        /// <summary>
        /// 过期订单
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<Order, int>> ExpireOrderAsync(string orderId, string reason)
        {
            if (string.IsNullOrEmpty(orderId))
                return ResponseBuilder.Create<Order>(APIResponseCode.OrderIdEmpty);
            if (!string.IsNullOrEmpty(reason) && reason.Length > 255)
                reason = reason.Substring(0, 255);
            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
                return ResponseBuilder.Create<Order>(APIResponseCode.OrderNotFound);
            if (order.OrderStatus == OrderStatus.Expire)
                return ResponseBuilder.Create<Order>(APIResponseCode.Success, order);
            if (order.OrderStatus != OrderStatus.Created)
                return ResponseBuilder.Create<Order>(APIResponseCode.InvalidOrderStatus, order);
            string resourceId = string.Format("exp_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                    return ResponseBuilder.Create<Order>(APIResponseCode.ResourceBusy);
                List<OrderItemLog> logs = new List<OrderItemLog>();
                OrderItemLog orderLog = new OrderItemLog(order);
                orderLog.OldOrderStatus = order.OrderStatus;
                orderLog.NewOrderStatus = OrderStatus.Expire;
                orderLog.Content = reason;
                logs.Add(orderLog);
                order.OrderStatus = OrderStatus.Expire;
                List<OrderItem> orderItems = await _orderItemRepository.GetOrderItemsByOrderIdAsync(order.ID);
                if (orderItems == null || orderItems.Count == 0)
                    return ResponseBuilder.Create<Order>(APIResponseCode.OrderItemNotFound);
                foreach (var orderItem in orderItems)
                {
                    OrderItemLog itemLog = new OrderItemLog(orderItem);
                    itemLog.OldOrderStatus = orderItem.OrderStatus;
                    itemLog.NewOrderStatus = OrderStatus.Expire;
                    itemLog.Content = reason;
                    logs.Add(itemLog);
                    orderItem.OrderStatus = OrderStatus.Expire;
                }
                bool success = await UpdateOrderExpireAsync(order, orderItems, logs);
                if (success)
                {
                    var t1 = _tuanService.CreateRollbackStockTaskAsync(order.TuanId, order.BuyCount, order.ID, OrderStatus.Expire);
                    var t2 = _tuanService.CreateRollbackUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, OrderStatus.Expire);
                    return ResponseBuilder.Create<Order>(APIResponseCode.Success, order);
                }
                return ResponseBuilder.Create<Order>(APIResponseCode.DBError);
            }
        }

        /// <summary>
        /// 订单列表分页查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetUserOrdersAsync(long mallId, long userId, int count, string cutId, string orderStatuses, int pageIndex, bool isWxMin = false)
        {
            if (mallId <= 0)
                return null;
            if (userId <= 0)
                return null;
            if (count <= 0)
                return null;

            //增加订单状态筛选 add by jiangzhiwei 2018年7月16日
            List<OrderStatus> orderStatusList = new List<OrderStatus>();
            if (!string.IsNullOrEmpty(orderStatuses))
            {
                string[] statuses = orderStatuses.Split('-');
                foreach (var item in statuses)
                {
                    OrderStatus status = OrderStatus.Init;
                    if (System.Enum.TryParse<OrderStatus>(item, out status))
                    {
                        orderStatusList.Add(status);
                    }
                }
            }
            return await _orderRepository.GetUserOrdersSortByIdAsync(mallId, userId, count, cutId, orderStatusList, pageIndex, isWxMin);
        }
        /// <summary>
        /// 查询订单详情
        /// </summary>
        /// <param name="orderItemId"></param>
        /// <returns></returns>
        public async Task<OrderItem> GetOrderItemAsync(string orderItemId)
        {
            if (string.IsNullOrEmpty(orderItemId))
                return null;
            return await _orderItemRepository.GetOrderItemAsync(orderItemId);
        }

        bool DeliveryAndUpdate(OrderItem orderItem, List<OrderGoodsInfo> goodsInfoList, List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel> couponInfos = null)
        {
            List<string> caclTime = new List<string>();
            OrderItemLog log = null;
            List<OrderGoodsInfo> deliveried = null;
            if (goodsInfoList == null || goodsInfoList.Count == 0)
            {
                log = new OrderItemLog(orderItem);
                log.OldOrderStatus = orderItem.OrderStatus;
                log.NewOrderStatus = Enum.OrderStatus.Deliveried;
                log.Content = "发券成功";

                orderItem.OrderStatus = Enum.OrderStatus.Deliveried;
                orderItem.DeliveryTime = DateTime.Now;
            }
            else
            {
                // caclTime.Add($"Get DoDeliveryV2 Step0:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                var res = DoDeliveryV2(orderItem, goodsInfoList, couponInfos);
                //caclTime.Add($"Get DoDeliveryV2 Step1:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                if (res.Item1)
                {
                    log = new OrderItemLog(orderItem);
                    log.OldOrderStatus = orderItem.OrderStatus;
                    log.NewOrderStatus = Enum.OrderStatus.Deliveried;
                    log.Content = "发券成功";

                    orderItem.OrderStatus = Enum.OrderStatus.Deliveried;
                    orderItem.DeliveryTime = DateTime.Now;
                }
                if (res.Item2 != null)
                {
                    foreach (var putId in res.Item2.Keys)
                    {
                        foreach (var deliveriedGoodsInfo in goodsInfoList.Where(g => g.CouponPutId == putId))
                        {
                            deliveriedGoodsInfo.CouponId = res.Item2[putId];
                            if (deliveried == null)
                                deliveried = new List<OrderGoodsInfo>();
                            deliveried.Add(deliveriedGoodsInfo);
                        }
                    }
                }
            }
            bool logNotNull = log != null;
            bool goodsNotNull = deliveried != null;
            bool updateSuccess = false;
            if (logNotNull || goodsNotNull)
            {
                //caclTime.Add($"Get UpdateOrderDelivery Step0:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
                updateSuccess = UpdateOrderDelivery(logNotNull ? orderItem : null, log, deliveried);
                // caclTime.Add($"Get UpdateOrderDelivery Step1:{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}");
            }
            //_log.Info(string.Join("\r\n",caclTime));
            return logNotNull && updateSuccess;
        }

        ///// <summary>
        ///// 投放卡券
        ///// </summary>
        ///// <param name="orderItem"></param>
        ///// <param name="goodsInfoList"></param>
        ///// <returns>
        ///// bool 完全发券成功
        ///// Dictionary  卡券数据字典，Key为投放Id，Value为卡券Id
        ///// </returns>
        //Tuple<bool, Dictionary<long, long>> DoDelivery(OrderItem orderItem, IEnumerable<OrderGoodsInfo> goodsInfoList, List<CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel> couponInfos = null)
        //{
        //    //多张领券
        //    var request = new GetMultiCoupon_LappParam();
        //    OPType t = OPType.None;
        //    switch (orderItem.DataSource)
        //    {
        //        case Mall.Enum.DataSource.Android:
        //            t = OPType.Android;
        //            break;
        //        case Mall.Enum.DataSource.IOS:
        //            t = OPType.IOS;
        //            break;
        //        case Mall.Enum.DataSource.Web:
        //            t = OPType.Web;
        //            break;
        //        case Mall.Enum.DataSource.Weixin:
        //            t = OPType.WeiXin;
        //            break;
        //    }
        //    request.getType = t;
        //    request.bussinessID = orderItem.ID;
        //    request.mobile = orderItem.UserMobile;
        //    request.nickName = orderItem.NickName;
        //    //默认为已领取，couponInfos！=null表示是重发券，重发时状态设置为未领取
        //    request.receiveState = couponInfos == null ? ReceiveState.Receive : ReceiveState.NotReceive;
        //    request.userID = orderItem.UserId;
        //    request.userName = orderItem.UserName;
        //    request.mallID = orderItem.MallId;
        //    request.PicmIDAndTraceID = new Dictionary<string, long>();
        //    request.IsTraceID = true;
        //    foreach (OrderGoodsInfo goodsInfo in goodsInfoList)
        //    {
        //        string traceId = string.Format("{0}{1}", orderItem.ID, goodsInfo.ID);
        //        if (!request.PicmIDAndTraceID.ContainsKey(traceId))
        //            request.PicmIDAndTraceID.Add(traceId, goodsInfo.CouponPutId);
        //    }
        //    try
        //    {
        //        var response = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetMultiCouponSync_Lapp(request);
        //        if (response == null || response.Data == null || response.Data.Count == 0)
        //            return new Tuple<bool, Dictionary<long, long>>(false, null);
        //        var getResponseList = response.Data;
        //        Dictionary<long, long> couponDict = new Dictionary<long, long>(getResponseList.Count);
        //        bool hasFailed = false;
        //        foreach (var getResponse in getResponseList)
        //        {
        //            if (getResponse == null || (getResponse.Code != CardVoucher.Enum.Code.Success && getResponse.Code != CardVoucher.Enum.Code.CouponReceive))
        //            {
        //                hasFailed = true;
        //                continue;
        //            }
        //            if (couponInfos != null)
        //                couponInfos.Add(getResponse.Data);
        //            couponDict.Add(getResponse.Data.PICMID, getResponse.Data.ID);
        //        }
        //        return new Tuple<bool, Dictionary<long, long>>(!hasFailed, couponDict);
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.Error(ex);
        //        return new Tuple<bool, Dictionary<long, long>>(false, null);
        //    }
        //}
        /// <summary>
        /// 投放卡券
        /// </summary>
        /// <param name="orderItem"></param>
        /// <param name="goodsInfoList"></param>
        /// <returns>
        /// bool 完全发券成功
        /// Dictionary  卡券数据字典，Key为投放Id，Value为卡券Id
        /// </returns>
        Tuple<bool, Dictionary<long, long>> DoDeliveryV2(OrderItem orderItem, IEnumerable<OrderGoodsInfo> goodsInfoList, List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel> couponInfos = null)
        {
            //Thread.Sleep(TimeSpan.FromSeconds(10));
            //多张领券
            var request = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
            request.IsAllSuccess = false;
            request.MallID = orderItem.MallId;
            request.ChangeChannel = CouponChangeChannelV2.Groupbuy;
            request.ChangePlatform = orderItem.DataSource.ToChangePlatformV2();
            //默认为已领取，couponInfos！=null表示是重发券，重发时状态设置为未领取
            request.ReceiveState = couponInfos == null ? CouponCenter.Enum.ReceiveState.Receive : CouponCenter.Enum.ReceiveState.NotReceive;
            request.UserList = new List<SendCoupon_UserInfo>();
            foreach (OrderGoodsInfo goodsInfo in goodsInfoList)
            {
                string traceId = $"{orderItem.ID}{goodsInfo.ID}";
                if (request.UserList.All(a => a.TraceID != traceId))
                {
                    request.UserList.Add(new SendCoupon_UserInfo
                    {
                        BussinessID = orderItem.ID,
                        NickName = orderItem.NickName,
                        UserName = orderItem.UserName,
                        Mobile = orderItem.UserMobile,
                        UserID = orderItem.UserId,
                        TraceID = traceId,
                        PICMID = goodsInfo.CouponPutId,
                    });
                }
            }
            try
            {
                var response = Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCouponSync(request);
                //_log.Info($"cardresponse:{JsonConvert.SerializeObject(response)}");
                if (response == null || response.Data == null || response.Data.Count == 0)
                    return new Tuple<bool, Dictionary<long, long>>(false, null);
                var getResponseList = response.Data;
                Dictionary<long, long> couponDict = new Dictionary<long, long>(getResponseList.Count);
                bool hasFailed = false;
                foreach (var getResponse in getResponseList)
                {
                    if (getResponse == null || (getResponse.Code != APIClientCode.Success && getResponse.Code != APIClientCode.CouponReceive))
                    {
                        hasFailed = true;
                        continue;
                    }
                    if (couponInfos != null)
                        couponInfos.Add(getResponse);
                    couponDict.Add(getResponse.PICMID, getResponse.CVIID);
                }
                return new Tuple<bool, Dictionary<long, long>>(!hasFailed, couponDict);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
                //return new Tuple<bool, Dictionary<long, long>>(false, null);
            }
        }

        bool UpdateOrderDelivery(OrderItem orderItem, OrderItemLog log, List<OrderGoodsInfo> orderGoodsInfoList)
        {
            try
            {
                List<object> insert = new List<object>(1);
                List<object> update = new List<object>(orderGoodsInfoList);
                if (log != null)
                {
                    log.GenerateId();
                    log.Time = DateTime.Now;
                    insert.Add(log);
                }
                if (orderItem != null)
                {
                    update.Add(orderItem);
                }
                if (insert.Count > 0)
                    return _commonRepository.InsertAndUpdates(insert.ToArray(), update.ToArray());
                else
                    return _commonRepository.Update(update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        bool UpdateOrderExpire(Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> update = new List<object>(orderItems);
                update.Add(order);
                logs.ForEach(l => { l.GenerateId(); l.Time = DateTime.Now; });
                return _commonRepository.InsertAndUpdates(logs.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        async Task<bool> UpdateOrderExpireAsync(Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> update = new List<object>(orderItems);
                update.Add(order);
                return await _commonRepository.InsertAndUpdatesAsync(logs.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        public bool OnDeliveryCouponTask(TaskRunInfo message)
        {
            APIResponseCode code = APIResponseCode.Success;
            //var ts = new Stopwatch();
            //ts.Start();
            if (message.RetryCount >= 1)
            {
                code = APIResponseCode.Success;
            }
            else
            {
                code = DeliveryCoupon(message.InfoId);
                //ts.Stop();
                //_log.Info($"发券成功用时:{ts.ElapsedMilliseconds}ms");
            }
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 发券过期
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        APIResponseCode DeliveryCouponFailed(string orderId)
        {
            string resourceId = GetDeliveryResourceId(orderId);
            int expire = 100;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }
            }
            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(orderId);
            List<OrderItem> deliverFailedItems = new List<OrderItem>();
            List<OrderItemLog> logs = new List<OrderItemLog>();
            foreach (var orderItem in orderItems)
            {
                if (orderItem.OrderStatus != OrderStatus.Payed && orderItem.OrderStatus != OrderStatus.Delivering)
                    continue;
                deliverFailedItems.Add(orderItem);
                OrderItemLog log = new OrderItemLog(orderItem);
                log.OldOrderStatus = orderItem.OrderStatus;
                log.NewOrderStatus = OrderStatus.DeliveryFailed;
                log.Content = "发券失败";
                logs.Add(log);
                orderItem.OrderStatus = OrderStatus.DeliveryFailed;
            }
            if (deliverFailedItems.Count == 0)
                return APIResponseCode.Success;
            bool updateSuccess = false;
            try
            {
                logs.ForEach(l => { l.GenerateId(); l.Time = DateTime.Now; });
                updateSuccess = _commonRepository.InsertAndUpdates(logs.ToArray(), deliverFailedItems.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return APIResponseCode.DBError;
            }
            if (!updateSuccess)
                return APIResponseCode.DBError;
            //2017-12-20  发券失败不再自动退款
            //_taskCenter.CreateTask(new TaskInfo
            //{
            //    Key = TaskConstant.SystemRefundTaskKey,
            //    Id = orderId,
            //    Context = new System.Collections.Hashtable { { "refundReason", "发券失败" } }
            //});
            //foreach (var failedItem in deliverFailedItems)
            //{
            //    _taskCenter.CreateTask(new TaskInfo { Key = TaskConstant.DeleteCouponTaskKey, Id = failedItem.ID });
            //}
            return APIResponseCode.Success;
        }

        string GetDeliveryResourceId(string orderId)
        {
            return "delCoupon_" + orderId;
        }

        bool OnDeleteCouponTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderItemId = message.InfoId;
            OrderItem orderItem = _orderItemRepository.GetOrderItem(orderItemId);
            if (orderItem == null || orderItem.OrderStatus != OrderStatus.DeliveryFailed)
                return true;
            string resourceId = "delcoupon_" + orderItemId;
            int expire = 500;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                    return false;
                try
                {
                    return CouponService.FreezeCouponV2(true, orderItem.MallId, orderItem.UserId, orderItemId, 1, "system", true);
                }
                catch
                {
                    return false;
                }
            }
        }

        bool OnRollbackStockTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            var expStausItem = message.Context["expStatus"];
            if (expStausItem != null)
            {
                OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), expStausItem.ToString());
                var order = GetOrder(orderId);
                switch (status)
                {
                    case OrderStatus.Init:
                        if (order != null)//订单创建成功，无需回滚
                            return true;
                        break;
                    default:
                        if (order == null || order.OrderStatus != status)//订单状态错误，无需回滚
                            return true;
                        break;
                }
            }
            int stock = int.Parse(message.Context["stock"].ToString());
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.RollbackStock(tuanId, stock, orderId);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        bool OnRollbackUserBuyCountTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            var expStausItem = message.Context["expStatus"];
            if (expStausItem != null)
            {
                OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), expStausItem.ToString());
                var order = GetOrder(orderId);
                switch (status)
                {
                    case OrderStatus.Init:
                        if (order != null)//订单创建成功，无需回滚
                            return true;
                        break;
                    default:
                        if (order == null || order.OrderStatus != status)//订单状态错误，无需回滚
                            return true;
                        break;
                }
            }
            int count = int.Parse(message.Context["count"].ToString());
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            long userId = long.Parse(message.Context["userId"].ToString());
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.RollbackUserBuyLimit(tuanId, userId, count, orderId);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        bool OnRollbackCyclicUserBuyCountTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;

            var order = GetOrder(orderId);

            var expStausItem = message.Context["expStatus"];
            if (expStausItem != null)
            {
                OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), expStausItem.ToString());
                switch (status)
                {
                    case OrderStatus.Init:
                        if (order != null)//订单创建成功，无需回滚
                            return true;
                        break;
                    default:
                        if (order == null || order.OrderStatus != status)//订单状态错误，无需回滚
                            return true;
                        break;
                }
            }

            DateTime createTime = order.CreateTime;
            int count = int.Parse(message.Context["count"].ToString());
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            long userId = long.Parse(message.Context["userId"].ToString());

            var buyLimitTypeStr = message.Context["buyLimitType"];
            BuyLimitType buyLimitType = (BuyLimitType)System.Enum.Parse(typeof(BuyLimitType), buyLimitTypeStr.ToString());
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.RollbackTuanCyclicUserBuyLimit(tuanId, userId, count, orderId, buyLimitType, createTime);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        bool OnExpireOrderTask(TaskRunInfo message)
        {
            Order order = _orderRepository.GetOrder(message.InfoId);
            if (order == null || order.OrderStatus != OrderStatus.Created)
                return true;
            var result = ExpireOrder(order, "支付超时");
            return result == APIResponseCode.Success;
        }


        public Raven.Rpc.IContractModel.ResponseModel<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>, int> ReDeliveryCoupon(string orderId)
        {
            List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel> couponInfos = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>();
            if (string.IsNullOrEmpty(orderId))
                return ResponseBuilder.Create(APIResponseCode.OrderIdEmpty, couponInfos);

            List<OrderItem> orderItems = _orderItemRepository.GetOrderItemsByOrderId(orderId);
            if (orderItems == null || orderItems.Count == 0)
                return ResponseBuilder.Create(APIResponseCode.OrderItemNotFound, couponInfos);
            List<OrderItem> toDeliveryItems = orderItems;
            if (toDeliveryItems.Count == 0)
                return ResponseBuilder.Create(APIResponseCode.Success, couponInfos);
            List<string> itemIds = toDeliveryItems.Select(o => o.ID).ToList();
            List<OrderGoodsInfo> goodsInfoList = _orderGoodsInfoRepository.GetGoodsInfosByOrderItemIds(itemIds);
            if (goodsInfoList == null || goodsInfoList.Count == 0)
                return ResponseBuilder.Create(APIResponseCode.NoGoodsInfos, couponInfos);

            List<OrderItem> deliveriedItems = new List<OrderItem>();
            string resourceId = GetDeliveryResourceId(orderId);
            int expire = toDeliveryItems.Count * 100;//锁过期时间
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                    return ResponseBuilder.Create(APIResponseCode.ResourceBusy, couponInfos);
                foreach (var toDeliveryItem in toDeliveryItems)
                {
                    List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.Where(g => g.OrderItemId == toDeliveryItem.ID && g.CouponId == 0).ToList();
                    bool success = DeliveryAndUpdate(toDeliveryItem, toDeliveryGoodsList, couponInfos);
                    if (success)
                        deliveriedItems.Add(toDeliveryItem);
                }
                if (toDeliveryItems.Count == deliveriedItems.Count)
                    return ResponseBuilder.Create(APIResponseCode.Success, couponInfos);
                if (deliveriedItems.Count > 0)
                    return ResponseBuilder.Create(APIResponseCode.DeliveryPartSuccess, couponInfos);
                return ResponseBuilder.Create(APIResponseCode.Error, couponInfos);
            }
        }

        public async Task SetBuyerMsg(OrderDto order)
        {
            var orderExtend = await _orderExtendRepository.GetById(order.Id);
            if (string.IsNullOrEmpty(orderExtend?.BuyerMessage))
                return;
            order.BuyerMsg = orderExtend.BuyerMessage;
            var tuan = await _tuanRepository.GetTuanAsync(order.TuanId);
            order.BuyerMsgTitle = tuan.BuyerMessageTitle;
        }


        #region 分页查询订单列表

        /// <summary>
        /// 分页查询订单列表
        /// </summary>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListModel, int>> OrderList(OrderListParam request)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<OrderListModel, int>();
            var data = new OrderListModel() { Orders = new List<OrderListEntity>() };

            //参数判断
            if (request == null || request.MallId < 1 || (request.UserId < 1 && string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.CardNO)))
            {
                result = ResponseBuilder.Create(APIResponseCode.UserDataError, data);
                return result;
            }

            if (request.UserId < 1)
            {
                if (!string.IsNullOrEmpty(request.Mobile))
                {
                    request.UserId = await GetUserId(request.MallId, 2, request.Mobile);
                }
                if (request.UserId < 1 && !string.IsNullOrEmpty(request.CardNO))
                {
                    request.UserId = await GetUserId(request.MallId, 3, request.CardNO);
                }
                if (request.UserId < 1)
                {
                    result = ResponseBuilder.Create(APIResponseCode.UserDataError, data);
                    return result;
                }
            }
            //团购Id
            List<TuanOffer> tuans = new List<TuanOffer>();
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                //先根据catrgoryid查询所有的tuanid
                tuans = await _tuanRepository.GetTuanList(request.MallId, request.CategoryIDs);
            }

            //增加订单状态筛选 
            List<OrderStatus> orderStatusList = new List<OrderStatus>();
            if (!string.IsNullOrEmpty(request.OrderStatus))
            {
                string[] statuses = request.OrderStatus.Split('-');
                foreach (var item in statuses)
                {
                    OrderStatus status = OrderStatus.Init;
                    if (System.Enum.TryParse<OrderStatus>(item, out status))
                    {
                        orderStatusList.Add(status);
                    }
                }
            }
            //执行sql查询，查询团购订单数据
            var orders = await _orderRepository.GetUserOrders(request.MallId, request.UserId, request.PreviousID, tuans, orderStatusList, request.Count);
            if (orders == null)
            {
                //没有查询到数据，依然认为成功，只是返回数据为空
                result = ResponseBuilder.Create(APIResponseCode.Success, data);
                return result;
            }

            data.Orders = orders.Select(order => new OrderListEntity()
            {
                CashPayStatus = order.CashPayStatus,
                //Channel = order.PayChannel,
                Count = order.BuyCount,
                CreateTimestamp = order.CreateTimestamp,
                ExpireTimestamp = Tuan.Util.Common.ConvertDateTimeInt(order.ExpireTime),
                PayTimestamp = Tuan.Util.Common.ConvertDateTimeInt(order.PayTime),
                Id = order.ID,
                MarketPrice = order.MarketPrice,
                OrderStatus = order.OrderStatus,
                PayCash = order.PayCash,
                TotalPrice = order.TotalPrice,
                TuanBigImage = order.TuanBigImage,
                TuanBuyLimit = order.TuanBuyLimit,
                TuanId = order.TuanId,
                TuanName = order.TuanName,
                TuanPrice = order.TuanPrice,
                TuanSmallImage = order.TuanSmallImage,
                TuanType = order.TuanType,
                TuanVersion = order.TuanVersion,
                PayOrderCreated = order.PayOrderCreated,
                ScorePrice = order.ScorePrice,
                UsedScore = order.UsedScore
            }).ToList();
            return ResponseBuilder.Create(APIResponseCode.Success, data);

        }

        /// <summary>
        /// 获取用户Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paraType">1：用户ID，2：手机号，3：会员卡号,6:微信OpenID</param>
        /// <param name="paraValue"></param>
        /// <returns></returns>
        private async Task<long> GetUserId(long mallID, int paraType, string paraValue)
        {
            var userReq = new ClientUser.Service.ContractModel.GetUserBatchRequest { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() };
            userReq.GetList.Add(new ClientUser.Service.ContractModel.GetUserBatchModel { MallID = mallID, ParaType = paraType, ParaValue = paraValue, RefID = paraType.ToString() });
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userReq);

            if (userInfo.Code != 1 || userInfo.Data == null || userInfo.Data.UserBatchDic == null)
            {
                return 0;
            }
            long uid = userInfo.Data.UserBatchDic.Values.FirstOrDefault()?.UserID ?? 0;
            return uid;
        }


        #endregion


        #region 自动化营销

        /// <summary>
        /// 添加自动化营销到消息队列
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnAutomatemarketTask(TaskRunInfo message)
        {
            if (message.IsExpire())
            {
                return true;
            }
            string orderId = message.InfoId;
            var order = GetOrder(orderId);
            if (order == null)
                return true;

            Hashtable context = new Hashtable();
            context.Add("MallID", order.MallId);
            context.Add("UserId", order.UserId);
            context.Add("TuanType", getTuanTypeString(order.TuanType));
            context.Add("TuanName", order.TuanName);
            context.Add("PayTime", order.PayTime);
            context.Add("BuyCount", order.BuyCount);
            context.Add("TotalPrice", order.TotalPrice.ToString());
            context.Add("PayCash", order.PayCash.ToString());
            context.Add("ScorePrice", order.ScorePrice.ToString());
            context.Add("UsedScore", order.UsedScore.ToString());
            context.Add("TuanId", order.TuanId);
            context.Add("ActivityId", order.ActivityId);
            context.Add("OrderNo", order.ID);
            //支付中心订单号
            var orderExtend = _orderExtendRepository.GetByIdSync(order.ID);
            context.Add("PayOrderId", orderExtend?.PayOrderId ?? "");

            //支付渠道
            int channel = 0;
            try
            {
                channel = (int)order.PayChannel;
            }
            catch
            {
                channel = 0;
            }
            context.Add("Channel", channel);

            //白得业务去掉，默认取值
            List<ActivityBusinessInfo> businessInfoList = new List<ActivityBusinessInfo>();
            context.Add("BusinessOrderList", JsonConvert.SerializeObject(businessInfoList));
            int type = 0;
            context.Add("Type", type);
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.Context = context;
            taskInfo.Id = message.InfoId;
            taskInfo.Key = message.Key;
            taskInfo.IsUseExchange = true;
            taskInfo.RouteKey = MarketRouteKey;
            //插入队列
            _taskCenter.SendAutomateMarketTaskToQueue(taskInfo);
            return true;
        }

        /// <summary>
        /// 获取团购类型
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        string getTuanTypeString(TuanType type)
        {
            switch (type)
            {
                case TuanType.Flash:
                    return "秒杀";
                case TuanType.Group:
                    return "拼团";
                default:
                    return "团购";
            }

        }


        #endregion


        #region 成功参团业务逻辑处理任务


        bool OnOfferedGroupTask(TaskRunInfo message)
        {
            APIResponseCode code = APIResponseCode.Success;
            //var ts = new Stopwatch();
            //ts.Start();
            code = DoOfferedGroup(message.InfoId);
            return code == APIResponseCode.Success;
        }



        bool UpdateOrderInfo(Order order, List<OrderItemLog> logs)
        {
            try
            {
                List<object> update = new List<object>();
                update.Add(order);
                logs.ForEach(l => { l.GenerateId(); l.Time = DateTime.Now; });
                return _commonRepository.InsertAndUpdates(logs.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        /// <summary>
        /// 成功参团任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        APIResponseCode DoOfferedGroup(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return APIResponseCode.OrderIdEmpty;

            Order order = _orderRepository.GetOrder(orderId);
            if (order == null)
            {
                return APIResponseCode.OrderNotFound;
            }
            OrderStatus[] paySucceedStatus = { OrderStatus.Payed, OrderStatus.WaitDelivery, OrderStatus.Deliveried };
            if (!paySucceedStatus.Contains(order.OrderStatus))
            {
                return APIResponseCode.OrderNotPayed;
            }
            var groupFoundInfo = _groupFoundRepository.GetGroupFoundSync(order.MallId, order.TuanId, order.GroupId);

            //获取正在参团和参团成功的记录

            List<OfferedGroupStatus> statusList = new List<OfferedGroupStatus>();
            statusList.Add(OfferedGroupStatus.Offering);
            statusList.Add(OfferedGroupStatus.OfferedSuccess);

            var groupItemList = _groupItemRepository.GetGroupItemListSync(order.MallId, order.TuanId, order.GroupId, statusList);

            //获取正在参团记录
            var offferingGroupItemList = groupItemList.Where(x => x.OfferedStatus == OfferedGroupStatus.Offering).ToList();
            var groupItemInfo = offferingGroupItemList.Where(it => it.UserId == order.UserId).FirstOrDefault();
            if (groupFoundInfo == null)
            {
                return APIResponseCode.GroupIsNotExist;
            }
            if (groupItemInfo == null)
            {
                return APIResponseCode.GroupItemIsNotExist;
            }

            string resourceId = string.Format("offeredGroup_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }
                //判断是拼主，并且处于待开团
                if (order.UserId == groupFoundInfo.UserId)
                {
                    if (groupFoundInfo.GroupStatus == GroupStatus.WaitOpen)
                    {
                        var tuan = _tuanRepository.GetTuanSync(order.MallId, order.TuanId);

                        if (tuan == null)
                        {
                            return APIResponseCode.TuanNotFound;
                        }
                        //拼团有效期
                        DateTime expireTime = order.PayTime.AddMinutes(tuan.GroupExpire);

                        ///更改拼单开团信息
                        _tuanService.UpdateOpenGroupInfo(new GroupFound
                        {
                            ID = groupFoundInfo.ID,
                            MallId = groupFoundInfo.MallId,
                            TuanId = groupFoundInfo.TuanId,
                            GroupStatus = GroupStatus.Spelling,
                            OpenGroupTime = order.PayTime,
                            ExpireTime = expireTime
                        });

                        ///更改拼团记录的参团信息
                        _tuanService.UpdateOfferedGroupInfo(new GroupItem
                        {
                            ID = groupItemInfo.ID,
                            MallId = groupItemInfo.MallId,
                            TuanId = groupItemInfo.TuanId,
                            GroupId = groupItemInfo.GroupId,
                            UserId = groupItemInfo.UserId,
                            OfferedStatus = OfferedGroupStatus.OfferedSuccess,
                            OffertdSuccessTime = order.PayTime
                        });

                        if (groupFoundInfo.GroupPeopleNumber > groupFoundInfo.OfferedNumber && groupFoundInfo.OfferedNumber == 1)
                        {
                            var addGroupTaskSuccess = AddExpireFoundGroupTask(order, expireTime);

                            if (!addGroupTaskSuccess)
                            {
                                return APIResponseCode.AddAutoFoundGroupTaskFailed;
                            }
                        }
                    }
                }
                else
                {
                    if (groupFoundInfo.GroupStatus == GroupStatus.Spelling)
                    {
                        _tuanService.UpdateOfferedGroupInfo(new GroupItem
                        {
                            ID = groupItemInfo.ID,
                            MallId = groupItemInfo.MallId,
                            TuanId = groupItemInfo.TuanId,
                            GroupId = groupItemInfo.GroupId,
                            UserId = groupItemInfo.UserId,
                            OfferedStatus = OfferedGroupStatus.OfferedSuccess,
                            OffertdSuccessTime = order.PayTime
                        });
                    }
                }

                //更改拼团状态           
                List<OrderItemLog> logs = new List<OrderItemLog>();
                OrderItemLog orderLog = new OrderItemLog();
                orderLog.OrderId = order.ID;
                orderLog.Time = DateTime.Now;
                orderLog.OldGroupStatus = order.GroupStatus;
                orderLog.NewGroupStatus = GroupStatus.Spelling;
                order.GroupStatus = GroupStatus.Spelling;
                orderLog.Version = order.Version + 1;
                logs.Add(orderLog);
                bool success = UpdateOrderInfo(order, logs);

                if (groupFoundInfo.GroupPeopleNumber == groupFoundInfo.OfferedNumber && offferingGroupItemList.Count <= 1)
                {
                    //人数已够，成团
                    AddEnoughPeopleGroupTask(order, groupFoundInfo);
                }
            }
            return APIResponseCode.Success;
        }


        #endregion

        /// <summary>
        /// 添加拼团到期任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        bool AddExpireFoundGroupTask(Order order, DateTime expireTime)
        {
            Hashtable context = new Hashtable();
            context.Add("MallID", order.MallId);
            context.Add("TuanId", order.TuanId);
            context.Add("GroupId", order.GroupId);
            var TaskInfo = new TaskInfo
            {
                Key = TaskConstant.ExpireFoundGroupTaskKey,
                Id = order.ID,
                Context = context,
                CustomRunTime = expireTime
            };
            return _taskCenter.CreateTask(TaskInfo);
        }

        /// <summary>
        /// 回滚参团人数
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnRollbackOfferedNumberTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            var expStausItem = message.Context["expStatus"];
            if (expStausItem != null)
            {
                OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), expStausItem.ToString());
                var order = GetOrder(orderId);

                if (status == OrderStatus.Init)
                {
                    return true;
                }
                //switch (status)
                //{
                //    case OrderStatus.Init:
                //        if (order != null)//订单创建成功，无需回滚
                //            return true;
                //        break;
                //    default:
                //        if (order == null || order.OrderStatus != status)//订单状态错误，无需回滚
                //            return true;
                //        break;
                //}
            }
            int groupId = int.Parse(message.Context["groupId"].ToString());
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.RollbackOfferedNumber(groupId, orderId);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 添加人数足够自动成团任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        bool AddEnoughPeopleGroupTask(Order order, GroupFound group)
        {

            Hashtable context = new Hashtable();
            context.Add("MallID", order.MallId);
            context.Add("TuanId", order.TuanId);
            context.Add("GroupId", order.GroupId);
            var TaskInfo = new TaskInfo
            {
                Key = TaskConstant.EnoughPeopleToFoundGroupTaskKey,
                Id = order.ID,
                Context = context
            };
            return _taskCenter.CreateTask(TaskInfo);
        }


        /// <summary>
        /// 关闭任务(拼团有效期已过，抵扣积分失败，支付失败，其余情况走正常过期关闭任务)
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnClosedOrderAtOnceTask(TaskRunInfo message)
        {

            var reason = message.Context["ColsedReason"].ToString();
            var orderClosedStaus = message.Context["ClosedStatus"];

            OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), orderClosedStaus.ToString());
            Order order = _orderRepository.GetOrder(message.InfoId);

            if (order == null)
                return true;
            List<OrderStatus> allowOrderStatus = new List<OrderStatus> { OrderStatus.Created, OrderStatus.Paying };
            if (status == OrderStatus.GroupExpire && !allowOrderStatus.Contains(order.OrderStatus))
            {
                return true;
            }
            if ((status == OrderStatus.ScoreDeductFailed) && order.OrderStatus != OrderStatus.Paying)
            {
                return true;
            }
            var result = ExpireOrder(order, reason, status);
            return result == APIResponseCode.Success;
        }

        /// <summary>
        /// 参团失败任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnOfferedGroupFailTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            long groupId = long.Parse(message.Context["groupId"].ToString());
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            long mallId = long.Parse(message.Context["mallId"].ToString());
            DateTime offeredFailedTime = Convert.ToDateTime(message.Context["offeredFailedTime"].ToString());


            var groupItemInfo = _groupItemRepository.GetGroupItemSync(mallId, tuanId, groupId, orderId);
            if (groupItemInfo == null || groupItemInfo.OfferedStatus == OfferedGroupStatus.OfferedFailed || groupItemInfo.OfferedStatus == OfferedGroupStatus.OfferedSuccess)
            {
                return true;
            }
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.DisposeOfferedGroupFailedResult(new GroupItem
            {

                ID = groupItemInfo.ID,
                GroupId = groupItemInfo.GroupId,
                OfferedStatus = OfferedGroupStatus.OfferedFailed,
                OfferedFailedTime = offeredFailedTime,
                MallId = groupItemInfo.MallId,
                TuanId = groupItemInfo.TuanId
            });
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region 营销活动
        /// <summary>
        /// 创建营销活动回滚任务
        /// </summary>
        /// <param name="activityId"></param>
        /// <param name="tuanId"></param>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task CreateMarketActivityTaskAsync(long activityId, long tuanId, string orderId, long mallId, long userId)
        {
            await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.RollbackActivityBuyCountTaskKey,
                Id = orderId
            });
        }
        /// <summary>
        /// 回滚营销活动用户购买数
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        bool OnRollbackActivityBuyCountTask(TaskRunInfo message)
        {
            if (message.IsExpire())
                return true;
            string orderId = message.InfoId;
            var expStausItem = message.Context["expStatus"];
            if (expStausItem != null)
            {
                OrderStatus status = (OrderStatus)System.Enum.Parse(typeof(OrderStatus), expStausItem.ToString());
                var order = GetOrder(orderId);
                switch (status)
                {
                    case OrderStatus.Init:
                        if (order != null)//订单创建成功，无需回滚
                            return true;
                        break;
                    default:
                        if (order == null || order.OrderStatus != status)//订单状态错误，无需回滚
                            return true;
                        break;
                }
            }
            int count = int.Parse(message.Context["count"].ToString());
            long tuanId = long.Parse(message.Context["tuanId"].ToString());
            long userId = long.Parse(message.Context["userId"].ToString());
            long activityId = long.Parse(message.Context["ActivityId"].ToString());
            Raven.Rpc.IContractModel.ResponseModel<int> res = _tuanService.RollbackActivityUserBuyCount(tuanId, userId, count, orderId, activityId);
            if (res.Code == (int)APIResponseCode.Success)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region 取消订单

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<bool, int>> CancelOrderAsync(CancelOrderRequest request)
        {
            #region 参数校验

            if (string.IsNullOrEmpty(request.OrderId))
                return ResponseBuilder.Create<bool>(APIResponseCode.OrderIdEmpty, false);
            if (request.MallId <= 0)
                return ResponseBuilder.Create<bool>(APIResponseCode.MallIdEmpty, false);
            if (request.UserId <= 0)
                return ResponseBuilder.Create<bool>(APIResponseCode.UserIdEmpty, false);
            #endregion

            #region  订单校验
            Order order = await _orderRepository.GetOrderAsync(request.OrderId);
            if (order == null)
                return ResponseBuilder.Create<bool>(APIResponseCode.OrderNotFound, false);
            if (order.MallId != request.MallId)
                return ResponseBuilder.Create<bool>(APIResponseCode.ErrorMall, false);
            if (order.UserId != request.UserId)
                return ResponseBuilder.Create<bool>(APIResponseCode.UserIdError, false);
            if (order.OrderStatus == OrderStatus.UserCanceled)
                return ResponseBuilder.Create<bool>(APIResponseCode.Success, false);
            if (order.OrderStatus != OrderStatus.Created)
                return ResponseBuilder.Create<bool>(APIResponseCode.InvalidOrderStatus, false);
            #endregion
            int deductStock = order.BuyCount;
            bool isGroupOrder = false;
            bool isNeedRollBackOfferedNumber = false;
            string resourceId = string.Format("cancelOrder_{0}", order.ID);
            int lockExpire = 1000;
            using (var lockResult = distributedCache.DistributedLock(resourceId, lockExpire))
            {
                if (!lockResult.GetLockResult())
                    return ResponseBuilder.Create<bool>(APIResponseCode.ResourceBusy, false);
                List<OrderItemLog> logs = new List<OrderItemLog>();
                OrderItemLog orderLog = new OrderItemLog(order);
                orderLog.OldOrderStatus = order.OrderStatus;
                orderLog.NewOrderStatus = OrderStatus.UserCanceled;
                orderLog.Content = "用户取消订单";
                logs.Add(orderLog);
                order.OrderStatus = OrderStatus.UserCanceled;
                order.UserCancelTime = DateTime.Now;

                #region 拼团业务
                //拼团逻辑
                if (order.TuanType == TuanType.Group && order.GroupId > 0)
                {
                    //获取拼团信息
                    var groupInfo = await _groupFoundRepository.GetGroupDetail(order.MallId, order.TuanId, order.GroupId);
                    if (groupInfo == null)
                    {
                        return ResponseBuilder.Create<bool>(APIResponseCode.GroupIsNotExist, false);
                    }
                    isGroupOrder = true;
                    order.GroupStatus = GroupStatus.None;
                    //拼团处于拼单中需回滚参团人数
                    if (groupInfo.GroupStatus == GroupStatus.Spelling)
                    {
                        isNeedRollBackOfferedNumber = true;
                    }
                    //拼主
                    if (order.UserId == groupInfo.UserId)
                    {
                        deductStock = deductStock + groupInfo.GroupPeopleNumber - 1;
                    }
                    else
                    {
                        deductStock = deductStock - 1;
                    }
                }
                #endregion

                List<OrderItem> orderItems = await _orderItemRepository.GetOrderItemsByOrderIdAsync(order.ID);
                if (orderItems == null || orderItems.Count == 0)
                    return ResponseBuilder.Create<bool>(APIResponseCode.OrderItemNotFound, false);
                foreach (var orderItem in orderItems)
                {
                    OrderItemLog itemLog = new OrderItemLog(orderItem);
                    itemLog.OldOrderStatus = orderItem.OrderStatus;
                    itemLog.NewOrderStatus = OrderStatus.UserCanceled;
                    itemLog.Content = "用户取消订单";
                    logs.Add(itemLog);
                    orderItem.OrderStatus = OrderStatus.UserCanceled;
                }
                bool success = await UpdateOrderClosedAsync(order, orderItems, logs);
                if (success)
                {
                    #region 取消订单后续处理

                    //获取团购扩展表
                    var orderExtend = _orderExtendRepository.GetByIdSync(order.ID);

                    if (deductStock > 0)
                    {
                        await _tuanService.CreateRollbackStockTaskAsync(order.TuanId, deductStock, order.ID, OrderStatus.UserCanceled);
                    }

                    //团购用户购买数
                    if (orderExtend != null && orderExtend.BuyLimitExtend != null)
                    {
                        //全局限购
                        if (orderExtend.BuyLimitExtend.GeneralDeducted)
                        {
                            await _tuanService.CreateRollbackUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, OrderStatus.UserCanceled);

                        }
                        //每月限购
                        if (orderExtend.BuyLimitExtend.MonthDeducted)
                        {
                            await _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, OrderStatus.UserCanceled, BuyLimitType.Month);
                        }
                        else if (orderExtend.BuyLimitExtend.WeekDeducted)
                        {
                            await _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, OrderStatus.UserCanceled, BuyLimitType.Week);
                        }
                        else if (orderExtend.BuyLimitExtend.DayDeducted)
                        {
                            await _tuanService.CreateRollbackCyclicUserBuyLimitTaskAsync(order.TuanId, order.UserId, order.BuyCount, order.ID, OrderStatus.UserCanceled, BuyLimitType.Day);
                        }
                    }

                    //拼团订单回滚参团人数(拼团已过期不需回滚参团人数)
                    if (isNeedRollBackOfferedNumber)
                    {
                        await _tuanService.CreateRollbackOfferedNumberTaskAsync(order.GroupId, order.ID, OrderStatus.UserCanceled);
                    }
                    //拼团失败处理
                    if (isGroupOrder)
                    {
                        await _tuanService.CreateOfferedGroupFailedTaskAsync(order.GroupId, order.TuanId, order.ID, order.MallId);
                    }

                    //创建营销活动回滚订单任务
                    if (orderExtend != null && orderExtend.ActivityRuleIds != null && orderExtend.ActivityRuleIds.Count() > 0)
                    {
                        await _tuanService.CreateRollbackActivityOrderAsync(order.TuanId, order.UserId, order.MallId, order.ID);
                    }
                    return ResponseBuilder.Create<bool>(APIResponseCode.Success, true);
                    #endregion
                }
                return ResponseBuilder.Create<bool>(APIResponseCode.DBError, false);
            }
        }


        async Task<bool> UpdateOrderClosedAsync(Order order, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                List<object> update = new List<object>(orderItems);
                update.Add(order);
                return await _commonRepository.InsertAndUpdatesAsync(logs.ToArray(), update.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return false;
        }

        #endregion


        #region 查询团购明细信息

        /// <summary>
        /// 查询团购订单明细信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>> QueryOrderDetail(OrderDetailParam request)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<OrderDetailResponse, int>();
            var data = new OrderDetailResponse() { Order = new OrderDetailModel() };

            //参数判断
            if (request == null || request.MallId < 1 || string.IsNullOrEmpty(request.OrderItemId))
            {
                result = ResponseBuilder.Create(APIResponseCode.ParamsError, data);
                return result;
            }
            //获取这条订单明细
            var orderItem = await _orderItemRepository.GetOrderItemByIdAndMallId(request.OrderItemId, request.MallId);

            if (orderItem == null || string.IsNullOrEmpty(orderItem.OrderId))
            {
                //没有查询到数据，依然认为成功，只是返回数据为空
                result = ResponseBuilder.Create(APIResponseCode.Success, data);
                return result;
            }
            //执行sql查询，查询团购订单数据
            var order = await _orderRepository.GetOrderAsync(orderItem.OrderId);
            if (order == null || string.IsNullOrEmpty(order.ID) || order.MallId != request.MallId)
            {
                //没有查询到数据，依然认为成功，只是返回数据为空
                result = ResponseBuilder.Create(APIResponseCode.Success, data);
                return result;
            }
            data.Order = new OrderDetailModel()
            {
                CashPayStatus = order.CashPayStatus,
                Count = order.BuyCount,
                CreateTimestamp = order.CreateTimestamp,
                PayTimestamp = Tuan.Util.Common.ConvertDateTimeInt(order.PayTime),
                Id = order.ID,
                PayChannel = orderItem.PayChannel,
                OrderStatus = order.OrderStatus,
                PayCash = order.PayCash,
                TotalPrice = order.TotalPrice,
                TuanId = order.TuanId,
                OrderName = order.TuanName,
                TuanType = order.TuanType,
                GroupStatus = order.GroupStatus,
                ScorePrice = order.ScorePrice,
                UsedScore = order.UsedScore,
                ScoreStatus = order.ScoreStatus,
                UserId = order.UserId,
                UserMobile = order.UserMobile,
                NickName = order.NickName,
                MallId = order.MallId,
                RefundOrderId = orderItem.RefundOrderId
            };
            return ResponseBuilder.Create(APIResponseCode.Success, data);
        }
        #endregion

        #region 批量发券任务

        /// <summary>
        /// 订单项卡券发放状态查询任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool OnCouponDeliveryStatusTask(TaskRunInfo message)
        {
            //查询订单项
            OrderItem orderItem = _orderItemRepository.GetOrderItem(message.InfoId);
            if (orderItem == null)
            {
                return false;
            }
            if (orderItem.OrderStatus == OrderStatus.Deliveried || orderItem.OrderStatus == OrderStatus.DeliveryFailed)
            {
                return true;
            }
            List<string> itemIds = new List<string>();
            itemIds.Add(orderItem.ID);
            List<OrderGoodsInfo> goodsInfoList = _orderGoodsInfoRepository.GetGoodsInfosByOrderItemIds(itemIds);

            var batchSendResult = _batchDeliveryCouponRecordRep.GetListByOrderItemIdSync(orderItem.ID);

            var deliveringSendRecords = batchSendResult.Where(p => p.Status == DeliveryCouponResultStatus.Delivering).ToList();
            //存在发券中的批次，直接返回false
            if (deliveringSendRecords != null && deliveringSendRecords.Count > 0)
            {
                return false;
            }

            #region 处理分账相关业务


            try
            {
                var orderExtend = _orderExtendRepository.GetByIdSync(orderItem.OrderId);
                //订单支付分账
                if (orderExtend != null && orderExtend.EnableShareProfit)
                {
                    //获取团购订单
                    var tuanOrder = _orderRepository.GetOrder(orderItem.OrderId);
                    //合单支付，团购暂时只接有商圈收付通，一种分账的支付渠道
                    //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                    if (tuanOrder != null)
                    {
                        //获取团购商品信息
                        var tuanGoodsInfoList = _goodsInfoRepository.GetGoodsInfosSync(tuanOrder.TuanId);
                        //获取券信息
                        var resCoupon = CouponService.GetCouponListSync(tuanOrder.MallId, tuanOrder.UserId, orderItem.ID);
                        //支付中心抽佣支付账号Id
                        long mallCommissionMchId = 0;


                        //获取团购全局配置
                        var globalConfig = _globalConfigRepository.GetGlobalConfigSync(tuanOrder.MallId);
                        if (globalConfig != null && globalConfig.SharingConfig != null)
                        {
                            //设置抽佣账号
                            mallCommissionMchId = globalConfig.SharingConfig.MallCommissionMchId;
                        }
                        TuanShareDetail shareDetail = null;
                        foreach (var orderGoodsInfo in goodsInfoList)
                        {
                            if (orderGoodsInfo.CouponPutId <= 0)
                            {
                                continue;
                            }
                            var tuanGoodsInfo = tuanGoodsInfoList.Where(p => p.CouponPutId == orderGoodsInfo.CouponPutId).FirstOrDefault();

                            shareDetail = new TuanShareDetail()
                            {
                                ID = $"{orderItem.ID}{orderGoodsInfo.ID}",
                                MallId = tuanOrder.MallId,
                                TuanId = tuanOrder.TuanId,
                                TuanOrderId = orderItem.OrderId,
                                TuanOrderItemId = orderItem.ID,
                                PayOrderId = orderExtend.PayOrderId ?? "",
                                OrderName = tuanOrder.TuanName,
                                CouponPutId = tuanGoodsInfo.CouponPutId,
                                CouponId = orderGoodsInfo.CouponId,
                                CouponName = tuanGoodsInfo.Name,
                                TransactionId = tuanOrder.PayNumber ?? "",
                                CVRID = tuanGoodsInfo.CVRID,
                                GoodInfoId = tuanGoodsInfo.ID,
                                Channel = tuanOrder.PayChannel,
                                OrderGoodInfoId = orderGoodsInfo.ID,
                                CouponAmount = tuanGoodsInfo.CouponAmount,
                                MallCommissionRate = tuanGoodsInfo.MallCommissionRate,
                                MallCommissionMchId = mallCommissionMchId,
                                ShareStatus = TuanShareStatus.Waiting,
                                UpdateTime = DateTime.Now,
                                CreateTime = DateTime.Now,
                                PayTime = tuanOrder.PayTime,
                                OrderTime = tuanOrder.CreateTime,
                                UserId = tuanOrder.UserId,
                                NickName = tuanOrder.NickName ?? tuanOrder.UserName,
                                UserMobile = tuanOrder.UserMobile,
                                MallCommissionAmount = 0,
                                ShareAmount = 0,
                                CouponStatus = TuanCouponUseStatus.Normal
                            };

                            if (resCoupon != null)
                            {
                                var coupon = resCoupon.Find(x => x.CouponID == orderGoodsInfo.CouponId);
                                shareDetail.CouponRuleNo = coupon?.CouponRuleNo;
                            }

                            if (tuanGoodsInfo.MallCommissionRate > 0)
                            {
                                //计算抽佣金额，以分为单位
                                var mallCommissionCent = Math.Floor((tuanGoodsInfo.CouponAmount * tuanGoodsInfo.MallCommissionRate) / 100);
                                shareDetail.MallCommissionAmount = Convert.ToInt64(mallCommissionCent);
                            }
                            //计算分账金额
                            shareDetail.ShareAmount = tuanGoodsInfo.CouponAmount - shareDetail.MallCommissionAmount;

                            //插入记录
                            _tuanShareDetailRepository.InsertOrUpdateSync(shareDetail, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                _log.Error("订单号{0}券生成券分账明细执行异常:{1}", orderItem.ID, ex);
            }
            #endregion

            List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.Where(g => g.OrderItemId == orderItem.ID && g.CouponId == 0).ToList();
            //发券失败
            if (toDeliveryGoodsList != null && toDeliveryGoodsList.Count > 0)
            {
                if (goodsInfoList.Count == toDeliveryGoodsList.Count)
                {
                    //记录发券结果
                    var deliveryFailedResult = batchSendResult.Where(p => p.Status == DeliveryCouponResultStatus.Fail).ToList();
                    if (deliveryFailedResult != null && deliveryFailedResult.Count == batchSendResult.Count)
                    {
                        orderItem.OrderStatus = OrderStatus.DeliveryFailed;
                        //发券失败
                        try
                        {
                            List<object> update = new List<object>(1);
                            update.Add(orderItem);
                            return _commonRepository.Update(update.ToArray());
                        }
                        catch (Exception ex)
                        {
                            _log.Error("订单号{0}券发放状态任务执行异常:{1}", orderItem.ID, ex);
                            return false;
                        }
                    }
                }
                else
                {
                    //记录发券结果
                    var deliveryFailedResult = batchSendResult.Where(p => p.Status == DeliveryCouponResultStatus.Partial).ToList();
                    if (deliveryFailedResult != null && deliveryFailedResult.Count > 0)
                    {
                        //部分发券
                        orderItem.OrderStatus = OrderStatus.Partial;
                        try
                        {
                            List<object> update = new List<object>(1);
                            update.Add(orderItem);
                            return _commonRepository.Update(update.ToArray());
                        }
                        catch (Exception ex)
                        {
                            _log.Error("订单号{0}券发放状态任务执行异常:{1}", orderItem.ID, ex);
                            return false;
                        }
                    }
                }
            }
            else
            {
                //发券成功
                try
                {
                    orderItem.OrderStatus = OrderStatus.Deliveried;
                    List<object> update = new List<object>(1);
                    update.Add(orderItem);
                    return _commonRepository.Update(update.ToArray());
                }
                catch (Exception ex)
                {
                    _log.Error("订单号{0}券发放状态任务执行异常:{1}", orderItem.ID, ex);
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 添加批次发券任务Task
        /// </summary>
        /// <param name="toDeliveryItem"></param>
        /// <param name="toDeliveryGoodsList"></param>
        /// <returns></returns>
        bool AddBatchDeliveryCouponTask(OrderItem toDeliveryItem, List<OrderGoodsInfo> toDeliveryGoodsList)
        {
            //创建批次卡券任务
            //商品信息计数器
            int orderGoodsCounter = 0;
            //批次计数器
            int batchCounter = 0;
            List<long> goodsIdList = new List<long>();
            foreach (OrderGoodsInfo goodsInfo in toDeliveryGoodsList)
            {
                orderGoodsCounter += 1;
                goodsIdList.Add(goodsInfo.ID);

                if (orderGoodsCounter % SingleDeliveryCouponMaxLimit == 0)
                {
                    batchCounter += 1;
                    Hashtable context = new Hashtable();
                    context.Add("CouponBatchId", batchCounter);
                    context.Add("OrderGoodsList", JsonConvert.SerializeObject(goodsIdList));
                    goodsIdList = new List<long>();

                    _taskCenter.CreateTask(new TaskInfo
                    {
                        Key = TaskConstant.BatchDeliveryCouponTaskKey,
                        Id = toDeliveryItem.ID,
                        IsNeedGuid = true,
                        Context = context
                    });

                }
            }
            //订单项中商品数小于20
            if (goodsIdList.Count > 0 && goodsIdList.Count < SingleDeliveryCouponMaxLimit)
            {
                batchCounter += 1;
                Hashtable context = new Hashtable();
                context.Add("OrderGoodsList", JsonConvert.SerializeObject(goodsIdList));
                context.Add("CouponBatchId", batchCounter);

                _taskCenter.CreateTask(new TaskInfo
                {
                    Key = TaskConstant.BatchDeliveryCouponTaskKey,
                    Id = toDeliveryItem.ID,
                    IsNeedGuid = true,
                    Context = context
                });
            }
            return true;
        }



        /// <summary>
        /// 批次发放卡券任务
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool OnBatchDeliveryCouponTask(TaskRunInfo message)
        {
            APIResponseCode code = APIResponseCode.Success;

            if (message.IsExpire())
            {
                code = BatchDeliveryCouponFailed(message.InfoId);
            }
            else
            {
                code = BatchDeliveryCoupon(message);
            }
            return code == APIResponseCode.Success;
        }

        /// <summary>
        /// 发券过期
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        APIResponseCode BatchDeliveryCouponFailed(string orderItemId)
        {
            string resourceId = GetDeliveryResourceId(orderItemId);
            int expire = 100;
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                    return APIResponseCode.ResourceBusy;
            }
            List<OrderItem> deliverFailedItems = new List<OrderItem>();
            //查询订单项
            OrderItem orderItem = _orderItemRepository.GetOrderItem(orderItemId);
            if (orderItem == null)
            {
                return APIResponseCode.OrderItemNotFound;
            }
            if (orderItem.OrderStatus != OrderStatus.Payed)
            {
                return APIResponseCode.Success;
            }
            orderItem.OrderStatus = OrderStatus.DeliveryFailed;
            deliverFailedItems.Add(orderItem);
            bool updateSuccess = false;
            try
            {
                updateSuccess = _commonRepository.InsertAndUpdates(null, deliverFailedItems.ToArray());
            }
            catch (Exception ex)
            {
                _log.Error("团购批量发券失败异常, orderItemId:{0}, {1}", orderItemId, ex);
                return APIResponseCode.DBError;
            }
            if (!updateSuccess)
                return APIResponseCode.DBError;
            return APIResponseCode.Success;
        }


        /// <summary>
        /// 为订单发券
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        APIResponseCode BatchDeliveryCoupon(TaskRunInfo message)
        {
            //查询订单项
            OrderItem orderItem = _orderItemRepository.GetOrderItem(message.InfoId);
            if (orderItem == null)
            {
                return APIResponseCode.OrderItemNotFound;
            }
            //获取订单商品
            string orderGoodsListStr = message.Context["OrderGoodsList"].ToString();
            string couponBatchIdStr = message.Context["CouponBatchId"].ToString();
            //批次Id
            int couponBatchId = 0;
            if (string.IsNullOrEmpty(orderGoodsListStr) || int.TryParse(couponBatchIdStr, out couponBatchId) == false)
            {
                return APIResponseCode.Success;
            }
            var orderGoodsIds = JsonConvert.DeserializeObject<List<long>>(orderGoodsListStr).ToList();
            if (orderGoodsIds == null || orderGoodsIds.Count <= 0)
            {
                return APIResponseCode.NoGoodsInfos;
            }
            //获取订单项下该批次订单商品信息
            List<OrderGoodsInfo> goodsInfoList = _orderGoodsInfoRepository.GetGoodsInfosByIds(orderGoodsIds);
            if (goodsInfoList == null || goodsInfoList.Count <= 0)
            {
                return APIResponseCode.NoGoodsInfos;
            }
            //获取该批次待发券商品列表
            List<OrderGoodsInfo> toDeliveryGoodsList = goodsInfoList.Where(g => g.OrderItemId == orderItem.ID).ToList();
            //券已全部发放完毕，直接返回true
            if (toDeliveryGoodsList == null || toDeliveryGoodsList.Count <= 0)
            {
                return APIResponseCode.Success;
            }
            //获取锁
            string resourceId = GetDeliveryResourceId(message.InfoId);
            int expire = goodsInfoList.Count * 100;//锁过期时间
            using (var lockResult = distributedCache.DistributedLock(resourceId, expire))
            {
                if (!lockResult.GetLockResult())
                {
                    return APIResponseCode.ResourceBusy;
                }

                bool success = BatchDeliveryAndUpdate(orderItem, toDeliveryGoodsList, couponBatchId);
                if (success)
                {
                    JoinSuccess(mallId: orderItem.MallId, userId: orderItem.UserId, true);

                    //添加订单项卡券状态查询任务
                    _taskCenter.CreateTask(new TaskInfo
                    {
                        Key = TaskConstant.CouponDeliveryStatusTaskKey,
                        Id = orderItem.ID,
                        IsNeedGuid = true
                    });

                    //添加订单发券状态查询任务
                    _taskCenter.CreateTask(new TaskInfo
                    {
                        Key = TaskConstant.OrderSendCouponStatusTaskKey,
                        Id = orderItem.OrderId,
                        IsNeedGuid = true
                    });
                    return APIResponseCode.Success;
                }
                return APIResponseCode.Error;
            }
        }

        #region 判断是否有发券成功

        #region 活动报名成功处理
        /// <summary>
        /// 参团报名成功处理
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="isRemind">是否提醒</param>
        private void JoinSuccess(long mallId, long userId, bool isRemind)
        {
            try
            {
                // 判断是否有数据
                bool exists = _orderRecordRepository.ExistsSync(userId, mallId);
                if (!exists)
                {
                    // 没有数据则添加
                    var record = new Mc.Tuan.Entity.OrderRecord
                    {
                        UserID = userId,
                        MallID = mallId,
                        IsRemaind = isRemind,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now
                    };
                    _orderRecordRepository.AddSync(record);
                }
                else
                {
                    // 有数据则更新提醒状态
                    _orderRecordRepository.UpdateRemindStatusSync(userId, mallId, isRemind);
                }
            }
            catch
            {

            }
        }
        #endregion 

        #endregion


        /// <summary>
        /// 批次发券
        /// </summary>
        /// <param name="orderItem"></param>
        /// <param name="goodsInfoList"></param>
        /// <param name="batchId"></param>
        /// <param name="couponInfos"></param>
        /// <returns></returns>
        bool BatchDeliveryAndUpdate(OrderItem orderItem, List<OrderGoodsInfo> goodsInfoList, int batchId, List<SendCouponModel> couponInfos = null)
        {
            //是否需要重试发券
            bool isNeedReDelivery = false;

            bool updateSuccess = false;

            bool isDeliverySuccess = false;

            bool goodsNotNull = false;
            List<OrderGoodsInfo> deliveried = null;

            //券批次发放记录
            BatchDeliveryCouponRecord deliveryCouponRecord = new BatchDeliveryCouponRecord()
            {
                ID = $"{orderItem.ID}_{batchId}",
                BatchId = batchId,
                OrderID = orderItem.OrderId,
                OrderItemID = orderItem.ID,
                CreateTime = DateTime.Now,
                MallId = orderItem.MallId,
                ErrorRecords = new List<DeliveryErrorRecord>()
            };

            if (goodsInfoList == null || goodsInfoList.Count == 0)
            {
                isDeliverySuccess = true;
            }
            else
            {
                var res = DoBatchDeliveryV2(orderItem, goodsInfoList, batchId, couponInfos);

                //是否需要重试发券------------------有发券中的状态
                isNeedReDelivery = res.IsNeedReDelivery;

                if (res.DeliveryedCoupons != null && res.DeliveryedCoupons.Count > 0)
                {
                    foreach (var couponInfo in res.DeliveryedCoupons)
                    {
                        //更新卡券Id
                        foreach (var deliveriedGoodsInfo in goodsInfoList.Where(g => g.CouponPutId == couponInfo.CouponPutId))
                        {
                            deliveriedGoodsInfo.CouponId = couponInfo.CouponId;
                            if (deliveried == null)
                                deliveried = new List<OrderGoodsInfo>();
                            deliveried.Add(deliveriedGoodsInfo);
                        }
                    }

                    goodsNotNull = deliveried != null && deliveried.Count > 0;
                    //没有报错，并且不需要,并且发券成功数量和商品数一致，代表发券成功
                    if (res.HasFailed == false && goodsNotNull && deliveried.Count == goodsInfoList.Count && isNeedReDelivery == false)
                    {
                        isDeliverySuccess = true;
                    }
                }
                //错误
                if (res.ErrorRecords != null && res.ErrorRecords.Count > 0)
                {
                    deliveryCouponRecord.ErrorRecords.AddRange(res.ErrorRecords);
                }
            }
            //包含发券成功
            if (goodsNotNull)
            {
                //中间状态
                //需要重试：发券中-----------部分发券成功，部分发券失败，以及部分发券中
                if (isNeedReDelivery)
                {
                    orderItem.OrderStatus = OrderStatus.Delivering;
                    updateSuccess = UpdateOrderDelivery(orderItem, null, deliveried);

                    deliveryCouponRecord.Status = DeliveryCouponResultStatus.Delivering;

                    //更新
                    _batchDeliveryCouponRecordRep.FindOneAndUpdateRecord(deliveryCouponRecord);

                    return false;
                }
                else
                {
                    //最终状态---发券全成功或者只有成功和发券失败两种最终状态

                    updateSuccess = UpdateOrderDelivery(null, null, deliveried);

                    //最终状态---发券成功
                    //发券成功，更新成功，则直接返回true
                    if (isDeliverySuccess)
                    {
                        deliveryCouponRecord.Status = DeliveryCouponResultStatus.Success;
                    }
                    else
                    {
                        //全是最终状态--部分成功以及包含发券失败
                        deliveryCouponRecord.Status = DeliveryCouponResultStatus.Partial;
                    }
                    //更新
                    _batchDeliveryCouponRecordRep.FindOneAndUpdateRecord(deliveryCouponRecord);
                    return updateSuccess;
                }
            }
            //最终状态---发券失败,直接返回true
            //有报错并且不需要重试
            if (isDeliverySuccess == false && isNeedReDelivery == false)
            {
                deliveryCouponRecord.Status = DeliveryCouponResultStatus.Fail;
                //更新
                _batchDeliveryCouponRecordRep.FindOneAndUpdateRecord(deliveryCouponRecord);
                return true;
            }

            //中间状态
            //发券中 ,返回false
            if (isNeedReDelivery)
            {
                //更新
                deliveryCouponRecord.Status = DeliveryCouponResultStatus.Delivering;
                _batchDeliveryCouponRecordRep.FindOneAndUpdateRecord(deliveryCouponRecord);

                //更新订单项状态
                orderItem.OrderStatus = OrderStatus.Delivering;
                List<object> update = new List<object>(1);
                update.Add(orderItem);
                updateSuccess = _commonRepository.Update(update.ToArray());
                return false;
            }
            return false;
        }


        /// <summary>
        /// 批次发放券
        /// </summary>
        /// <param name="orderItem"></param>
        /// <param name="goodsInfoList"></param>
        /// <param name="couponInfos"></param>
        /// <param name="batchId">批次Id</param>
        /// <returns></returns>
        private DeliveryCouponResultDto DoBatchDeliveryV2(OrderItem orderItem, IEnumerable<OrderGoodsInfo> goodsInfoList, int batchId, List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel> couponInfos = null)
        {
            //Thread.Sleep(TimeSpan.FromSeconds(10));
            //多张领券

            DeliveryCouponResultDto result = new DeliveryCouponResultDto()
            {
                HasFailed = false,
                IsNeedReDelivery = false,
                DeliveryedCoupons = new List<DeliveryCouponInfo>(),
                ErrorRecords = new List<DeliveryErrorRecord>()
            };

            var request = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
            request.IsAllSuccess = false;
            request.MallID = orderItem.MallId;
            request.ChangeChannel = CouponChangeChannelV2.Groupbuy;
            request.ChangePlatform = orderItem.DataSource.ToChangePlatformV2();
            //默认为已领取，couponInfos！=null表示是重发券，重发时状态设置为未领取
            request.ReceiveState = couponInfos == null ? CouponCenter.Enum.ReceiveState.Receive : CouponCenter.Enum.ReceiveState.NotReceive;
            request.UserList = new List<SendCoupon_UserInfo>();
            foreach (OrderGoodsInfo goodsInfo in goodsInfoList)
            {
                string traceId = $"{orderItem.ID}{goodsInfo.ID}";
                if (request.UserList.All(a => a.TraceID != traceId))
                {
                    request.UserList.Add(new SendCoupon_UserInfo
                    {
                        BussinessID = orderItem.ID,
                        NickName = orderItem.NickName,
                        UserName = orderItem.UserName,
                        Mobile = orderItem.UserMobile,
                        UserID = orderItem.UserId,
                        TraceID = traceId,
                        PICMID = goodsInfo.CouponPutId,
                    });
                }
            }
            try
            {
                var response = Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCouponSync(request);
                if (response == null || response.Data == null || response.Data.Count == 0)
                {
                    result.HasFailed = true;
                    result.IsNeedReDelivery = true;
                    return result;
                }

                var getResponseList = response.Data;
                if (getResponseList != null && getResponseList.Count > 0)
                {
                    foreach (var getResponse in getResponseList)
                    {
                        if (getResponse != null)
                        {
                            if (getResponse.SendResult == Coupon.API.ContractModel.Enum.SendResultStatus.Sending)
                            {
                                result.IsNeedReDelivery = true;
                                result.ErrorRecords.Add(new DeliveryErrorRecord
                                {
                                    BussinessID = getResponse.BussinessID,
                                    PICMID = getResponse.PICMID,
                                    ErrorMsg = getResponse.CodeMsg,
                                    ErrorCode = (int)getResponse.Code,
                                    SendResult = DeliveryCouponResultStatus.Delivering
                                });
                                continue;
                            }
                            else if (getResponse.SendResult == Coupon.API.ContractModel.Enum.SendResultStatus.Failure)
                            {
                                result.HasFailed = true;
                                result.ErrorRecords.Add(new DeliveryErrorRecord
                                {
                                    BussinessID = getResponse.BussinessID,
                                    PICMID = getResponse.PICMID,
                                    ErrorMsg = getResponse.CodeMsg,
                                    ErrorCode = (int)getResponse.Code,
                                    SendResult = DeliveryCouponResultStatus.Fail
                                });
                                continue;
                            }
                            else if (getResponse.SendResult == Coupon.API.ContractModel.Enum.SendResultStatus.Success)
                            {
                                result.DeliveryedCoupons.Add(new DeliveryCouponInfo()
                                {
                                    CouponPutId = getResponse.PICMID,
                                    CouponId = getResponse.CVIID
                                });
                            }
                            if (couponInfos != null)
                            {
                                couponInfos.Add(getResponse);
                            }
                        }
                    }
                    if (goodsInfoList.Count() > getResponseList.Count && result.IsNeedReDelivery == false)
                    {
                        result.IsNeedReDelivery = true;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw;
            }
        }


        #endregion

        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListResponse, int>> GetOrderList(GetOrderListParam request)
        {
            var result = new OrderListResponse();
            if (request == null || !request.PayStartTime.HasValue || !request.PayEndTime.HasValue)
                return ResponseBuilder.Create(APIResponseCode.ParamsError, result);
            if (request.PayEndTime.Value <= request.PayStartTime.Value)
            {
                return ResponseBuilder.Create(APIResponseCode.ParamsError, result);
            }
            var mallIdList = new List<long>();
            if (request.MallID < 1)
            {
                if (!string.IsNullOrEmpty(request.MainID))
                {
                    var mallResult = await Mc.Mall.Client.APIClient.GetInstance.GetMallInfoList(new Mall.Service.ContractModel.GetMallInfoListRequest() { MainID = request.MainID });
                    if (mallResult.Code != 1 || mallResult.Data == null || mallResult.Data.Count < 1)
                    {
                        return ResponseBuilder.Create(APIResponseCode.ParamsError, result);
                    }
                    mallIdList = mallResult.Data.Select(o => o.MallID).ToList();
                }
            }
            else
            {
                mallIdList.Add(request.MallID);
            }
            if (mallIdList.Count < 1)
                return ResponseBuilder.Create(APIResponseCode.MallIdEmpty, result);
            if (request.SearchType == 2)
            {
                return await GetRefundOrderList(request, mallIdList);
            }
            var orderList = await _orderRepository.GetMallOrderListAsync(mallIdList: mallIdList, startTime: request.PayStartTime, endTime: request.PayEndTime, pageingID: request.PreviousID, tuanID: request.TuanID, orderId: request.OrderID, orderItemId: request.OrderItemID, pageSize: request.Count);
            if (orderList != null && orderList.Count > 0)
            {
                var orderIdList = orderList.Select(o => o.OrderID).Distinct().ToList();
                var orederExtends = await _orderExtendRepository.GetByIds(orderIdList);
                var previousID = "";
                var list = new List<OrderListItem>();
                OrderListItem orderListItem = null;
                foreach (var item in orderList)
                {
                    var isHasRefund = string.IsNullOrEmpty(item.RefundOrderId) ? false : true;
                    orderListItem = new OrderListItem();
                    try
                    {
                        var oe = orederExtends.FirstOrDefault(a => a.ID == item.OrderID);
                        orderListItem.PayOrderId = oe?.PayOrderId ?? "";
                    }
                    catch
                    {

                    }
                    orderListItem.MallId = item.MallId;
                    orderListItem.TuanId = item.TuanId;
                    orderListItem.TuanName = item.TuanName;
                    orderListItem.OrderID = item.OrderID;
                    orderListItem.ItemNo = item.ID;
                    orderListItem.PayTime = item.PayTime;
                    orderListItem.BuyQuantity = 1;
                    orderListItem.Mobile = item.UserMobile;
                    orderListItem.UserName = string.IsNullOrEmpty(item.UserName) ? item.NickName : item.UserName;
                    orderListItem.PayAmount = item.ItemCash;
                    orderListItem.PayBonus = item.ItemScore;
                    orderListItem.PayStatus = (item.OrderStatus == 40 || item.OrderStatus == 60) ? 20 : 10;
                    orderListItem.HasRefund = isHasRefund;
                    orderListItem.RefundOrderId = item.RefundOrderId;
                    orderListItem.RefundBouns = 0;
                    orderListItem.RefundAmount = 0;
                    orderListItem.RefundTime = "";
                    if (isHasRefund)
                    {
                        orderListItem.RefundBouns = item.ItemScore;
                        orderListItem.RefundAmount = item.ItemCash;
                        orderListItem.RefundTime = item.RefundTime > DateTime.MinValue ? item.RefundTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    }
                    previousID = item.ID;
                    list.Add(orderListItem);
                }
                result.PreviousID = previousID;
                result.Orders = list;
                return ResponseBuilder.Create(APIResponseCode.Success, result);
            }

            return ResponseBuilder.Create(APIResponseCode.Success, result);
        }
        public async Task<Raven.Rpc.IContractModel.ResponseModel<OrderListResponse, int>> GetRefundOrderList(GetOrderListParam request, List<long> mallIdList)
        {
            var result = new OrderListResponse();
            if (request.PayEndTime.Value > request.PayStartTime.Value.AddDays(8))
            {
                return ResponseBuilder.Create(APIResponseCode.ParamsError, result);
            }
            // 先根据时间查询退单列表[找到退单Id集合，然后根据订单与订单子单查询]
            var refundOrderList = await _orderRepository.GetMallRefundOrderListAsync(mallIdList: mallIdList, startTime: request.PayStartTime, endTime: request.PayEndTime, pageingID: request.PreviousID, tuanID: request.TuanID, orderId: request.OrderID, pageSize: request.Count);
            if(refundOrderList != null && refundOrderList.Count > 0)
            {
                var refundIdList = refundOrderList.Select(o=>o.ID).Distinct().ToList();
                // 根据退单id集合查询查询
                var orderList = await _orderRepository.GetMallOrderListByRefundIdAsync(refundIdList);
                if (orderList != null && orderList.Count > 0)
                {
                    var orderIdList = orderList.Select(o => o.OrderID).Distinct().ToList();
                    var orederExtends = await _orderExtendRepository.GetByIds(orderIdList);
                    var previousID = "";
                    var list = new List<OrderListItem>();
                    OrderListItem orderListItem = null;
                    foreach (var item in orderList)
                    {
                        var isHasRefund = string.IsNullOrEmpty(item.RefundOrderId) ? false : true;
                        orderListItem = new OrderListItem();
                        try
                        {
                            var oe = orederExtends.FirstOrDefault(a => a.ID == item.OrderID);
                            orderListItem.PayOrderId = oe?.PayOrderId ?? "";
                        }
                        catch
                        {

                        }
                        orderListItem.MallId = item.MallId;
                        orderListItem.TuanId = item.TuanId;
                        orderListItem.TuanName = item.TuanName;
                        orderListItem.OrderID = item.OrderID;
                        orderListItem.ItemNo = item.ID;
                        orderListItem.PayTime = item.PayTime;
                        orderListItem.BuyQuantity = 1;
                        orderListItem.Mobile = item.UserMobile;
                        orderListItem.UserName = string.IsNullOrEmpty(item.UserName) ? item.NickName : item.UserName;
                        orderListItem.PayAmount = item.ItemCash;
                        orderListItem.PayBonus = item.ItemScore;
                        orderListItem.PayStatus = (item.OrderStatus == 40 || item.OrderStatus == 60) ? 20 : 10;
                        orderListItem.HasRefund = isHasRefund;
                        orderListItem.RefundOrderId = item.RefundOrderId;
                        orderListItem.RefundBouns = 0;
                        orderListItem.RefundAmount = 0;
                        orderListItem.RefundTime = "";
                        if (isHasRefund)
                        {
                            orderListItem.RefundBouns = item.ItemScore;
                            orderListItem.RefundAmount = item.ItemCash;
                            orderListItem.RefundTime = item.RefundTime > DateTime.MinValue ? item.RefundTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        }
                        previousID = item.ID;
                        list.Add(orderListItem);
                    }
                    result.PreviousID = previousID;
                    result.Orders = list;
                    return ResponseBuilder.Create(APIResponseCode.Success, result);
                }
            }

            return ResponseBuilder.Create(APIResponseCode.Success, result);
        }

    }

}
