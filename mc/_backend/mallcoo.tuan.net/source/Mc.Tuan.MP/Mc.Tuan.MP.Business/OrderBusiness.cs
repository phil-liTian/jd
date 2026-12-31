using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.PayCenter.Enum.Std;
using Mc.PayCenter.Protocol.Std;
using Mc.Tuan.AllClientService;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Repository;
using Mc.Tuan.TaskLib;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using System.Transactions;

namespace Mc.Tuan.MP.Business
{
    /// <summary>
    /// 订单信息业务逻辑
    /// </summary>
    public class OrderBusiness
    {

        static TaskCenter _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
        /// <summary>
        /// 订单
        /// </summary>
        private static OrderRepository OrderRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OrderRepository>(); }
        }
        /// <summary>
        /// 订单商品
        /// </summary>
        private static OrderItemRepository OrderItemRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OrderItemRepository>(); }
        }

        /// <summary>
        /// 退款订单
        /// </summary>
        private static RefundOrderRepository RefundOrderRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<RefundOrderRepository>(); }
        }

        /// <summary>
        /// 退款订单变更记录
        /// </summary>
        private static RefundOrderLogRepository RefundOrderLogRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<RefundOrderLogRepository>(); }
        }

        /// <summary>
        /// 订单商品
        /// </summary>
        private static RefundOrderItemRepository RefundOrderItemRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<RefundOrderItemRepository>(); }
        }
        /// <summary>
        /// 订单日志
        /// </summary>
        private static OrderItemLogRepository OrderItemLogRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OrderItemLogRepository>(); }
        }

        /// <summary>
        /// 团购券
        /// </summary>
        private static GoodsInfoRepository GoodsInfoRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<GoodsInfoRepository>(); }
        }
        /// <summary>
        /// 订单商品信息
        /// </summary>
        private static OrderGoodsInfoRepository OrderGoodsInfoRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<OrderGoodsInfoRepository>(); }
        }

        private static OrderExtendRepository OrderExtendRep => GlobalAppContext.ServiceProvider.GetRequiredService<OrderExtendRepository>();
        private static TuanRepository TuanRep => GlobalAppContext.ServiceProvider.GetRequiredService<TuanRepository>();
        private static CategoryRepository CategoryRep => GlobalAppContext.ServiceProvider.GetRequiredService<CategoryRepository>();
        private static ExportTaskRepository ExportRep => GlobalAppContext.ServiceProvider.GetRequiredService<ExportTaskRepository>();

        private static GroupFoundRepository GroupOrderRep => GlobalAppContext.ServiceProvider.GetRequiredService<GroupFoundRepository>();


        private static UserBuyCountRepository UserBuyCountRep => GlobalAppContext.ServiceProvider.GetRequiredService<UserBuyCountRepository>();

        private static GlobalConfigRepository GlobalConfigRep => GlobalAppContext.ServiceProvider.GetRequiredService<GlobalConfigRepository>();
        #region 订单

        static Log _log = new Log("OrderBusiness");

        /// <summary>
        /// 订单列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<OrderViewModel>, long>> GetList(long mallID, string beginCreateTime, string endCreateTime, string beginPayTime, string endPayTime, string id, string tuanId, string orderStatus, string payType, string keyword, string orderName, string tuanType, int pageIndex, int pageSize, string groupStatus, string scoreStatus, string activityId, string groupId, string userId, string sendCouponStatus)
        {
            var tuple = await OrderRep.GetList(mallID, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword, orderName, tuanType, pageIndex, pageSize, groupStatus, scoreStatus, activityId, groupId, userId, sendCouponStatus);
            var list = tuple.Item1.Select(o => o.ToSub<OrderViewModel, Order>()).ToList();
            var oids = list.Select(o => o.ID).ToList();
            if (oids.Any())
            {
                var orederExtends = await OrderExtendRep.GetByIds(oids);
                //获取订单所属退款单
                var refundOrderList = await RefundOrderRep.GetByMallIdAndOrderIds(oids, mallID);
                //获取订单明细表
                var orderItemList = await OrderItemRep.GetlistByOrderIds(oids);
                //获取订单子项Ids
                var orderItemIds = orderItemList.Select(p => p.ID).ToList();
                //获取订单商品信息表
                var orderGoodsInfoList = await OrderGoodsInfoRep.GetList(orderItemIds);


                //获取支付渠道信息列表
                var channelInfoList = await AllClientService.PayService.GetPayChannelSupportListAsync();

                list.ForEach(o =>
                {
                    var oe = orederExtends.FirstOrDefault(a => a.ID == o.ID);
                    o.BuyerMessage = oe?.BuyerMessage ?? "";
                    o.PayOrderId = oe?.PayOrderId ?? "";
                    o.TotalAmount = o.TuanPrice * o.BuyCount;
                    if (o.TuanType == Enum.TuanType.Group && o.GroupId > 0)
                    {
                        if (o.GroupMasterPrice > 0)
                        {
                            o.IsGroupMaster = true;
                            o.GroupDiscount = ((o.TuanPrice - o.GroupMasterPrice) * o.BuyCount).ToString();
                        }
                        else
                        {
                            o.IsGroupMaster = false;
                            o.GroupDiscount = ((o.TuanPrice - o.GroupPrice) * o.BuyCount).ToString();
                        }
                    }
                    else
                    {
                        o.GroupDiscount = "--";
                    }

                    o.MemberLevelDiscount = "--";

                    if (o.TuanType != TuanType.Group)
                    {
                        //会员优惠
                        if (oe.MemberDiscountPrice > 0)
                        {
                            o.MemberLevelDiscount = ((o.TuanPrice - oe.MemberDiscountPrice) * o.BuyCount).ToString();
                        }
                        //付费会员优惠
                        if (oe.PaidMemberDiscountPrice > 0)
                        {
                            o.MemberLevelDiscount = ((o.TuanPrice - oe.PaidMemberDiscountPrice) * o.BuyCount).ToString();
                        }
                    }
                    o.ScoreStatusDesc = GetScoreDeductStatusDesc(o.ScoreStatus);
                    o.GroupStatusDesc = GetGroupStatusDesc(o.GroupStatus);
                    o.OrderStatusDesc = GetOrderStatusDesc(o.OrderStatus);
                    o.ShareStatusDesc = oe.ShareStatus != TuanShareStatus.None ? oe.ShareStatus.GetDescription() : "--";

                    //退单信息
                    List<OrderRefundStatus> allowOrderStatus = new List<OrderRefundStatus> { OrderRefundStatus.AuditSuccess, OrderRefundStatus.WaitRefund, OrderRefundStatus.Refunded, OrderRefundStatus.ManualRefund };
                    var currentRefundOrders = refundOrderList.Where(a => a.OrderId == o.ID && allowOrderStatus.Contains(a.RefundStatus));

                    decimal refundTotalCash = 0;
                    decimal returnTotalScore = 0;
                    o.RefundDesc = "否";
                    if (currentRefundOrders != null && currentRefundOrders.Count() > 0)
                    {
                        refundTotalCash = currentRefundOrders.Sum(p => p.Cash);
                        returnTotalScore = currentRefundOrders.Sum(p => p.Score);
                        o.RefundDesc = "是";
                    }
                    o.RefundCash = refundTotalCash;
                    o.ReturnScore = returnTotalScore;

                    //发券信息

                    //获取订单所属订单项
                    var currentOrderItems = orderItemList.Where(p => p.OrderId == o.ID).ToList();
                    //获取订单子项Ids
                    var currentOrderItemIds = currentOrderItems.Select(p => p.ID).ToList();
                    //获取订单下所有的商品信息
                    var currentOrderGoodsInfo = orderGoodsInfoList.Where(p => currentOrderItemIds.Contains(p.OrderItemId)).ToList();

                    var totalCouponNum = 0;
                    var sendedCouponNum = 0;
                    //子订单数量
                    var orderItemNum = currentOrderItems.Count;

                    o.SendCouponDesc = "--";
                    o.SendCouponStatusDesc = "--";

                    if (o.OrderStatus == OrderStatus.Payed)
                    {
                        totalCouponNum = currentOrderGoodsInfo.Count();
                        sendedCouponNum = currentOrderGoodsInfo.Where(p => p.CouponId > 0).Count();
                        o.SendCouponDesc = sendedCouponNum.ToString() + "/" + totalCouponNum.ToString();
                        o.SendCouponStatusDesc = o.SendCouponStatus.GetDescription();
                    }

                    o.ChannelDesc = GetPayChannelDesc(channelInfoList, o.PayChannel);
                });
            }
            var tids = list.Select(o => o.TuanId);
            if (tids.Any())
            {
                var tuans = await TuanRep.GetByIds(tids);
                var categoryIds = tuans.Select(t => t.CategoryId).ToList();
                if (categoryIds.Any())
                {
                    var tuanCategories = await CategoryRep.GetByIds(categoryIds);
                    list.ForEach(o =>
                    {
                        var tuan = tuans.FirstOrDefault(t => t.ID == o.TuanId);
                        if (tuan != null)
                        {
                            var category = tuanCategories.FirstOrDefault(tc => tc.ID == tuan.CategoryId);
                            o.TuanCategoryName = category?.Name;
                        }
                    });
                }
            }
            Tuple<List<OrderViewModel>, long> res = new Tuple<List<OrderViewModel>, long>(list, tuple.Item2);
            return res;
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public static async Task<Order> GetOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;

            return await OrderRep.Get(orderId);
        }

        #endregion

        #region 订单商品
        /// <summary>
        /// 订单商品列表不分页
        /// </summary>
        /// <returns></returns>
        public static async Task<List<OrderItem>> GetOrderItemList(string orderId)
        {
            var list = await OrderItemRep.GetList(orderId);
            return list;
        }


        public static async Task<List<OrderItem>> GetOrderItemListByOrderIdList(IEnumerable<string> oids)
        {
            var list = await OrderItemRep.GetlistByOrderIds(oids);
            return list;
        }

        /// <summary>
        /// 获取团购券信息
        /// </summary>
        /// <returns></returns>
        public static async Task<List<OrderGoodsInfo>> GetCoupons(string orderId, OrderItem orderItem, string refundOrderId)
        {
            List<OrderGoodsInfo> orderGoodList = new List<OrderGoodsInfo>();
            if (orderItem == null)
            {
                orderItem = await OrderItemRep.GetByRefundOrderId(orderId, refundOrderId);
                if (orderItem == null)
                {
                    return orderGoodList;
                }
            }
            //获取订单信息
            var order = await OrderRep.Get(orderId);
            if (order == null)
            {
                return orderGoodList;
            }
            string orderItemId = orderItem.ID;
            //获取订单项商品信息
            orderGoodList = await OrderGoodsInfoRep.GetListByOrderItemId(orderItemId);
            if (orderGoodList == null || orderGoodList.Count <= 0)
            {
                return orderGoodList;
            }
            //获取券信息
            var resCoupon = await CouponService.GetCouponList(order.MallId, order.UserId, orderItemId);
            //券投放Id集合
            var putIds = new List<long>();
            orderGoodList.ForEach(ogi =>
            {
                putIds.Add(ogi.CouponPutId);
            });
            var resCouponRuleDatas = await CouponService.GetRuleByMallIDAndPutIDs(order.MallId, putIds);

            //为订单商品信息赋值
            foreach (var itemOrderGoods in orderGoodList)
            {
                string couponName = string.Empty;

                itemOrderGoods.Extended = new DynamicDictionary();

                itemOrderGoods.Extended.CouponRuleNo = "--";
                itemOrderGoods.Extended.CouponRuleNo = "--";
                itemOrderGoods.Extended.CouponListMpUrl = "";
                itemOrderGoods.Extended.CouponDetailMpUrl = "";
                //首先获取券详情
                if (itemOrderGoods.CouponId > 0)
                {
                    if (resCoupon != null)
                    {
                        var coupon = resCoupon.Find(x => x.CouponID == itemOrderGoods.CouponId);
                        itemOrderGoods.CouponName = coupon.Name;
                        itemOrderGoods.Extended.CouponType = coupon.Type.GetDesc();
                        itemOrderGoods.Extended.CouponState = coupon.UseState;
                        itemOrderGoods.Extended.CouponStatus = coupon.UseState.GetDesc();
                        itemOrderGoods.Extended.CouponRuleNo = coupon.CouponRuleNo;
                    }
                    itemOrderGoods.Extended.DeliveryCouponStatus = "发券成功";
                    itemOrderGoods.Extended.DeliveryCouponState = OrderStatus.Deliveried;
                }
                else
                {
                    if (resCouponRuleDatas != null)
                    {
                        //获取券信息
                        var couponRule = resCouponRuleDatas.Find(x => x.PICMID == itemOrderGoods.CouponPutId);
                        if (couponRule != null)
                        {
                            itemOrderGoods.CouponName = couponRule.Name;
                            itemOrderGoods.Extended.CouponType = couponRule.Type.GetDescription();
                            itemOrderGoods.Extended.CouponRuleNo = couponRule.RuleNo;
                        }
                        itemOrderGoods.Extended.CouponState = UseCouponState.None;
                        itemOrderGoods.Extended.CouponStatus = "--";
                    }
                    //判断发券状态
                    if (orderItem.OrderStatus == OrderStatus.Payed)
                    {
                        itemOrderGoods.Extended.DeliveryCouponStatus = "未发券";
                        itemOrderGoods.Extended.DeliveryCouponState = OrderStatus.Payed;
                    }
                    else if (orderItem.OrderStatus == OrderStatus.Delivering)
                    {
                        itemOrderGoods.Extended.DeliveryCouponStatus = "发券中";
                        itemOrderGoods.Extended.DeliveryCouponState = OrderStatus.Delivering;
                    }
                    else if (orderItem.OrderStatus == OrderStatus.DeliveryFailed)
                    {
                        itemOrderGoods.Extended.DeliveryCouponStatus = "发券失败";
                        itemOrderGoods.Extended.DeliveryCouponState = OrderStatus.DeliveryFailed;
                    }
                    else
                    {
                        itemOrderGoods.Extended.DeliveryCouponStatus = "--";
                        itemOrderGoods.Extended.DeliveryCouponState = OrderStatus.Init;
                    }
                }

                if (itemOrderGoods.Extended.CouponRuleNo != "--")
                {
                    itemOrderGoods.Extended.CouponListMpUrl = ConfigContainer.SiteDomain_CardVoucherMP_Url + "CardVoucher/CardVoucherList?mallID=" + order.MallId + "&cvTypeID=0&groupID=1&ruleNo=" + itemOrderGoods.Extended.CouponRuleNo;

                    if (itemOrderGoods.CouponId > 0)
                    {
                        itemOrderGoods.Extended.CouponDetailMpUrl = ConfigContainer.SiteDomain_CardVoucherMP_Url + "CardVoucher/VoucherDetailsList?mallID=" + order.MallId + "&groupID=1&ruleNo=" + itemOrderGoods.Extended.CouponRuleNo
                         + "&businessID=" + orderItem.ID;
                    }
                }
            }
            return orderGoodList;
        }

        /// <summary>
        /// 订单商品列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<OrderItem>, long>> GetOrderItemList(long mallID, string beginCreateTime, string endCreateTime, string beginPayTime, string endPayTime, string id, string tuanId, string orderStatus, string payType, string keyword, string orderName, int pageIndex, int pageSize)
        {
            var tuple = await OrderItemRep.GetList(mallID, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword, orderName, pageIndex, pageSize);
            Tuple<List<OrderItem>, long> res = new Tuple<List<OrderItem>, long>(tuple.Item1, tuple.Item2);
            return res;
        }
        #endregion

        #region 退款订单
        /// <summary>
        /// 订单列表分页
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<RefundOrderViewModel>, long>> GetRefundOrderList(long mallID, string beginCreateTime, string endCreateTime, string beginRefundTime, string endRefundTime, string id, string tuanId, string orderRefundStatus, string payType, string keyword, string orderName, string tuanType, string orderId, int pageIndex, int pageSize, string scoreRefundStatus)
        {
            var tuple = await RefundOrderRep.GetList(mallID, beginCreateTime, endCreateTime, beginRefundTime, endRefundTime, id, tuanId, orderRefundStatus, payType, keyword, orderName, tuanType, orderId, pageIndex, pageSize, scoreRefundStatus);
            var list = tuple.Item1.Select(o => o.ToSub<RefundOrderViewModel, RefundOrder>()).ToList();
            var tids = list.Select(o => o.TuanId).Distinct().ToList();
            if (tids.Any())
            {
                var tuans = await TuanRep.GetByIds(tids);
                var categoryIds = tuans.Select(t => t.CategoryId).ToList();
                //获取支付渠道信息列表
                var channelInfoList = await AllClientService.PayService.GetPayChannelSupportListAsync();
                List<Category> tuanCategories = new List<Category>();
                if (categoryIds.Any())
                {
                    tuanCategories = await CategoryRep.GetByIds(categoryIds);
                }
                list.ForEach(o =>
                {
                    var tuan = tuans.FirstOrDefault(t => t.ID == o.TuanId);
                    if (tuan != null && tuanCategories.Count > 0)
                    {
                        var category = tuanCategories.FirstOrDefault(tc => tc.ID == tuan.CategoryId);
                        o.TuanCategoryName = category?.Name;
                    }
                    o.ScoreRefundStatusDesc = GetScoreRefundStatusDesc(o.ScoreRefundStatus, o.RefundStatus);
                    o.CashRefundStatusDesc = GetCashRefundStatusDesc(o.RefundStatus);

                    o.ChannelDesc = GetPayChannelDesc(channelInfoList, o.PayChannel);
                });


            }
            Tuple<List<RefundOrderViewModel>, long> res = new Tuple<List<RefundOrderViewModel>, long>(list, tuple.Item2);
            return res;
        }
        #endregion

        #region 退款订单商品
        /// <summary>
        /// 退款订单商品列表不分页
        /// </summary>
        /// <returns></returns>
        public static async Task<List<RefundOrderItem>> GetRefundOrderItemList(string orderId)
        {
            var list = await RefundOrderItemRep.GetList(orderId);
            return list;
        }

        /// <summary>
        /// 团购退款订单审核
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> DoRefundAudit(string id, OrderRefundStatus status, long auditUserId, string auditUser)
        {
            RefundOrder refundOrder = await RefundOrderRep.Get(id);
            if (refundOrder == null)
            {
                throw new Exception("该团购退款单不存在");
            }
            var orderItems = await OrderItemRep.GetListByRefundOrderId(refundOrder.OrderId, id);
            if (orderItems == null || orderItems.Count <= 0)
            {
                throw new Exception("订单不存在");
            }
            string content = string.Empty;
            bool isReturnScore = false;
            var nowTime = DateTime.Now;

            foreach (var orderItem in orderItems)
            {
                // CardVoucher.ContractModel.Response res = new CardVoucher.ContractModel.Response();
                if (status == OrderRefundStatus.AuditFail)
                {
                    await CouponService.FreezeCouponAsyncV2(false, refundOrder.MallId, refundOrder.UserId, orderItem.ID,
                        auditUserId, auditUser);
                    //res = Mc.CardVoucher.Service.Client.APIClient.GetInstance.UpdateCouponStateSync(new CardVoucher.ContractModel.UpdateCouponStateParam()
                    //{
                    //    MallID = refundOrder.MallId,
                    //    UID = refundOrder.UserId,
                    //    BussinessID = orderItem.ID,
                    //    State = CardVoucher.Enum.State.Normal,
                    //    ChangeChannel = CardVoucher.Enum.CouponChangeChannel.Groupbuy,
                    //    ChangePeopleID = auditUserId,
                    //    ChangePeople = auditUser,
                    //    ChangePlatform = CardVoucher.Enum.CouponChangePlatform.MP,
                    //});
                    //if (res.Code != CardVoucher.Enum.Code.Success)
                    //{
                    //    throw new Exception(res.Message);
                    //}
                    content = string.Format("{0} 审核驳回", auditUser);
                    if (refundOrder.Score > 0)
                    {
                        refundOrder.ScoreRefundStatus = OrderResourceStatus.None;
                    }

                }
                else if (status == OrderRefundStatus.Refunded)
                {
                    if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                        throw new InvalidOperationException("请使用支付中心退款");
                    if (refundOrder.RefundType == OrderRefundType.User)
                    {
                        await CheckAndCancelCoupon(refundOrder.MallId, refundOrder.UserId, orderItem.ID, auditUser,
                            auditUserId);
                        content = string.Format("{0} 审核成功并退券成功", auditUser);
                    }
                    else
                    {
                        content = string.Format("{0} 审核成功并系统退款成功", auditUser);
                    }

                    orderItem.RefundTime = DateTime.Now;
                    refundOrder.RefundTime = DateTime.Now;
                }
                else if (status == OrderRefundStatus.AuditSuccess)
                {
                    //走支付中心自动退款流程
                    if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                    {
                        await CommitRefund(refundOrder, auditUser, auditUserId);
                        content = string.Format("{0} 审核成功,提交支付中心退款成功", auditUser);
                    }
                    else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        content = string.Format("{0} 审核成功,提交用户中心退积分成功", auditUser);
                    }
                    else
                    {
                        throw new InvalidOperationException("请使用团购手动退款");
                    }
                    if (refundOrder.Score > 0 && !isReturnScore)
                    {
                        isReturnScore = await CommitReturnScore(refundOrder);
                    }
                }

                //todo 如果是系统退款，此处需要更新所有订单项和订单的退款状态
                OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;

                OrderRefundStatus currentStatus = status;
                //全积分退款流程，并且退款审核成功
                if (status == OrderRefundStatus.AuditSuccess && refundOrder.Cash <= 0 && refundOrder.RefundFlow == OrderRefundFlow.FullScore)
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
                if (refundOrder.Score > 0 && status != OrderRefundStatus.AuditFail)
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
                refundOrder.AuditUser = auditUser;
                refundOrder.AuditUserId = auditUserId;
                refundOrder.AuditTime = nowTime;
                refundOrder.RefundStatus = currentStatus;

                RefundSuccess(orderItem, orderItemLog, refundOrder, refundOrderLog);
                //全积分退款流程，用户退款删除卡券
                if (status == OrderRefundStatus.AuditSuccess && refundOrder.RefundFlow == OrderRefundFlow.FullScore && refundOrder.RefundType == OrderRefundType.User)
                {
                    await CouponService.DeleteCouponAsyncV2(refundOrder.MallId, refundOrder.UserId, orderItem.ID, refundOrder.AuditUser, refundOrder.AuditUserId);
                }
            }

            //&& refundOrder.PayChannel==(int)PayChannel.WxBusinessCirclePay 支付全部支付渠道
            if (status == OrderRefundStatus.AuditSuccess )
            {
                //获取订单扩展表
                var orderExtend = await OrderExtendRep.GetAsync(refundOrder.OrderId);
                await AddOrderShareRefundHandleTaskAsync(refundOrder.MallId,refundOrder.OrderId,refundOrder.ID, orderExtend);
            }
            return true;
        }

        public static async Task<Dictionary<string, string>> BatchRefund(string[] ids, long auditUserId, string auditUser)
        {
            var resultDic = new Dictionary<string, string>();
            var refundOrders = await RefundOrderRep.GetByIds(ids);
            //未查到退款单的id
            var notExistsIds = ids.Where(x => !refundOrders.Select(a => a.ID).Contains(x)).ToList();
            if (notExistsIds.Any())
                notExistsIds.ForEach(id => resultDic.Add(id, "未找到退款单"));
            var rids = refundOrders.Select(a => a.ID).ToList();
            var oids = refundOrders.Select(a => a.OrderId).ToList();
            var orderItems = await OrderItemRep.GetByRefundOrderIds(oids, rids);
            //获取订单扩展表
            var orederExtends = await OrderExtendRep.GetByIds(oids);
            var status = OrderRefundStatus.AuditSuccess;
            foreach (var refundOrder in refundOrders)
            {
                bool isReturnScore = false;

                if (refundOrder.RefundFlow != OrderRefundFlow.PayCenter && refundOrder.RefundFlow != OrderRefundFlow.FullScore)
                {
                    resultDic.Add(refundOrder.ID, "请使用团购手动退款");
                    continue;
                }
                if (refundOrder.RefundStatus != OrderRefundStatus.Auditing)
                {
                    resultDic.Add(refundOrder.ID, "退款单状态不正确");
                    continue;
                }
                var orderItem =
                    orderItems.FirstOrDefault(x => x.OrderId == refundOrder.OrderId && x.RefundOrderId == refundOrder.ID);
                if (orderItem == null)
                {
                    resultDic.Add(refundOrder.ID, "未找到订单项");
                    continue;
                }
                try
                {
                    //refundOrder.RefundNumber = refundOrder.ID;
                    var content = string.Empty;

                    if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                    {
                        await CommitRefund(refundOrder, auditUser, auditUserId);
                        content = string.Format("{0} 审核成功,提交支付中心退款成功", auditUser);
                    }
                    else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        content = string.Format("{0} 审核成功,提交用户中心退积分成功", auditUser);
                    }

                    OrderItemLog orderItemLog = new OrderItemLog(orderItem);
                    orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                    orderItemLog.Content = content;


                    OrderRefundStatus currentStatus = status;

                    if (status == OrderRefundStatus.AuditSuccess && refundOrder.Cash <= 0 && refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        currentStatus = OrderRefundStatus.Refunded;
                    }
                    orderItemLog.NewRefundStatus = currentStatus;
                    orderItem.RefundStatus = currentStatus;

                    RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                    refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
                    refundOrderLog.NewOrderRefundStatus = currentStatus;
                    refundOrderLog.Content = content;

                    refundOrder.AuditUser = auditUser;
                    refundOrder.AuditUserId = auditUserId;
                    refundOrder.AuditTime = DateTime.Now;
                    refundOrder.RefundStatus = currentStatus;

                    //退积分
                    if (refundOrder.Score > 0 && !isReturnScore)
                    {
                        isReturnScore = await CommitReturnScore(refundOrder);

                        if (isReturnScore)
                        {
                            refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.Returned;
                            refundOrder.ScoreRefundStatus = OrderResourceStatus.Returned;

                            orderItemLog.NewScoreStatus = OrderResourceStatus.Returned;
                            orderItem.ScoreStatus = OrderResourceStatus.Returned;

                            if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                            {
                                orderItem.RefundTime = DateTime.Now;
                                refundOrder.RefundTime = DateTime.Now;
                            }
                        }
                        else
                        {
                            refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.ReturnFailed;
                            refundOrder.ScoreRefundStatus = OrderResourceStatus.ReturnFailed;
                            orderItemLog.NewScoreStatus = OrderResourceStatus.ReturnFailed;
                            orderItem.ScoreStatus = OrderResourceStatus.ReturnFailed;
                        }
                    }

                    RefundSuccess(orderItem, orderItemLog, refundOrder, refundOrderLog);

                    //全积分退款流程，用户退款删除卡券
                    if (status == OrderRefundStatus.AuditSuccess && refundOrder.RefundFlow == OrderRefundFlow.FullScore && refundOrder.RefundType == OrderRefundType.User)
                    {
                        await CouponService.DeleteCouponAsyncV2(refundOrder.MallId, refundOrder.UserId, orderItem.ID, refundOrder.AuditUser, refundOrder.AuditUserId);
                    }
                    resultDic.Add(refundOrder.ID, "审核成功");
                }
                catch (Exception ex)
                {
                    resultDic.Add(refundOrder.ID, ex.Message);
                }

                // && refundOrder.PayChannel == (int)PayChannel.WxBusinessCirclePay,支持全渠道分账
                if (status == OrderRefundStatus.AuditSuccess)
                {
                    var orderExtend= orederExtends.Where(p=>p.ID==refundOrder.OrderId).FirstOrDefault();
                    await AddOrderShareRefundHandleTaskAsync(refundOrder.MallId, refundOrder.OrderId, refundOrder.ID, orderExtend);
                }
            }
            return resultDic;
        }

        private static bool RefundSuccess(OrderItem orderItem, OrderItemLog orderItemLog, RefundOrder refundOrder, RefundOrderLog refundOrderLog)
        {
            try
            {
                using (var tx = new TransactionScope())
                {
                    if (!OrderItemLogRep.Insert(orderItemLog))
                    {
                        return false;
                    }
                    if (!OrderItemRep.Update(orderItem))
                    {
                        return false;
                    }
                    if (!RefundOrderRep.UpdateOrder(refundOrder))
                    {
                        return false;
                    }
                    if (RefundOrderLogRep.InsertRefundOrderLog(refundOrderLog))
                    {
                        tx.Complete();
                        return true;
                    }
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="businessId"></param>
        /// <param name="changePeople"></param>
        /// <param name="changePeopleId"></param>
        /// <returns></returns>
        static async Task CheckAndCancelCoupon(long mallId, long uid, string businessId, string changePeople, long changePeopleId)
        {
            var coupons = await CouponService.GetCouponList(mallId, uid, businessId);
            if (coupons != null && coupons.All(c => c.UseState == UseCouponState.GroupbuyCancel))
                return;
            var res = await CouponService.CanReturnCouponAsync(mallId, uid, businessId);
            //var res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CheckGroupbuyCancel(new CardVoucher.ContractModel.CheckGroupbuyCancelParam()
            //{
            //    MallID = mallId,
            //    UID = uid,
            //    BussinessID = businessId
            //});
            if (res.Code == 1)
            {
                var flag =
                    await CouponService.DeleteCouponAsyncV2(mallId, uid, businessId, changePeople, changePeopleId);
                //res = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CouponGetCancelByBussinessID(new CardVoucher.ContractModel.DTO.Lapp.CouponGetCancelByBussinessIDParam()
                //{
                //    MallID = mallId,
                //    UID = uid,
                //    BussinessID = businessId,
                //    ChangeChannel = CardVoucher.Enum.CouponChangeChannel.Groupbuy,
                //    ChangePeopleID = changePeopleId,
                //    ChangePeople = changePeople,
                //    ChangePlatform = CardVoucher.Enum.CouponChangePlatform.MP,
                //});
                if (!flag)
                {
                    throw new Exception(res.Message);
                }
            }
            else
            {
                throw new Exception(res.Message);
            }
        }
        /// <summary>
        /// 提交退款
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="opName"></param>
        /// <param name="opId"></param>
        /// <returns></returns>
        static async Task CommitRefund(RefundOrder refundOrder, string opName, long opId)
        {
            //合单支付，支持分账,采用聚合退款
            if (refundOrder.PayChannel == (int)PayChannel.WxBusinessCirclePay)
            {
                PayCenter.Protocol.Std.NewRefundRequest request = new PayCenter.Protocol.Std.NewRefundRequest();
                request.RefundNo = refundOrder.ID;
                request.OrderNo = refundOrder.OrderId;
                request.Amount = refundOrder.Cash;
                request.OperatorUserId = opId;
                request.OperatorName = opName;
                request.RefundDes = refundOrder.RefundReason;
                request.SharingReturnData = new List<SharingReturn>();
                request.SubsidyReturnEntity = new SubsidyReturnEntity();
                var res = await PayCenter.Client.PayService.Instance.RefundAsync(request);
                if (res.Code != (int)Mc.PayCenter.Enum.Std.ResponseCode.Success)
                    throw new Exception(string.Format("创建支付中心退款单失败,{0},{1}", res.Code, res.Message));
                if (res.Code == (int)PayCenter.Enum.Std.ResponseCode.Success && res.Data != null)
                    refundOrder.RefundNumber = res.Data.RefundId;
            }
            else
            {
                PayCenter.Protocol.Std.RefundRequest request = new PayCenter.Protocol.Std.RefundRequest();
                request.RefundNo = refundOrder.ID;
                request.OrderNo = refundOrder.OrderId;
                request.Amount = refundOrder.Cash;
                request.OperatorUserId = opId;
                request.OperatorName = opName;
                request.RefundDes = refundOrder.RefundReason;
                var res = await PayCenter.Client.PayService.Instance.RefundAsync(request);
                if (res.Code != (int)Mc.PayCenter.Enum.Std.ResponseCode.Success)
                    throw new Exception(string.Format("创建支付中心退款单失败,{0},{1}", res.Code, res.Message));
                if (res.Code == (int)PayCenter.Enum.Std.ResponseCode.Success && res.Data != null)
                    refundOrder.RefundNumber = res.Data.RefundId;
            }
        }

        public static async Task<string> ApplyRefundOrderItemAsync(long mallId, long opid, string orderId, string orderItemId, string refundReason, string opName)
        {
            try
            {
                #region 参数校验
                if (mallId <= 0)
                    return "请传入商场ID";
                if (string.IsNullOrEmpty(orderId))
                    return "请传入订单号";
                if (string.IsNullOrEmpty(orderItemId))
                    return "请传入子订单号";
                if (string.IsNullOrWhiteSpace(refundReason))
                    return "请输入退款原因";
                if (refundReason.Length > 200)
                    return "退款原因长度超过200字";
                #endregion
                #region 订单校验
                Order order = await OrderRep.Get(orderId);
                if (order == null)
                    return "未找到订单";
                if (order.OrderStatus != OrderStatus.Payed)
                    return "订单未支付";
                if (order.RefundAvailableTime > DateTime.MinValue && order.RefundAvailableTime < DateTime.Now)
                    return "订单超出退款时间限制";
                #endregion
                #region 订单详情校验
                OrderItem orderItem = await OrderItemRep.Get(orderItemId);
                if (orderItem == null)
                    return "未找到订单子项";
                if (orderItem.OrderStatus != OrderStatus.Deliveried && orderItem.OrderStatus != OrderStatus.DeliveryFailed)
                    return "订单状态不正确";
                if (orderItem.RefundStatus == OrderRefundStatus.Refunded)
                    return "订单已退款";
                if (orderItem.RefundStatus == OrderRefundStatus.Auditing || orderItem.RefundStatus == OrderRefundStatus.WaitRefund || orderItem.RefundStatus == OrderRefundStatus.AuditSuccess || orderItem.RefundStatus == OrderRefundStatus.ManualRefund)
                    return "订单退款中";
                #endregion
                #region 冻结卡券
                if (orderItem.CouponStatus == CouponStatus.Unknow)
                    return "卡券状态错误";
                try
                {

                    bool freezeSuccess = await CouponService.FreezeCouponAsyncV2(true, mallId, order.UserId, orderItemId, opid, opName);
                    if (!freezeSuccess)
                        return "冻结卡券失败";
                }
                catch (Exception ex)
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
                        //_log.Error("更新订单详情卡券状态失败，orderId:{0}, orderItemId:{1}, userId:{2}, 冻结卡券异常, {3}", orderId, orderItemId, order.UserId, ex);
                    }
                    else
                    {
                        await AddFreezeCouponTaskAsync(false, mallId, order.UserId, orderItemId);
                    }
                    return ex.Message;
                }
                #endregion
                #region 创建退款单
                RefundOrder refundOrder = new RefundOrder();
                refundOrder.RefundType = OrderRefundType.User;
                refundOrder.ApplyTime = DateTime.Now;
                refundOrder.Cash = orderItem.ItemCash;
                refundOrder.Score = orderItem.ItemScore;
                refundOrder.RefundTarget = OrderRefundTarget.PayChannel;
                refundOrder.RefundStatus = OrderRefundStatus.Auditing;
                refundOrder.RefundReason = refundReason;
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

                string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);

                RefundOrderItem refundOrderItem = new RefundOrderItem();
                refundOrderItem.OrderItemId = orderItem.ID;
                refundOrderItem.RefundOrderId = refundOrderId;

                OrderItemLog orderItemLog = new OrderItemLog();
                orderItemLog.OrderId = order.ID;
                orderItemLog.OrderItemId = orderItem.ID;
                orderItemLog.OldRefundOrderId = orderItem.RefundOrderId;
                orderItemLog.NewRefundOrderId = refundOrderId;
                orderItemLog.OldRefundStatus = orderItem.RefundStatus;
                orderItemLog.NewRefundStatus = OrderRefundStatus.Auditing;
                orderItemLog.Version = orderItem.Version + 1;

                orderItem.RefundOrderId = refundOrderId;
                orderItem.RefundStatus = OrderRefundStatus.Auditing;
                #endregion
                #region 写入数据库
                bool insertSuccess = InsertRefundOrder(refundOrder, refundOrderItem, orderItem, orderItemLog);
                if (insertSuccess)
                {
                    bool result = await DoRefundAudit(refundOrder.ID, OrderRefundStatus.AuditSuccess, opid, opName);
                    if (result)
                        return "";
                    else
                        return "审核退款失败";
                }
                else
                {
                    return "写入数据库失败";
                }
                #endregion
            }
            catch (Exception ex)
            {
                //_log.Error("CreateRefundOrderAsync exception, mallId:{0}, userId:{1}, orderId:{2}, orderItemId:{3}, refundReason:{4} {5}", mallId, userId, orderId, orderItemId, refundReason, ex);
                throw;
            }
        }
        static async Task<bool> AddFreezeCouponTaskAsync(bool isFreeze, long mallId, long userId, string orderItemId)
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

        static bool UpdateOrderItem(OrderItem orderItem, OrderItemLog log)
        {
            using (var tran = new TransactionScope())
            {
                try
                {
                    log.GenerateId();
                    log.Time = DateTime.Now;
                    OrderItemRep.Update(orderItem);
                    OrderItemLogRep.Insert(log);
                    tran.Complete();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        static bool InsertRefundOrder(RefundOrder refundOrder, RefundOrderItem refundOrderItem, OrderItem orderItem, OrderItemLog log)
        {
            using (var tran = new TransactionScope())
            {
                try
                {
                    log.GenerateId();
                    log.Time = DateTime.Now;
                    RefundOrderRep.Insert(refundOrder);
                    RefundOrderItemRep.Insert(refundOrderItem);
                    OrderItemRep.Update(orderItem);
                    OrderItemLogRep.Insert(log);
                    tran.Complete();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        #endregion

        #region 导出任务
        /// <summary>
        /// 同样条件，同样任务导出间隔限制
        /// </summary>
        const int ExportMinsLimit = 30;
        public static async Task SaveTask(ExportTask task)
        {
            var lastTime = DateTime.Now.AddMinutes(-ExportMinsLimit);
            var originTask =
                await ExportRep.GetByCreatorAndQuery(task.MallId, task.CreatorId, task.QueryModel, task.ExportType, lastTime);
            if (originTask != null)
            {
                throw new Exception($"{ExportMinsLimit}分钟内已导出过,请到下载页面进行下载");
            }
            await ExportRep.Insert(task);
        }

        public static async Task<Tuple<List<ExportTask>, int>> GetExportList(long mallId, long uid, ExportEnum type, TaskState status,
            DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            var result = await ExportRep.GetList(mallId, uid, type, status, startTime, endTime, pageIndex, pageSize);
            if (result != null && result.Item1 != null && result.Item1.Count > 0)
            {
                result.Item1.ForEach(l =>
                {
                    if (!string.IsNullOrEmpty(l.DownloadUrl))
                    {
                        l.DownloadUrl = l.DownloadUrl.Replace("http://", "https://");
                    }
                });
            }

            return result;
        }

        #endregion


        #region   团购退单后续处理
        /// <summary>
        /// 标记退款完成
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static async Task<bool> SignReturnResult(string Id)
        {
            var refundOrder = await RefundOrderRep.Get(Id);
            if (refundOrder == null)
            {
                throw new Exception("团购退单不存在");
            }

            if (refundOrder.ScoreRefundStatus == OrderResourceStatus.Returned && refundOrder.RefundStatus == OrderRefundStatus.Refunded)
            {
                return true;
            }
            //获取退款订单项
            var refundOrderItems = await OrderItemRep.GetListByRefundOrderId(refundOrder.OrderId, refundOrder.ID);
            if (refundOrderItems == null || refundOrderItems.Count == 0)
                throw new Exception("未找到订单子项");

            foreach (OrderItem item in refundOrderItems)
            {
                OrderItemLog itemLog = new OrderItemLog(item);
                itemLog.Content = "标记退款成功";
                RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);

                if (item.ItemScore > 0 && item.ScoreStatus != OrderResourceStatus.Returned)
                {
                    itemLog.OldScoreStatus = item.ScoreStatus;
                    itemLog.NewScoreStatus = OrderResourceStatus.Returned;
                    item.ScoreStatus = OrderResourceStatus.Returned;
                    refundOrderLog.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
                    refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.Returned;
                    refundOrder.ScoreRefundStatus = OrderResourceStatus.Returned;
                }
                if (item.RefundStatus != OrderRefundStatus.Refunded)
                {
                    item.RefundStatus = OrderRefundStatus.Refunded;
                    refundOrderLog.OldOrderRefundStatus = refundOrder.RefundStatus;
                    refundOrderLog.NewOrderRefundStatus = OrderRefundStatus.Refunded;
                    refundOrder.RefundStatus = OrderRefundStatus.Refunded;
                }
                refundOrderLog.Content = "标记退款成功";
                UpdateRefundOrderResult(refundOrder, refundOrderLog, item, itemLog);
            }
            return true;
        }
        /// <summary>
        /// 重试退积分
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public static async Task<bool> ReTryReturnScore(string Id)
        {
            var refundOrder = await RefundOrderRep.Get(Id);
            if (refundOrder == null)
            {
                throw new Exception("团购退单不存在");
            }
            var refundOrderItems = await OrderItemRep.GetListByRefundOrderId(refundOrder.OrderId, refundOrder.ID);

            var returnScoreItems = new List<OrderItem>();
            if (refundOrderItems != null)
            {
                returnScoreItems = refundOrderItems.Where(it => it.ItemScore > 0).ToList();
            }
            if (returnScoreItems == null || returnScoreItems.Count == 0)
                throw new Exception("未找到订单子项");

            var isReturn = await CommitReturnScore(refundOrder);
            if (isReturn)
            {
                foreach (OrderItem item in refundOrderItems)
                {
                    OrderItemLog itemLog = new OrderItemLog(item);
                    itemLog.Content = "积分抵团购退还积分";
                    itemLog.OldScoreStatus = item.ScoreStatus;
                    itemLog.NewScoreStatus = OrderResourceStatus.Returned;
                    item.ScoreStatus = OrderResourceStatus.Returned;
                    RefundOrderLog refundOrderLog = new RefundOrderLog(refundOrder);
                    refundOrderLog.OldScoreRefundStatus = refundOrder.ScoreRefundStatus;
                    refundOrderLog.NewScoreRefundStatus = OrderResourceStatus.Returned;
                    refundOrderLog.Content = "重试退积分成功";

                    if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                    {
                        item.RefundTime = DateTime.Now;
                    }
                    refundOrder.ScoreRefundStatus = OrderResourceStatus.Returned;
                    UpdateRefundOrderResult(refundOrder, refundOrderLog, item, itemLog);
                }
            }
            return isReturn;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="refundOrderLog"></param>
        /// <returns></returns>

        private static bool UpdateRefundOrderResult(RefundOrder refundOrder, RefundOrderLog refundOrderLog, OrderItem orderItem, OrderItemLog orderItemLog)
        {
            try
            {
                using (var tx = new TransactionScope())
                {

                    if (!OrderItemLogRep.Insert(orderItemLog))
                    {
                        return false;
                    }
                    if (!OrderItemRep.Update(orderItem))
                    {
                        return false;
                    }
                    if (!RefundOrderRep.UpdateOrder(refundOrder))
                    {
                        return false;
                    }
                    if (RefundOrderLogRep.InsertRefundOrderLog(refundOrderLog))
                    {
                        tx.Complete();
                        return true;
                    }
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion

        #region 获取状态描述

        /// <summary>
        /// 调用退积分接口
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        static async Task<bool> CommitReturnScore(RefundOrder refundOrder)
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
                            /*var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest
                            {
                                MallID = refundOrder.MallId,
                                Bonus = Convert.ToDouble(refundOrder.Score),
                                UserID = refundOrder.UserId,
                                BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu_Return,
                                BonusTime = DateTime.Now,
                                RefID = refundOrder.ID,
                                Reason = "积分抵团购退还",
                            };*/
                            var bonusRevokeRequest = new ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
                            {
                                MallID = refundOrder.MallId,
                                Bonus = Convert.ToDouble(refundOrder.Score),
                                UserID = refundOrder.UserId,
                                BonusAction = ClientUser.Enum.BonusAction.Groupon_Redu,
                                //BonusTime = DateTime.Now,
                                RefID = refundOrder.OrderId,
                                Reason = "积分抵团购退还",
                                RollBackRefID = refundOrder.ID
                            };
                            //退还积分接口
                            //var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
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





        /// <summary>
        /// 获取退积分描述
        /// </summary>
        /// <param name="scoreStatus"></param>
        /// <returns></returns>
        private static string GetScoreRefundStatusDesc(OrderResourceStatus scoreStatus, OrderRefundStatus refundStatus)
        {
            string scoreStatusDesc = "";
            switch (scoreStatus)
            {
                case OrderResourceStatus.Returned:
                    scoreStatusDesc = "已退还";
                    break;

                case OrderResourceStatus.WaitReturn:
                    scoreStatusDesc = "待退还";
                    break;
                case OrderResourceStatus.Returning:
                    scoreStatusDesc = "退还中";
                    break;
                case OrderResourceStatus.ReturnFailed:
                    scoreStatusDesc = "退还失败";
                    break;
                default:
                    scoreStatusDesc = "--";
                    break;
            }
            return scoreStatusDesc;
        }

        /// <summary>
        /// 获取现金退款状态描述
        /// </summary>
        /// <param name="refundStatus"></param>
        /// <returns></returns>
        private static string GetCashRefundStatusDesc(OrderRefundStatus refundStatus)
        {
            string cashStatusDesc = "";
            switch (refundStatus)
            {
                case OrderRefundStatus.AuditFail:
                    cashStatusDesc = "--";
                    break;
                case OrderRefundStatus.AuditSuccess:
                    cashStatusDesc = "退款中";
                    break;
                case OrderRefundStatus.Refunded:
                    cashStatusDesc = "已退款";
                    break;
                case OrderRefundStatus.Auditing:
                case OrderRefundStatus.RefundApplying:
                    cashStatusDesc = "待退款";
                    break;
                default:
                    cashStatusDesc = "--";
                    break;
            }
            return cashStatusDesc;
        }


        /// <summary>
        /// 获取拼团状态描述
        /// </summary>
        /// <param name="groupStatus"></param>
        /// <param name="orderRefundStatus"></param>
        /// <returns></returns>
        private static string GetGroupStatusDesc(Enum.GroupStatus groupStatus)
        {
            string groupStatusDesc = "--";
            switch (groupStatus)
            {
                case GroupStatus.WaitOpen:
                case GroupStatus.Spelling:
                    groupStatusDesc = GroupStatus.Spelling.GetDesc();
                    break;
                case GroupStatus.SpellSuccess:
                    groupStatusDesc = GroupStatus.SpellSuccess.GetDesc();
                    break;
                case GroupStatus.SpellFailed:
                    groupStatusDesc = GroupStatus.SpellFailed.GetDesc();
                    break;
                default:
                    groupStatusDesc = "--";
                    break;
            }
            return groupStatusDesc;
        }


        /// <summary>
        /// 获取支付渠道描述
        /// </summary>
        /// <param name="channelList"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        private static string GetPayChannelDesc(List<AllClientService.Entity.Pay.SupportPayChannelModel> channelList, int channel)
        {
            string channelDesc = "--";
            if (channel <= 0)
            {
                return channelDesc;
            }
            if (channelList == null && channelList.Count <= 0)
            {
                return channel.ToString();
            }
            var payChannelInfo = channelList.Where(p => p.Channel == channel).FirstOrDefault();
            if (payChannelInfo != null && !string.IsNullOrEmpty(payChannelInfo.ChannelName))
            {
                return payChannelInfo.ChannelName;
            }
            else
            {
                return channel.ToString();
            }
        }

        /// <summary>
        /// 获取扣积分状态描述
        /// </summary>
        /// <param name="scoreStatus"></param>
        /// <returns></returns>
        private static string GetScoreDeductStatusDesc(OrderResourceStatus scoreStatus)
        {
            string scoreStatusDesc = "";
            switch (scoreStatus)
            {
                case OrderResourceStatus.Returned:
                    scoreStatusDesc = "已退还";
                    break;
                case OrderResourceStatus.Consumed:
                    scoreStatusDesc = "已扣减";
                    break;
                case OrderResourceStatus.ConsumeFailed:
                    scoreStatusDesc = "扣减失败";
                    break;
                default:
                    scoreStatusDesc = "--";
                    break;
            }
            return scoreStatusDesc;
        }

        /// <summary>
        /// 获取支付状态
        /// </summary>
        /// <param name="orderStatus"></param>
        /// <returns></returns>
        private static string GetOrderStatusDesc(OrderStatus orderStatus)
        {
            string orderStatusDesc = "";
            switch (orderStatus)
            {
                case OrderStatus.Created:
                    orderStatusDesc = OrderStatus.Created.GetDesc();
                    break;
                case OrderStatus.UserCanceled:
                case OrderStatus.Expire:
                case OrderStatus.ScoreDeductFailed:
                case OrderStatus.GroupExpire:
                case OrderStatus.OpenGroupExpire:
                    orderStatusDesc = OrderStatus.UserCanceled.GetDesc();
                    break;
                case OrderStatus.Payed:
                case OrderStatus.WaitDelivery:
                case OrderStatus.Deliveried:
                case OrderStatus.DeliveryFailed:
                    orderStatusDesc = OrderStatus.Payed.GetDesc();
                    break;
                default:
                    break;
            }
            return orderStatusDesc;

        }



        #endregion

        #region 拼团


        /// <summary>
        /// 拼单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="openBeginTime"></param>
        /// <param name="openEndTime"></param>
        /// <param name="keyword"></param>
        /// <param name="id"></param>
        /// <param name="mobile"></param>
        /// <param name="masterPriceType"></param>
        /// <param name="foundGroupWay"></param>
        /// <param name="groupStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<GroupFound>, long>> GetGroupOrderList(long mallID, string beginTime, string endTime, string openBeginTime, string openEndTime, string keyword, string id, string mobile, string masterPriceType, string foundGroupWay, string groupStatus, int pageIndex, int pageSize)
        {
            var tuple = await GroupOrderRep.GetGroupOrderList(mallID, beginTime, endTime, openBeginTime, openEndTime, keyword, id, mobile, masterPriceType, foundGroupWay, groupStatus, pageIndex, pageSize);
            Tuple<List<GroupFound>, long> res = new Tuple<List<GroupFound>, long>(tuple.Item1, tuple.Item2);
            return res;
        }


        #endregion


        #region 重新发券业务

        /// <summary>
        /// 添加发券任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> DoReDeliveryCouponAsync(string orderId, long mallId = 0)
        {
            var order = await OrderRep.Get(orderId);
            if (order == null)
            {
                throw new Exception("订单不存在");
            }


            if (!string.IsNullOrEmpty(order.SystemRefundOrderId))
            {
                throw new Exception("已存在系统退款单，无法再重试发券");
            }

            //获取订单子项列表
            var orderItemList = await OrderItemRep.GetList(orderId);

            if (orderItemList == null || orderItemList.Count <= 0)
            {
                throw new Exception("订单项数据不存在");
            }
            var toDeliveryItemList = orderItemList.Where(p => p.OrderStatus == OrderStatus.Delivering).ToList();
            if (toDeliveryItemList == null || toDeliveryItemList.Count <= 0)
            {
                throw new Exception("子订单均已发券成功，无法进行重试发券");
            }
            //插入发券任务
            return await _taskCenter.CreateTaskAsync(new TaskInfo
            {
                Key = TaskConstant.DeliveryCouponTaskKey,
                Id = orderId,
            });
        }

        #endregion


        /// <summary>
        /// 刷云闪付退单
        /// </summary>
        /// <returns></returns>
        public static async Task<string> SetYunShanFuRefundOrder()
        {

            try
            {
                string beginCreateTime = "2022-07-01";
                string endCreateTime = "2022-07-07";

                string refundReason = "发券失败";

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.Now;

                if (!string.IsNullOrEmpty(beginCreateTime))
                {
                    if (!DateTime.TryParse(beginCreateTime + " 00:00:00", out beginTime))
                    {
                        return "开始时间转换失败";
                    }
                }
                if (!string.IsNullOrEmpty(endCreateTime))
                {
                    if (!DateTime.TryParse(endCreateTime + " 22:00:00", out endTime))
                    {
                        return "结束时间转换失败";
                    }
                }
                var list = await OrderRep.GetYunShanFuOrders(beginTime, endTime);

                if (list.Any())
                {
                    return await BrushYunShanFuRefundOrder(list, refundReason);
                }
                else
                {
                    return "没有查询到任务数据。";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// 刷云闪付退单
        /// </summary>
        /// <returns></returns>
        public static async Task<string> SetYunShanFuRefundOrder2()
        {

            try
            {
                string beginCreateTime = "2022-03-15";
                string endCreateTime = "2022-04-30";

                string refundReason = "银联发券失败，自动退款";

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.Now;

                if (!string.IsNullOrEmpty(beginCreateTime))
                {
                    if (!DateTime.TryParse(beginCreateTime + " 00:00:00", out beginTime))
                    {
                        return "开始时间转换失败";
                    }
                }
                if (!string.IsNullOrEmpty(endCreateTime))
                {
                    if (!DateTime.TryParse(endCreateTime + " 23:59:59", out endTime))
                    {
                        return "结束时间转换失败";
                    }
                }
                var list = await OrderRep.GetYunShanFuOrders2(beginTime, endTime);

                if (list.Any())
                {
                    return await BrushYunShanFuRefundOrder(list, refundReason);
                }
                else
                {
                    return "没有查询到任务数据。";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 根据TuanId获取云闪付异常订单
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public static async Task<string> SetYunShanFuRefundOrderByTuanId(long tuanId)
        {

            try
            {
                string beginCreateTime = "2022-05-03";
                string endCreateTime = "2022-05-04";

                string refundReason = "银联发券失败，自动退款";

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.Now;

                if (!string.IsNullOrEmpty(beginCreateTime))
                {
                    if (!DateTime.TryParse(beginCreateTime + " 22:00:00", out beginTime))
                    {
                        return "开始时间转换失败";
                    }
                }
                if (!string.IsNullOrEmpty(endCreateTime))
                {
                    if (!DateTime.TryParse(endCreateTime + " 22:00:00", out endTime))
                    {
                        return "结束时间转换失败";
                    }
                }
                var list = await OrderRep.GetYunShanFuOrdersByTuanId(beginTime, endTime, tuanId);

                if (list.Any())
                {
                    return await BrushYunShanFuRefundOrder(list, refundReason);
                }
                else
                {
                    return "没有查询到任务数据。";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 刷云闪付退款单
        /// </summary>
        /// <param name="list"></param>
        /// <param name="refundReason"></param>
        /// <returns></returns>
        public static async Task<string> BrushYunShanFuRefundOrder(List<TuanOrderViewModel> list, string refundReason)
        {

            int count = 0;
            int invalidCount = 0;
            int exceptionCount = 0;

            var orderIds = list.Select(o => o.ID).Distinct().ToList();
            //获取订单列表
            var orderList = await OrderRep.GetByIds(orderIds);
            //获取订单子项
            var orderItemList = await OrderItemRep.GetlistByOrderIds(orderIds);
            List<string> exceptOrders = new List<string>() {
                "TG01650428632883695091",
                "TG01650173861429007206",
                "TG01650608222634580188",
                "TG01650111031334832372",
                "TG01650074766787167092"
                };

            foreach (var order in orderList)
            {


                if (exceptOrders.Contains(order.ID))
                {
                    continue;
                }


                try
                {
                    //已申请系统退款的，过滤
                    if ((order.SystemRefundStatus == OrderRefundStatus.Auditing || order.SystemRefundStatus == OrderRefundStatus.Refunded || order.SystemRefundStatus == OrderRefundStatus.WaitRefund || order.SystemRefundStatus == OrderRefundStatus.AuditSuccess) && !string.IsNullOrEmpty(order.SystemRefundOrderId))
                    {
                        invalidCount++;
                        continue;
                    }
                    //待退款的订单项
                    var currentOrderItemList = orderItemList.Where(p => p.OrderId == order.ID && p.OrderStatus == OrderStatus.DeliveryFailed && (p.RefundOrderId == "" || p.RefundOrderId == null)).ToList();

                    if (currentOrderItemList.Any())
                    {
                        RefundOrder refundOrder = new RefundOrder();
                        refundOrder.RefundType = OrderRefundType.System;
                        refundOrder.ApplyTime = DateTime.Now;
                        refundOrder.PopulateOrderInfo(order);

                        //判断退款流程
                        if (currentOrderItemList.Any(o => o.ItemCash > 0))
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
                        string refundOrderId = IdBuilder.CreateRefundOrderId(refundOrder);
                        List<RefundOrderItem> refundItemList = new List<RefundOrderItem>();
                        List<OrderItemLog> logs = new List<OrderItemLog>();

                        //需要返还库存
                        int needReturnStock = 0;
                        foreach (var orderItem in currentOrderItemList)
                        {
                            if (!string.IsNullOrEmpty(orderItem.RefundOrderId))
                            {
                                continue;
                            }
                            RefundOrderItem refundOrderItem = new RefundOrderItem();
                            refundOrderItem.OrderItemId = orderItem.ID;
                            refundOrderItem.RefundOrderId = refundOrderId;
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
                        order.SendCouponStatus = SendCouponStatus.Fail;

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

                        //if (order.TuanType == TuanType.Group && order.GroupId > 0 && order.OrderStatus == OrderStatus.Payed)
                        //{
                        //    order.GroupStatus = GroupStatus.SpellFailed;
                        //}
                        #region 写入数据库
                        bool insertSuccess = InsertSystemRefundOrder(refundOrder, order, refundItemList, currentOrderItemList, logs);
                        if (insertSuccess)
                        {
                            if (refundOrder.RefundFlow == OrderRefundFlow.PayCenter)
                            {
                                //退积分任务
                                if (refundOrder.Score > 0)
                                {
                                    await AddReturnScoreTask(refundOrderId);
                                }

                                if (await CreatePayCenterRefundOrder(refundOrder, "团购系统", 1))
                                {
                                    count++;
                                    //返还库存
                                    await TuanRep.UpdateTuanStock(order.TuanId, needReturnStock);
                                }
                            }
                            else if (refundOrder.RefundFlow == OrderRefundFlow.FullScore)
                            {
                                //退积分任务
                                if (refundOrder.Score > 0)
                                {
                                    await AddReturnScoreTask(refundOrderId);
                                    count++;

                                    //返还库存
                                    await TuanRep.UpdateTuanStock(order.TuanId, needReturnStock);
                                }
                            }
                        }
                        #endregion
                    }
                }
                catch (Exception excepiton)
                {
                    _log.Error($"团购订单退款失败：订单号:{order.ID},异常原因:" + excepiton.Message);
                    exceptionCount++;
                }
            }
            return $"执行成功{count}条，执行失败{exceptionCount}条,无效数据{invalidCount}条";
        }




        /// <summary>
        /// 生成支付中心退款单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="opName"></param>
        /// <param name="opId"></param>
        /// <returns></returns>
        private static async Task<bool> CreatePayCenterRefundOrder(RefundOrder refundOrder, string opName, long opId)
        {
            if (!string.IsNullOrEmpty(refundOrder.RefundNumber))
                return false;
            await CommitRefund(refundOrder, opName, opId);
            RefundOrderLog log = new RefundOrderLog(refundOrder);
            log.Content = "create paycenter refundorder";
            //refundOrder.RefundNumber = refundOrder.ID;

            if (!RefundOrderLogRep.InsertRefundOrderLog(log))
            {
                return false;
            }
            if (!RefundOrderRep.UpdateOrder(refundOrder))
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// 添加退积分task
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        private static async Task<bool> AddReturnScoreTask(string refundOrderId)
        {
            try
            {
                return await _taskCenter.CreateTaskAsync(new TaskInfo
                {
                    Key = TaskConstant.ReturnScoreTaskKey,
                    Id = refundOrderId,
                    IsNeedGuid = true
                });
            }
            catch (Exception ex)
            {

                _log.Error("添加退积分任务异常:" + ex.Message);
            }
            return false;
        }

        /// <summary>
        /// 添加分账订单退款任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        private static async Task<bool> AddOrderShareRefundHandleTaskAsync(long mallId,string orderId,string refundOrderId, OrderExtend orderExtend)
        {
            try
            {
                DateTime runTime = DateTime.Now.AddMinutes(5);
                int autoShareHours = 0;
                if (orderExtend.AutoShareHours > 0)
                {
                    autoShareHours = orderExtend.AutoShareHours;
                }

                TaskInfo task = new TaskInfo
                {
                    Key = TaskConstant.OrderShareRefundHandleTaskKey,
                    Id = refundOrderId,
                    Context = new System.Collections.Hashtable(),
                    CustomRunTime = runTime.AddHours(autoShareHours)
                };

                task.Context.Add("mallId", mallId);
                task.Context.Add("orderid", orderId);
                return await _taskCenter.CreateTaskAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error("添加分账退款任务异常:" + ex.Message);
            }
            return false;
        }



        /// <summary>
        /// 插入系统退款单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="order"></param>
        /// <param name="refundOrderItems"></param>
        /// <param name="orderItems"></param>
        /// <param name="logs"></param>
        /// <returns></returns>
        private static bool InsertSystemRefundOrder(RefundOrder refundOrder, Order order, List<RefundOrderItem> refundOrderItems, List<OrderItem> orderItems, List<OrderItemLog> logs)
        {
            try
            {
                using (var tx = new TransactionScope())
                {
                    foreach (var orderItemLog in logs)
                    {
                        if (!OrderItemLogRep.Insert(orderItemLog))
                        {
                            return false;
                        }
                    }

                    if (!RefundOrderRep.Insert(refundOrder))
                    {
                        return false;
                    }

                    foreach (var refundOrderItem in refundOrderItems)
                    {
                        if (!RefundOrderItemRep.Insert(refundOrderItem))
                        {
                            return false;
                        }
                    }

                    foreach (var orderItem in orderItems)
                    {
                        if (!OrderItemRep.Update(orderItem))
                        {
                            return false;
                        }
                    }
                    if (OrderRep.Update(order))
                    {
                        tx.Complete();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static async Task<bool> UpdateTuanOrderItemStatus(string orderItemId)
        {
            OrderItem orderItem = await OrderItemRep.Get(orderItemId);

            if (orderItem != null && !string.IsNullOrEmpty(orderItem.ID))
            {
                orderItem.OrderStatus = OrderStatus.DeliveryFailed;

                return OrderItemRep.Update(orderItem);
            }
            return false;
        }


        public static async Task<string> BrushMallTuanBuyLimited(long mallId, long updateTuanId)
        {
            //参数校验
            if (updateTuanId <= 0 || mallId <= 0)
            {
                return "参数异常";
            }
            var tuanInfo = await TuanRep.GetAsync(updateTuanId);
            if (tuanInfo == null || tuanInfo.MallId != mallId)
            {
                return "团购信息不匹配";
            }

            List<string> moblieList = new List<string>() {
"19923259833",
"15823371014",
"18680706465",
"15928033552",
"17363780940",
"15823237756",
"16602310219",
"17823586917",
"13638398393",
"13883551559",
"17830360521",
"15823031401",
"15823755717",
"18223810203",
"18223810203",
"15823755717",
"17749985440",
"13883947607",
"18580674677",
"18423337395",
"18423337395",
"19942221397",
"13647626832",
"15523436614",
"15523626646",
"13887154790",
"17723543212",
"13594161094",
"17717810095",
"13167813648",
"19942308257",
"16602870532",
"13068351538",
"18325053699",
"18325053699",
"17783842605",
"13658288406",
"13102370573",
"18875305567",
"13629781610",
"18680863096",
"18423178787",
"15823376616",
"18580210698",
"13594870053",
"13896331009",
"18208338441",
"15023748595",
"18523990729",
"13996077166",
"19112591866",
"13640563569",
"13500363580",
"15228804361",
"13102370573",
"18875305567",
"18623044727",
"18117880660",
"15696652180",
"17772342660",
"15002301308",
"15696652180",
"17701058048",
"17384729619",
"13340841562",
"15086650162",
"18580183029",
"18108396594",
"18166309315",
"15123405230",
"18108396594",
"18580183029",
"13968278627",
"19102342866",
"18883058401",
"17702349935",
"17702349935",
"18523583823",
"18184701786",
"15730687242",
"15760011590",
"17628035159",
"15223047542",
"15823904940",
"15196980734",
"15183797409",
"18725769612",
"17384732279",
"13841484774",
"13272606716",
"13220322558",
"15760011590",
"15730687242",
"15826074311",
"13883829808",
"15025624931",
"18306068083",
"13628385600",
"13667686727",
"15520056208",
"15123144341",
"15683995668",
"15123126589",
"19122301358",
"18580767893",
"18328060241",
"18996492297",
"15215054131",
"15723159870",
"15723130741",
"13883841922",
"13883841922",
"18916086959",
"15235822523",
"13617689309",
"15923227826",
"17623240040",
"15730318708",
"15019285718",
"17815039984",
"17815039984",
"15223832871",
"15923278989",
"15825977312",
"17783892829",
"15683175463",
"13206141979",
"19823382254",
"18875071412",
"13883997773",
"18512392112",
"17843643818",
"18089663743",
"13101303144",
"18018749693",
"13167812563",
"15084475506",
"18323572397",
"13983284396",
"13983284396",
"17843873077",
"18875083171",
"19923918624",
"15730894205",
"18883905719",
"18883905719",
"19922065412",
"13790257776",
"18983388252",
"19942221397",
"18942317475",
"13291735020",
"15084475506",
"17783892829",
"13729948654",
"13883829808",
"13983705423",
"18883880227",
"15523377716",
"17623378738",
"15523377716",
"17783198472",
"17783198472",
"19923834080",
"19923834080",
"13983885520",
"13996123404",
"15922766451",
"13647642400",
"15523642418",
"18875115100",
"18223577824",
"17316701570",
"17749985440",
"17749971763",
"15723015292",
"17338663931",
"13372713477",
"13372713477",
"15870404744",
"15723015292",
"15801511962",
"17783687395",
"17623378738",
"15801511962",
"17382395029",
"17723530743",
"15523385779",
"18883083736",
"18119592474",
"13996470228",
"17623036240",
"15123359400",
"15123359400",
"13594067759",
"13594067759",
"13594198594",
"15215054131",
"15923559501",
"15523626646",
"15330506615",
"15330506615",
"15086738418",
"17265280407",
"15921727718",
"13102530395",
"13764789125",
"13677617658",
"15875040722",
"17323624213"
 };
            var result = await BrushMallTuanBuyLimitedByMoblieList(moblieList, mallId, updateTuanId);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moblie"></param>
        /// <param name="mallId"></param>
        /// <param name="updateTuanId"></param>
        /// <returns></returns>
        public static async Task<string> BrushSingleMallTuanBuyLimited(string moblie, long mallId, long updateTuanId)
        {
            //参数校验
            if (updateTuanId <= 0 || mallId <= 0)
            {
                return "参数异常";
            }
            var tuanInfo = await TuanRep.GetAsync(updateTuanId);
            if (tuanInfo == null || tuanInfo.MallId != mallId)
            {
                return "团购信息不匹配";
            }
            List<string> moblieList = new List<string>();
            moblieList.Add(moblie);
            var result = await BrushMallTuanBuyLimitedByMoblieList(moblieList, mallId, updateTuanId);
            return result;
        }



        /// <summary>
        /// 根据手机号列表刷商场限购数
        /// </summary>
        /// <param name="moblieList"></param>
        /// <param name="mallId"></param>
        /// <param name="updateTuanId"></param>
        /// <returns></returns>
        private static async Task<string> BrushMallTuanBuyLimitedByMoblieList(List<string> moblieList, long mallId, long updateTuanId)
        {

            int count = 0;
            int invalidCount = 0;
            int exceptionCount = 0;

            var distinctMoblieList = moblieList.Distinct().ToList();

            foreach (var moblie in distinctMoblieList)
            {
                try
                {
                    var getUserRequest = new ClientUser.Service.ContractModel.UserGetRequest
                    {
                        MallID = mallId,
                        IsQueryOnlyUser = true,
                        Mobile = moblie
                    };
                    //获取用户信息接口
                    var getUserResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(getUserRequest);
                    if (getUserResponse.Code != CodeEnum.Success.GetValue() || getUserResponse.Data == null)
                    {
                        continue;
                    }
                    var userData = getUserResponse.Data;
                    //获取最新的用户Id
                    var userId = userData.ID;

                    //刷限购数
                    var updatedCount = await UserBuyCountRep.IncreBuyCountAsync(updateTuanId, userId, 2);
                    if (updatedCount > 0)
                    {
                        if (updatedCount > 2)
                        {
                            var exceNumber = await UserBuyCountRep.DecreBuyCountAsync(updateTuanId, userId, 2);
                        }
                        else if (updatedCount == 2)
                        {
                            count++;
                        }
                    }
                    else
                    {
                        exceptionCount++;
                    }
                }
                catch (Exception excepiton)
                {
                    _log.Error($"团购刷限购数失败：手机号:{moblie},异常原因:" + excepiton.Message);
                    exceptionCount++;
                }
            }
            return $"执行成功{count}条，执行失败{exceptionCount}条,无效数据{invalidCount}条";
        }




        /// <summary>
        /// 刷云闪付退单
        /// </summary>
        /// <returns></returns>
        public static async Task<string> SetYunShanFuRefundOrder3()
        {

            try
            {
                string beginCreateTime = "2022-11-02 22:00:00";
                string endCreateTime = "2022-11-08 01:00:00";

                string refundReason = "发券失败，自动退款";

                DateTime beginTime = DateTime.MinValue;
                DateTime endTime = DateTime.Now;

                if (!string.IsNullOrEmpty(beginCreateTime))
                {
                    if (!DateTime.TryParse(beginCreateTime, out beginTime))
                    {
                        return "开始时间转换失败";
                    }
                }
                if (!string.IsNullOrEmpty(endCreateTime))
                {
                    if (!DateTime.TryParse(endCreateTime, out endTime))
                    {
                        return "结束时间转换失败";
                    }
                }
                var list = await OrderRep.GetYunShanFuOrders3(beginTime, endTime);

                if (list.Any())
                {
                    return await BrushYunShanFuRefundOrder(list, refundReason);
                }
                else
                {
                    return "没有查询到任务数据。";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<bool> DeclareMallHasRefundOrder(string id, long mallId)
        {
            RefundOrder refundOrder = await RefundOrderRep.Get(id);
            if (refundOrder == null || refundOrder.MallId != mallId)
            {
                return false;
            }
            else
                return true;
        }

        /// <summary>
        /// 修改RefundOrderItem数据
        /// </summary>
        /// <returns></returns>
        public static async Task RefreshRefundOrder()
        {
            var executeMixId = 0L;
            var executeStatus = true;
            while (executeStatus)
            {
                var list = await RefundOrderItemRep.GetAllByPageBatch(executeMixId,1000);
                if (list != null && list.Count > 0)
                {
                    executeMixId = list.Last().ID;
                    var itemIdList = list.Select(o => o.RefundOrderId).Distinct().ToList();
                    var itemList = await RefundOrderRep.GetlistByIds(itemIdList);
                    foreach (var item in itemList)
                    {
                        var upList = list.FindAll(x => x.RefundOrderId == item.ID);
                        if (upList != null && upList.Count > 0)
                        {
                            await RefundOrderItemRep.ModifyInfoMall(upList, item.MallId);
                        }
                    }
                    Thread.Sleep(200);
                }
                else
                {
                    executeStatus = false;
                    break;
                }
            }
        }

        public static async Task RefreshOrderInfo()
        {
            var executeMixId = 11700000L;
            var executeStatus = true;
            while (executeStatus)
            {
                var list = await OrderGoodsInfoRep.GetAllByPageBatch(executeMixId, 1000);
                if (list != null && list.Count > 0)
                {
                    executeMixId = list.Last().ID;
                    list = list.FindAll(x => x.MallId < 1);
                    if (list != null && list.Count > 0)
                    {
                        var itemIdList = list.Select(o => o.OrderItemId).Distinct().ToList();
                        var itemList = await OrderItemRep.GetlistByIds(itemIdList);
                        if (itemList != null && itemList.Count > 0)
                        {
                            foreach (var item in itemList)
                            {
                                var upList = list.FindAll(x => x.OrderItemId == item.ID);
                                if (upList != null && upList.Count > 0)
                                {
                                    await OrderGoodsInfoRep.ModifyInfoMall(upList, item.MallId);
                                }
                            }
                            Thread.Sleep(200);
                        }
                    }
                }
                else
                {
                    executeStatus = false;
                    break;
                }
            }
        }

    }
}
