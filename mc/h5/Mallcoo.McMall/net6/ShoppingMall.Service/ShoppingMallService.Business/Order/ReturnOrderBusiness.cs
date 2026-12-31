using Mallcoo.Extensions;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using NLog;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ReturnOrder;
using ShoppingMall.ContractModel.ReturnOrder.Response;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Entity.Task;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.Curve;
using ShoppingMall.Service.Repository.Mongo.Custom.ERP;
using ShoppingMall.Service.Repository.Mongo.Custom.YOD;
using ShoppingMall.Service.Repository.Mongo.MemberPromotion;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Service.Repository.Mongo.Tiktok;
using ShoppingMall.Service.Repository.Mongo.XiGua;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using ShoppingMallService.Business.MallShop;
using ShoppingMallService.Business.Model;
using System.Linq.Expressions;
using openMongo = ShoppingMall.Open.Repository.Mongo;

namespace ShoppingMallService.Business
{
    public partial class ReturnOrderBusiness
    {
        #region GetInstance

        private static Lazy<ReturnOrderBusiness> _instance = new Lazy<ReturnOrderBusiness>(() => new ReturnOrderBusiness());
        public static ReturnOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init repo

        private Logger _logger = NLogFactory.Instance;

        /// <summary>
        /// 交易分账仓储
        /// </summary>
        TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        /// <summary>
        /// 交易分账明细仓储
        /// </summary>
        OrderDetailRebateRepository orderDetailRebateRep => RepositoryContainer.Resolve<OrderDetailRebateRepository>();

        /// <summary>
        /// 交易分账退还仓储
        /// </summary>
        TradeRebateReturnRepository tradeRebateReturnRep => RepositoryContainer.Resolve<TradeRebateReturnRepository>();

        /// <summary>
        ///  商场配置信息 仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        ///积分退还任务 仓储
        /// </summary>
        BonusReturnTaskRepository bonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        /// <summary>
        /// 退款单数据推入MQ任务 仓储
        /// </summary>
        PostReturnSaleToMQTaskRepository postReturnSaleToMQTaskRep => RepositoryContainer.Resolve<PostReturnSaleToMQTaskRepository>();

        /// <summary>
        /// 库存退还 仓储
        /// </summary>
        InventoryReturnNewRepository inventoryReturnNewRep => RepositoryContainer.Resolve<InventoryReturnNewRepository>();

        /// <summary>
        /// 订单自提信息 仓储
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        /// <summary>
        /// 消费积分任务 仓储
        /// </summary>
        ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 提货券 仓储
        /// </summary>
        DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();

        /// <summary>
        /// 商户显示信息 仓储
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 第三方订单关联关系 仓储
        /// </summary>
        OrderSkuMappingRepository orderSkuMappingRep => RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        /// <summary>
        /// 商户的短信提醒配置表
        /// </summary>
        ShopMessageConfigRepository shopMessageConfigRep => RepositoryContainer.Resolve<ShopMessageConfigRepository>();

        /// <summary>
        /// 优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 
        /// </summary>
        openMongo.AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<openMongo.AutoIncrementedRepository>();

        /// <summary>
        /// 退券任务
        /// </summary>
        CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();
        /// 拼团订单 仓储
        /// </summary>
        GroupOrderRepository groupOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与 仓储
        /// </summary>
        GroupJoinRepository groupJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>
        /// 退款记录表
        /// </summary>
        ReturnOrderRecordRepository returnOrderRecordRep => RepositoryContainer.Resolve<ReturnOrderRecordRepository>();

        DeliveryLogRepository deliveryLogRep => RepositoryContainer.Resolve<DeliveryLogRepository>();

        /// <summary>
        /// 自动退款任务 仓储
        /// </summary>
        AutoRefundTaskRepository autoRefundTaskRep => RepositoryContainer.Resolve<AutoRefundTaskRepository>();

        /// <summary>
        /// 订单商品快照
        /// </summary>
        OrderProductSnapshootRepository snapshootRep => RepositoryContainer.Resolve<OrderProductSnapshootRepository>();

        /// <summary>
        /// 用户购买过的商品数量记录仓储-总量
        /// </summary>
        UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        /// <summary>
        /// 用户购买过的商品数量记录--周期性
        /// </summary>
        UserGetProductRecordForPeriodRepository userGetPfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();
        /// <summary>
        /// 自动驳回任务 仓储
        /// </summary>
        RefundAutoRejectTaskRepository refundAutoRejectTaskRep => RepositoryContainer.Resolve<RefundAutoRejectTaskRepository>();

        /// <summary>
        /// 券解冻任务
        /// </summary>
        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 酒窖单
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();
        /// <summary>
        /// 定制单配置明细
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository CustomOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();


        ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();


        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        private DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();


        /// <summary>
        /// 订单生成任务
        /// </summary>
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        /// <summary>
        /// 满减预算退还任务
        /// </summary>
        private MoneyOffBudgetReturnTaskRepository moneyOffBudgetReturnRep => RepositoryContainer.Resolve<MoneyOffBudgetReturnTaskRepository>();



        /// <summary>
        /// 自动退支付任务（已有退款单的情况下， 自动退支付） 仓储
        /// </summary>
        private AutoRefundPayTaskRepository autoRefundPayTaskRep => RepositoryContainer.Resolve<AutoRefundPayTaskRepository>();


        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private XGCouponDetailRepository xGCouponDetailRep => RepositoryContainer.Resolve<XGCouponDetailRepository>();
        private XGCouponConfigRepository xGCouponConfigRep => RepositoryContainer.Resolve<XGCouponConfigRepository>();


        /// <summary>
        /// 第三方异步交互退单任务表 仓储
        /// </summary>
        private ThirdPartyAfsOrderTaskRepository ThirdPartyAfsOrderTaskRep => RepositoryContainer.Resolve<ThirdPartyAfsOrderTaskRepository>();


        private TTProductTaskRepository tTProductTaskRep => RepositoryContainer.Resolve<TTProductTaskRepository>();

        private PointsCashBudgetReturnTaskRepository pointsCashBudgetReturnTaskRep => RepositoryContainer.Resolve<PointsCashBudgetReturnTaskRepository>();

        private MemberBudgetReturnTaskRepository memberBudgetReturnTaskRep => RepositoryContainer.Resolve<MemberBudgetReturnTaskRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();
        #endregion

        /// <summary>
        /// 退款完成回调
        /// </summary>
        /// <param name="refundNotify"></param>
        /// <param name="updateName"></param>
        /// <param name="IsCheckLock"></param>//是否检查redis锁，支付中心过来必须检查
        /// <param name="isOffline">是否是线下处理</param>
        /// <param name="isTiktok">是否是抖音退款</param>
        /// <param name="isTiktokAuto">是否抖音超3天未审批自动退款</param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> RefundCallBack(RefundNotifyRequest refundNotify, string updateName = "支付中心", bool IsCheckLock = false, bool isOffline = false, bool isTiktok = false, bool isTiktokAuto = false)
        {
            ResponseModel<CodeEnum> result = new ResponseModel<CodeEnum>();
            if (refundNotify == null)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "Mc.PayCenter.Protocol.AppRefundNotify is null";
                return result;
            }

            long updateID = 0;
            long orderID = 0;
            try
            {

                //记录一下接口的返回的RefundNo
                string refundNotify_No = refundNotify.RefundNo;
                //由于退款重试，需要获取准确的退款单号 
                using (var context = new EFContext())
                {
                    ReturnOrder orderReturn = context.ReturnOrders.Where(r => r.RefundNo == refundNotify.RefundNo).FirstOrDefault();
                    //重试退款的情况
                    if (orderReturn == null)
                    {
                        var returnOrderRecord = returnOrderRecordRep.Get(x => x.ReturnNo == refundNotify.RefundNo);
                        orderReturn = context.ReturnOrders.Where(r => r.ID == returnOrderRecord.ReturnOrderId).FirstOrDefault();
                        if (orderReturn != null)
                        {
                            refundNotify.RefundNo = orderReturn.RefundNo;
                        }
                    }

                    //如果未找到orderReturn，可能是因为合单时：京东速配运费+积分退款方式,此时需要通过tradeRebateReturn中找到对应的OrderReturn
                    if (orderReturn == null)
                    {
                        var tradeRebateReturn = tradeRebateReturnRep.Get(x => x.RefundNo == refundNotify.RefundNo);
                        if (tradeRebateReturn != null)
                        {
                            orderReturn = context.ReturnOrders.Where(r => r.RefundNo == tradeRebateReturn.RefRefundNo).FirstOrDefault();
                        }
                    }
                    if (orderReturn != null && isTiktok && (orderReturn.ReturnOrderStatus == ReturnOrderStatus.Returned || orderReturn.ReturnOrderStatus == ReturnOrderStatus.Canceled))
                    {
                        result.Code = 1;
                        result.Message = "退单已处理";
                        return result;
                    }
                    #region 基础数据校验
                    var order = context.Orders.FirstOrDefault(r => r.ID == orderReturn.OrderID);
                    if (order == null)
                    {
                        throw new Exception("退款订单不存在");
                    }
                    if (orderReturn == null || (!isTiktok && order.ProductSource3TP != ProductSource3TP.JDJingXuan && orderReturn.ReturnOrderStatus != ReturnOrderStatus.WaitReturn && orderReturn.ReturnOrderStatus != ReturnOrderStatus.ReturnFail))
                    {
                        throw new Exception("抱歉，未找到该退款单，或该退款单当前不处于“退款中”，无法进行退款");
                    }

                    orderID = order.ID;


                    //var orderDetail = context.OrderDetails.FirstOrDefault(r => r.ID == orderReturn.OrderDetailID);
                    var returnOrderDetail = context.OrderDetails.FirstOrDefault(r => r.ID == orderReturn.ReturnOrderDetailID);

                    if (returnOrderDetail == null)
                    {
                        throw new Exception("没有退款已审核的商品");
                    }

                    if (order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        if (!(orderReturn.ThirdPartyReturnOrderStatus == ShoppingMall.Enum.ThirdPartyReturnOrderStatus.Returned || orderReturn.ThirdPartyReturnOrderStatus == ShoppingMall.Enum.ThirdPartyReturnOrderStatus.None))
                        {
                            throw new Exception("京东未成功退款");
                        }
                    }

                    #endregion

                    #region Redis锁

                    bool locked = rep_Redis.LockeTake(orderID + "", "ReturnOrder");
                    if (!locked && IsCheckLock)
                    {
                        result.Code = CodeEnum.Error.GetValue();
                        result.Message = "订单正在处理，请稍后";
                        return result;
                    }
                    #endregion


                    #region 打款失败
                    if (!refundNotify.Success)
                    {
                        //更新记录状态
                        UpdateReturnOrderRecord(order.MallID, order.ShopID, orderReturn.ID, refundNotify_No, ReturnOrderRecordStatus.RefundFail);
                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.ReturnFail;
                        orderReturn.ReturnFailReason = refundNotify.ErrMsg;
                        context.Update<ReturnOrder>(orderReturn);
                        context.SaveChanges();
                        AddMsgPool(order, orderReturn);
                        //解除锁
                        rep_Redis.LockRelease(orderID + "", "ReturnOrder");
                        return result;
                    }
                    //判断是否全部退款成功 
                    else
                    {
                        var returnOrderRecords = returnOrderRecordRep.GetList(x => x.ReturnOrderId == orderReturn.ID && x.ReturnNo != orderReturn.RefundNo && x.Status != ReturnOrderRecordStatus.RefundSuccess);
                        //更新记录状态
                        UpdateReturnOrderRecord(order.MallID, order.ShopID, orderReturn.ID, refundNotify_No, ReturnOrderRecordStatus.RefundSuccess);
                        ////判断同一退款单,其它退款单是否存在没有完成
                        //if (returnOrderRecords.Count > 0) {

                        //    //解除锁
                        //    rep_Redis.LockRelease(orderID + "", "ReturnOrder");
                        //    return result;
                        //}
                    }
                    #endregion


                    #region 实体的退款状态变更


                    if (refundNotify.Success)   //退款成功
                    {
                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.Returned;
                    }
                    var isLastRefund = IsAllRefunded(context, order.ID, returnOrderDetail, true); //判断是否为最后一笔退款

                    orderReturn.ReturnedTime = DateTime.Now;
                    orderReturn.TransactionId = refundNotify.TransactionId;
                    if (refundNotify.Success && order.ProductSource3TP == ProductSource3TP.JDCPT && order.CreateTime > DateTime.Now.AddHours(-2))
                    {
                        //如果是两小时内创建的京东开普勒的订单，在退款时还没有去真实交互，所以需要在此处额外处理第三方退单状态（这种情况就没有第三方通知了）
                        if (orderReturn.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.WaitReturn)
                        {
                            orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;
                        }
                    }
                    orderReturn.UpdatorID = updateID;
                    orderReturn.Updator = updateName;
                    orderReturn.IsOffline = isOffline;
                    context.Update<ReturnOrder>(orderReturn);

                    var orderHistory = OrderBusiness.GetInstance.AddOld(orderReturn.OrderID, updateID, updateName);

                    if (!order.IsRefund)
                        order.IsRefund = IsRefund(context, order);//判断是否退款过
                    order.IsRefunding = IsRefunding(context, order, refundNotify);//判断是否正在退款
                    order.IsAllRefund = refundNotify.Success && isLastRefund; //判断是否为最后一笔退款
                    //JD商品，判断是否退款
                    if (refundNotify.Success && isLastRefund && (order.ProductSource3TP == ProductSource3TP.JD || order.ProductSource3TP == ProductSource3TP.JDCPT
                        || order.ProductSource3TP == ProductSource3TP.JDWorldwide || order.ProductSource3TP == ProductSource3TP.JDVOP || order.ProductSource3TP == ProductSource3TP.XKCUN))
                    {
                        order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Refunded;
                    }
                    order.UpdatorID = updateID;
                    order.Updator = updateName;
                    order.UpdateTime = DateTime.Now;



                    var _orderDetail = context.OrderDetails.Where(x => x.ID == returnOrderDetail.SourceOrderDetailID).FirstOrDefault();

                    _orderDetail.IsRefunding = false;
                    if (_orderDetail.BackQuantity == _orderDetail.Quantity)
                    {
                        _orderDetail.IsAllRefund = true;
                    }
                    if (_orderDetail.BackQuantity > 0)
                    {
                        _orderDetail.IsRefund = true;
                    }

                    if (refundNotify.Success)
                    {
                        returnOrderDetail.OrderDetailStatus = OrderDetailStatus.Refunded;
                    }
                    else
                    {
                        _orderDetail.BackQuantity -= returnOrderDetail.BackQuantity;
                        _orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetail.BackPrice);
                        _orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetail.BackPoints);
                        _orderDetail.SubTotalPrice2 = Convert.ToDouble(_orderDetail.SubTotalPrice - Convert.ToDecimal(_orderDetail.BackPrice));
                        _orderDetail.SubTotalPoints2 = Convert.ToDouble(_orderDetail.SubTotalPoints - Convert.ToDecimal(_orderDetail.BackPoints));

                        returnOrderDetail.Status = Mc.Mall.Enum.Status.Deleted;
                        returnOrderDetail.OrderDetailStatus = OrderDetailStatus.SystemClose;
                    }
                    returnOrderDetail.Updator = updateName;
                    returnOrderDetail.UpdatorID = updateID;
                    returnOrderDetail.UpdateTime = DateTime.Now;

                    #region 自提订单 修改自提明细状态
                    if (order.DeliverType == DeliverType.StorePickup)
                    {
                        var orderDetails = context.OrderDetails.Where(o => o.OrderID == order.ID && o.OrderMode == OrderMode.Order).ToList();
                        UpdateOrderPickUpStatus(order, _orderDetail, returnOrderDetail.BackQuantity, orderDetails);
                    }
                    #endregion

                    context.Update<Order>(order);
                    context.Update<OrderDetail>(returnOrderDetail);
                    context.Update<OrderDetail>(_orderDetail);


                    context.SaveChanges();
                    OrderBusiness.GetInstance.AddNew(orderHistory);
                    if (isTiktokAuto)
                    {
                        OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, order.UID, "抖音通知", "退款审核时效超过3天，抖音侧强制退款", OrderOperateType.Refund_Pay_Tiktok);
                    }
                    else
                    {
                        OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, order.UID, order.UserName, isTiktok ? "抖音退款" : "支付中心退款", isTiktok ? OrderOperateType.Refund_Pay_Tiktok : OrderOperateType.Refund_Pay);
                    }
                    #endregion


                    //如果退款失败，则无需执行后面的流程
                    if (!refundNotify.Success)
                    {
                        return result;
                    }

                    #region 退还积分
                    ReturnBonus(order, orderReturn);
                    #endregion

                    #region 添加 归还库存任务
                    //定制单走独立逻辑
                    if (order.OrderType == OrderType.Custom)
                    {
                        CustomReturnInventory(order, orderReturn, returnOrderDetail, context);
                    }
                    //抖音码需要退库存
                    else if (returnOrderDetail.ProductPrepaidType != ProductPrepaidType.Coupon || order.OrderType == OrderType.TiktokCode)
                    {
                        ReturnInventory(order, returnOrderDetail);
                    }
                    //1. 电子券正常退款不退库存，因为券作废后不会退投放库存
                    //2. 电子券拼团失败后的自动退款需要退库存，因为券还未发
                    else if (returnOrderDetail.ProductPrepaidType == ProductPrepaidType.Coupon && order.OrderType == OrderType.Group)
                    {
                        var gJoin = groupJoinRep.Get(x => x.OrderNo == order.OrderNo);
                        var gOrder = gJoin != null ? groupOrderRep.Get(x => x.GroupOrderNo == gJoin.GroupOrderNo) : null;
                        if (gOrder != null && gOrder.GroupOrderStatus == GroupOrderStatus.Failed)
                        {
                            ReturnInventory(order, returnOrderDetail);
                        }
                    }
                    #endregion

                    //退还用户的限购数量
                    ProductCommonBusiness.GetInstance.QtyLimitUpdateCountReset(order.OrderTradeNo, new List<OrderDetail> { returnOrderDetail });

                    #region 退款成功后，消息通知给用户
                    ReturnMessage(order);
                    #endregion

                    #region 退款成功后，将退款单数据推入MQ，并需要退还已经发放的奖励
                    if (refundNotify.Success)
                    {
                        postReturnSaleToMQTaskRep.Insert(new PostReturnSaleToMQTask()
                        {
                            ReturnOrderID = orderReturn.ID
                        });
                    }
                    #endregion

                    #region 交易分账解冻
                    //自提订单最后一退款需要发起抽佣
                    if (order.DeliverType == DeliverType.StorePickup)
                    {
                        var orderDetailPickUp = orderDetailPickUpRep.GetList(o => o.OrderID == order.ID) ?? new List<OrderDetailPickUp>();
                        var orderDetails = context.OrderDetails.Where(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order && x.Status == Status.Normal && !x.IsRefunding).ToList();
                        if (orderDetailPickUp.Sum(o => o.PickUpQuantity) == orderDetails.Sum(o => o.Quantity - o.BackQuantity))
                        {
                            generalBrokerageShareTaskRep.ProcessTask(order.ID, DateTime.Now);
                        }
                    }
                    TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(order);
                    #endregion

                    #region 分销佣金退还、解冻

                    if (_orderDetail.DAID > 0 && string.IsNullOrEmpty(_orderDetail.DistributionNo) == false)
                    {
                        DistributionBusiness.GetInstance.AddAdjustTask(_orderDetail.ID, returnOrderDetail.BackQuantity);

                        //自动退款时，可能需要再退款成功后生成一个解冻任务
                        DistributionBusiness.GetInstance.AddDisReleaseTasks(order);
                    }

                    #endregion

                    #region 退货退券
                    //单个sku必须全部退款
                    if (_orderDetail.IsAllRefund)
                    {
                        CouponReturn(context, order, _orderDetail.ID);
                    }
                    #endregion
                    #region 电子券商品退款成功后，需要作废券
                    if (returnOrderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
                    {
                        OrderCouponBusiness.GetInstance.CancelCouponByOrderDetailId(order, order.MallID, order.UID, order.UserName, (int)order.DataSource, orderReturn.OrderDetailID, orderReturn);
                    }

                    #endregion

                    //退款成功更新优惠明细的 OrderTime值
                    orderPromotionDetailRep.UpdateOne(x => x.ReturnOrderID == orderReturn.ID && x.Type == OrderPromotionDetailType.OrderBack, x => x.Set(t => t.OrderTime, DateTime.Now));

                    //若是定制单处理定制单状态
                    CostomOrderRefund(order, orderReturn, _orderDetail, returnOrderDetail);

                    //添加券解冻任务
                    if (returnOrderDetail.ProductPrepaidType == ProductPrepaidType.Coupon && order.OrderType != OrderType.TiktokCode)
                    {
                        var orderExpand = orderExpandRep.Get(x => x.OrderID == orderID) ?? new OrderExpand();
                        if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                        {
                            couponOrderThawTaskRep.InsertTask(orderReturn.MallID, orderID, orderExpand);
                        }
                    }
                    AddMsgPool(order, orderReturn, 20);
                    moneyOffBudgetReturnRep.Insert(new MoneyOffBudgetReturnTask(orderReturn.MallID, order.OrderTradeNo, order.ID, orderReturn.ID, 3));
                    pointsCashBudgetReturnTaskRep.Insert(new PointsCashBudgetReturnTask(orderReturn.MallID, 3, order.OrderTradeNo, order.ID, orderReturn.ID));
                    memberBudgetReturnTaskRep.Insert(new MemberBudgetReturnTask(orderReturn.MallID, order.OrderTradeNo, order.ID, orderReturn.ID, 3));
                    //添加第三方异步交互退单任务
                    //AddTPAfsOrderTask(orderReturn, order);
                    //添加商品同步任务
                    if (order.DataSource == DataSource.TiktokApplet && order.OrderType != OrderType.TiktokCode)
                    {
                        tTProductTaskRep.Insert(new TiktokProductTask(_orderDetail.MallID, _orderDetail.ProductID, 0, "退款成功", 2));
                    }

                    rep_Redis.LockRelease(orderID + "", "ReturnOrder");
                }
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(orderID + "", "ReturnOrder");
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 添加第三方异步交互退单任务
        /// </summary>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        public void AddTPAfsOrderTask(ReturnOrder orderReturn, Order order)
        {
            ThirdPartyAfsOrderTask tpafsOrderTask = new ThirdPartyAfsOrderTask()
            {
                MallID = orderReturn.MallID,
                OrderID = orderReturn.OrderID,
                ReturnOrderID = orderReturn.ID,
                ProductSource3TP = order.ProductSource3TP,
                TaskStatus = ShoppingMall.Enum.Task.TaskStatus.Wait,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };
            ThirdPartyAfsOrderTaskRep.Add(tpafsOrderTask);
        }

        /// <summary>
        /// 定制单库存退还
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="returnOrderDetail"></param>
        /// <param name="context"></param>
        private void CustomReturnInventory(Order order, ReturnOrder orderReturn, OrderDetail returnOrderDetail, EFContext context)
        {
            var task = new DrpReturnStockTask();
            task.MallID = order.MallID;
            task.OrderTradeID = order.OrderTradeID;
            task.ReturnItemID = orderReturn.ID;
            task.UID = order.UID;
            task.ReturnType = 2;
            drpReturnStockTaskRep.Insert(task);
        }

        /// <summary>
        /// 退款回调
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderDetail"></param>
        private void CostomOrderRefund(Order order, ReturnOrder returnOrder, OrderDetail orderDetail, OrderDetail returnOrderDetail)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID && x.OrderNo == order.OrderNo);
            var customOrderDetails = customOrderDetailRep.GetList(x => x.OrderID == order.ID);

            var currCOrderDetail = customOrderDetails.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);

            COrderDetailStatus corderDetailStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderDetailStatus.UnCustom : COrderDetailStatus.Customed;
            if (corderDetailStatus == COrderDetailStatus.UnCustom && currCOrderDetail.Quantity == currCOrderDetail.BackQuantity)
            {
                corderDetailStatus = COrderDetailStatus.Refunded;
            }
            else if (corderDetailStatus == COrderDetailStatus.Customed && currCOrderDetail.Quantity == currCOrderDetail.BackQuantity)
            {
                corderDetailStatus = COrderDetailStatus.SaleAftered;
            }

            customOrderDetailRep.UpdateOne(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID, x => x.Set(t => t.COrderDetailStatus, corderDetailStatus)
              .Set(t => t.UpdatorID, 0).Set(t => t.Updator, "系统回调").Set(t => t.UpdateTime, DateTime.Now));
            if (corderDetailStatus == COrderDetailStatus.Refunded)
            {
                orderCustomizeDetailRep.UpdateMany(x => x.COrderDetailID == orderDetail.ID, x => x.Set(t => t.Status, Status.Deleted)
               .Set(t => t.UpdatorID, 0).Set(t => t.Updator, "系统回调-全部退款").Set(t => t.UpdateTime, DateTime.Now));
            }

            COrderStatus customOrderStatus = GetCOrderStatus(customOrderDetails, currCOrderDetail, returnOrder, corderDetailStatus);
            if (customOrderStatus != COrderStatus.None)
            {
                customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.COrderStatus, customOrderStatus)
                .Set(t => t.UpdatorID, 0).Set(t => t.Updator, "系统回调").Set(t => t.UpdateTime, DateTime.Now));
            }

            if (returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount)
            {
                Status status = orderDetail.Quantity == orderDetail.BackQuantity ? Status.Deleted : Status.Normal;
                wineCellarRep.UpdateOne(x => x.COrderID == currCOrderDetail.COrderID && x.COrderDetailID == currCOrderDetail.ID,
                    x => x.Inc(t => t.Quantity, -returnOrderDetail.BackQuantity).Set(t => t.Status, status)
                    .Set(t => t.UpdatorID, 0).Set(t => t.Updator, "退款回调").Set(t => t.UpdateTime, DateTime.Now));
            }


            if (order.OrderType != OrderType.CustomCreation && order.OrderType != OrderType.Custom) { return; }
            //退款成功调整分销相关表数据
            DrpOrderRefund(returnOrder, order);

            //只要存在售后，分销侧 展示已售后
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, COrderStatus.SaleAftered));
        }





        /// <summary>
        /// 获取订单状态
        /// </summary>
        /// <param name="customOrderDetails"></param>
        /// <param name="currCOrderDetail"></param>
        /// <param name="returnOrder"></param>
        /// <param name="corderDetailStatus"></param>
        /// <returns></returns>
        private COrderStatus GetCOrderStatus(List<CustomOrderDetail> customOrderDetails, CustomOrderDetail currCOrderDetail, ReturnOrder returnOrder, COrderDetailStatus corderDetailStatus)
        {
            var remindCount = customOrderDetails.Count(x => x.ID != currCOrderDetail.ID && (x.COrderDetailStatus == COrderDetailStatus.Refunding || x.COrderDetailStatus == COrderDetailStatus.SaleAftering));
            //存在正在退款的
            if (remindCount > 0)
            {
                return COrderStatus.None;
            }
            remindCount = customOrderDetails.Count(x => x.ID != currCOrderDetail.ID && (x.COrderDetailStatus == COrderDetailStatus.Refunding || x.COrderDetailStatus == COrderDetailStatus.SaleAftering) && x.COrderDetailStatus != COrderDetailStatus.Refunded && x.COrderDetailStatus != COrderDetailStatus.SaleAftered);
            if (remindCount > 0)
            {
                return returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.UnCustom : COrderStatus.Accomplished;
            }

            remindCount = customOrderDetails.Sum(x => x.Quantity - x.BackQuantity);
            if (remindCount > 0)
            {
                return returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.UnCustom : COrderStatus.Accomplished;
            }
            if (corderDetailStatus == COrderDetailStatus.Refunded)
            {
                return COrderStatus.Refunded;
            }
            if (corderDetailStatus == COrderDetailStatus.SaleAftered)
            {
                return COrderStatus.SaleAftered;
            }
            if (corderDetailStatus == COrderDetailStatus.UnCustom)
            {
                return COrderStatus.UnCustom;
            }
            if (corderDetailStatus == COrderDetailStatus.Customed)
            {
                return COrderStatus.Accomplished;
            }
            return COrderStatus.None;
        }

        /// <summary>
        /// 自动退款
        /// </summary>
        /// <param name="autoRefundRequest"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoRefundModel>> AutoRefund(AutoRefundRequest request)
        {
            ResponseModel<AutoRefundModel> result = new ResponseModel<AutoRefundModel>();

            #region 获取当前商场、商户的基础配置
            MallConfig mallConfig = GetMallConfig(request.MallID);
            #endregion

            //创建退款申请单
            var addRefundResponse = await AddRefundOrderIn(request, 2);
            if (addRefundResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<AutoRefundModel>() { Code = addRefundResponse.Code, Message = addRefundResponse.Message };
            }
            Order order = addRefundResponse.Data.Order;
            OrderTrade orderTrade = addRefundResponse.Data.OrderTrade;
            OrderDetail orderDetail = addRefundResponse.Data.OrderDetail;
            ReturnOrder orderReturn = addRefundResponse.Data.ReturnOrder;
            OrderDetail returnOrderDetail = addRefundResponse.Data.ReturnOrderDetail;

            #region 获取当前商户的短信提醒配置
            var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(order.MallID, order.ShopID);
            #endregion

            //定制单处理
            CustomOrderUpdateReunding(order, orderDetail, request.UID, request.UName, orderReturn, request.BackQuantity, returnOrderDetail);

            #region 昂捷订单退款退货
            var rmisRefundResponse = RMISRefund(request.UID, request.UName, order, orderDetail, orderReturn, returnOrderDetail);
            if (rmisRefundResponse.Code != (int)CodeEnum.Success)
            {
                return new ResponseModel<AutoRefundModel>() { Code = rmisRefundResponse.Code, Message = rmisRefundResponse.Message };
            }
            #endregion
            //自动退支付
            AutoRefundPay(request.UID, request.UName, mallConfig, order, orderTrade, orderDetail, orderReturn, returnOrderDetail, shopMessageConfig, addRefundResponse.Data.IsReturnPostFee);

            //解除并发锁
            rep_Redis.LockRelease(request.UID.ToString(), "ARO");

            result.Data = new AutoRefundModel() { ReturnOrderID = orderReturn.ID, ReturnOrderDetailID = returnOrderDetail.ID };
            return result;
        }

        #region 获取指定商场的商场配置
        /// <summary>
        /// 获取指定商场的商场配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public MallConfig GetMallConfig(long mallID)
        {
            MallConfig mallConfig = mallConfigRep.GetByMallID(mallID);
            if (mallConfig == null)
            {
                //若该商场没有配置过MallConfig，则给一个有默认值的实体
                mallConfig = new MallConfig()
                {
                    IsAllowOfflineReturn = false
                };
            }
            if (!mallConfig.IsAllowOfflineReturn.HasValue)
            {
                mallConfig.IsAllowOfflineReturn = false;
            }

            return mallConfig;
        }
        #endregion

        #region 昂捷订单退款退货
        /// <summary>
        /// 昂捷订单退款退货
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderReturn"></param>
        /// <param name="returnOrderDetail"></param>
        /// <returns></returns>
        private ResponseModel<CodeEnum> RMISRefund(long userID, string userName, Order order, OrderDetail orderDetail, ReturnOrder orderReturn, OrderDetail returnOrderDetail)
        {
            //昂捷订单下单如果失败，则不需要走这次退款退货
            if (order.ProductSource3TP == ProductSource3TP.RMIS && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.CreateFailed && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.None && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.UnPayed)
            {
                using (OrderUnitOfWork work = new OrderUnitOfWork())
                {
                    var isLastRefund = IsAllRefunded(work, order.ID, returnOrderDetail, true); //判断是否为最后一笔退款

                    var orderAllDetails = work.OrderDetailRep.GetList(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                         r.Status == Mc.Mall.Enum.Status.Normal).ToList();

                    //var rMIS_RefundRes = RMIS_Refund(order, orderReturn, orderDetail, isLastRefund, new List<OrderDetail>() { returnOrderDetail }, orderAllDetails);
                    var rMIS_RefundRes = RMISAfterSale(work, order, orderReturn, orderDetail, isLastRefund, new List<OrderDetail>() { returnOrderDetail }, orderAllDetails);
                    if (rMIS_RefundRes.Code != CodeEnum.Success.GetValue())
                    {
                        #region 失败时，需要回滚订单数据
                        AutoCancelReturnOrder(userID, userName, order, orderReturn, orderDetail, returnOrderDetail);
                        #endregion

                        rep_Redis.LockRelease(userID.ToString(), "ARO");
                        return new ResponseModel<CodeEnum>() { Code = CodeEnum.Error.GetValue(), Message = $"昂捷订单退款退货失败-{rMIS_RefundRes.Message}" };
                    }
                }
            }

            return new ResponseModel<CodeEnum>();
        }
        #endregion


        #region 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// <summary>
        /// 创建退款申请单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoRefundModel>> AddRefundOrder(AutoRefundRequest request)
        {
            var addResponse = await AddRefundOrderIn(request, 1);
            if (addResponse.Code == (int)CodeEnum.Success)
            {
                //解除并发锁
                rep_Redis.LockRelease(request.UID.ToString(), "ARO");
            }

            //拼接返回值
            var response = new ResponseModel<AutoRefundModel>() { Code = addResponse.Code, Message = addResponse.Message };
            if (addResponse.Data != null)
            {
                response.Data = new AutoRefundModel()
                {
                    ReturnOrderID = addResponse.Data.ReturnOrder.ID,
                    ReturnOrderDetailID = addResponse.Data.ReturnOrderDetail.ID
                };
            }
            return response;
        }

        /// <summary>
        /// 创建退款申请单 - 内部使用
        /// </summary>
        /// <param name="request"></param>
        /// <param name="addInType">1：C端申请退款，2：自动退款</param>
        /// <returns></returns>
        public async Task<ResponseModel<AddRefundOrderBModel>> AddRefundOrderIn(AutoRefundRequest request, int addInType)
        {
            #region 并发锁
            bool locked = rep_Redis.LockeTake(request.UID.ToString(), "ARO", 20);
            if (!locked)
            {
                return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.RepeatSubmit.GetValue(), Message = "已申请退款，请勿重复操作" };
            }
            #endregion

            #region 获取当前商场、商户的基础配置
            MallConfig mallConfig = GetMallConfig(request.MallID);
            #endregion

            Order order = null;
            OrderTrade orderTrade = null;
            OrderDetail orderDetail = null;
            List<ReturnOrder> returnOrderList = new List<ReturnOrder>();
            using (OrderUnitOfWork work = new OrderUnitOfWork())
            {
                #region Order Get And Check
                order = work.OrderRep.Get(request.OrderID);
                if (order == null || order.ID == 0)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "申请退款失败，请刷新页面或联系系统管理员" };
                }
                //京东江湖订单不支持自动退款,因为自动退款无法绕开京东售后的审核
                if (order.ProductSource3TP == ProductSource3TP.JD)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "京东江湖商品不支持自动退款，因为无法预知京东售后单的审核状态" };
                }
                //商场可配置已提货的自提订单是否可以申请退款
                if (order.OrderStatus == OrderStatus.Accomplished && order.DeliverType == DeliverType.StorePickup && !mallConfig.IsAllowOfflineReturn.Value)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "抱歉，已经提货的订单不允许申请退款" };
                }
                if (!request.IsForce && order.OrderStatus != OrderStatus.Payed && order.OrderStatus != OrderStatus.Accomplished)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "当前订单状态无法申请退款，请刷新页面或联系系统管理员" };
                }

                #endregion

                #region OrderTrade Get And Check

                orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
                if (orderTrade == null || orderTrade.ID == 0)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "申请退款失败，请刷新页面或联系系统管理员" };
                }

                #endregion

                #region OrderDetail Get And Check

                orderDetail = work.OrderDetailRep.Get(request.OrderDetailID);
                if (orderDetail == null || orderDetail.ID == 0)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "申请退款失败，请刷新页面或联系系统管理员" };
                }

                if (orderDetail.BackQuantity + request.BackQuantity > orderDetail.Quantity)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "退款商品数量不足" };
                }

                #endregion

                #region ReturnOrder Get And Check

                returnOrderList = ReturnOrderBusiness.GetInstance.GetListByOrderIds(new List<long>() { request.OrderID });
                //判断当前OrderDetail是否可以提交申请
                var returnOrderS = new ReturnOrder();
                var validReturnOrders = returnOrderList.Where(x => x.OrderDetailID == orderDetail.ID
                                                          && x.ReturnOrderStatus != ReturnOrderStatus.Canceled
                                                          && x.ReturnOrderStatus != ReturnOrderStatus.Reject
                                                          && x.ReturnOrderStatus != ReturnOrderStatus.ReturnFail).OrderByDescending(x => x.ID).ToList();
                if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Send)
                {

                    //如果是自提的话 不做校验 （自提订单可以多次退款，包括预期自动退款）
                    if (order.DeliverType == DeliverType.StorePickup)
                    {
                        returnOrderS = null;
                    }
                    else  // 未受理前,仅判断未受理前的退款单的状态
                    {
                        returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
                    }
                }
                else
                {
                    //确认收货后，需过滤掉未受理前的退款单状态，仅参考确认收货后的退款单
                    returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
                }

                if (returnOrderS != null && returnOrderS.ID > 0 && order.DeliverType != DeliverType.Coupon)
                {
                    rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                    return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = "不能重复提交退款申请" };
                }

                #endregion
            }

            //西瓜券退款
            var res = await RefundXGCoupon(order, orderDetail);
            if (res.Code != 1)
            {
                rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                return new ResponseModel<AddRefundOrderBModel>() { Code = res.Code, Message = res.Message };
            }


            //获取商户信息
            var shop = MallShopBusiness.GetInstance.GetShop(order.MallID, order.ShopID);

            #region 生成退款单、退款明细数据
            var resRO = initReturnOrders(order, orderDetail, mallConfig, order.MallID, request.BackQuantity, order.UID, order.UserName, shop, request.ReturnNote
                , request.ReturnReason, request.IsForce, request.NoReturnPostFee, addInType);
            if (resRO.Code != CodeEnum.Success.GetValue())
            {
                rep_Redis.LockRelease(request.UID.ToString(), "ARO");
                return new ResponseModel<AddRefundOrderBModel>() { Code = CodeEnum.Error.GetValue(), Message = resRO.Message };
            }
            #endregion

            //拼接结果集
            AddRefundOrderBModel model = new AddRefundOrderBModel()
            {
                OrderTrade = orderTrade,
                Order = order,
                OrderDetail = orderDetail,
                ReturnOrder = resRO.Data.Item1,
                ReturnOrderDetail = resRO.Data.Item2,
                IsReturnPostFee = resRO.Data.Item3,
                Shop = shop
            };

            return new ResponseModel<AddRefundOrderBModel>() { Data = model };
        }
        #endregion

        /// <summary>
        /// 自动退支付（已有退款单时走此逻辑）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel AutoRefundPay(AutoRefundPayRequest request)
        {
            ResponseModel result = new ResponseModel();

            #region 获取当前商场、商户的基础配置
            MallConfig mallConfig = GetMallConfig(request.MallID);
            #endregion
            #region 获取商户信息
            var shop = MallShopBusiness.GetInstance.GetShop(request.MallID, request.ShopID);
            #endregion
            #region 获取当前商户的短信提醒配置
            var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(request.MallID, request.ShopID);
            #endregion

            Order order = null;
            OrderTrade orderTrade = null;
            OrderDetail orderDetail = null;
            ReturnOrder orderReturn = null;
            OrderDetail returnOrderDetail = null;
            using (OrderUnitOfWork work = new OrderUnitOfWork())
            {
                order = work.OrderRep.Get(request.OrderID);
                orderTrade = work.OrderTradeRep.Get(x => x.ID == order.OrderTradeID);
                orderDetail = work.OrderDetailRep.Get(request.OrderDetailID);
                orderReturn = work.ReturnOrderRep.Get(request.ReturnOrderID);
                returnOrderDetail = work.OrderDetailRep.Get(orderReturn?.ReturnOrderDetailID ?? 0);
                if (order == null || orderTrade == null || orderDetail == null || orderReturn == null || returnOrderDetail == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "未找到相关退单数据";
                    return result;
                }
            }

            //自动退支付
            bool isFailed = AutoRefundPay(request.UID, request.UName, mallConfig, order, orderTrade, orderDetail, orderReturn, returnOrderDetail, shopMessageConfig, !request.NoReturnPostFee);
            return result;
        }

        /// <summary>
        /// 自动退支付（已有退款单时走此逻辑）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallConfig"></param>
        /// <param name="order"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderReturn"></param>
        /// <param name="returnOrderDetail"></param>
        /// <param name="shopMessageConfig"></param>
        /// <param name="isReturnPostFee"></param>
        /// <returns></returns>
        public bool AutoRefundPay(long userID, string userName, MallConfig mallConfig, Order order, OrderTrade orderTrade, OrderDetail orderDetail, ReturnOrder orderReturn
            , OrderDetail returnOrderDetail, ShopMessageConfig shopMessageConfig, bool isReturnPostFee)
        {
            var isFailed = false;

            #region 创建退款单

            //防止既创建了退款单，又去走退款流程（注：如果创建退款单的话，则在退款回调里面会走退款流程）
            var haveCashPay = false;

            //创建退款单（如果有进行过现金支付，且本次需要退还现金）
            if (order.PayType != PayType.NoSelect && order.OrderPayStatus == OrderPayStatus.Payed && orderReturn.ReturnAmount > 0 && order.DataSource != DataSource.DouDian && order.DataSource != DataSource.TiktokApplet)
            {
                haveCashPay = true;
                var res = CreateRefund(order, userID, userName, orderReturn, orderTrade, returnOrderDetail.BackQuantity, orderDetail.BackQuantity, orderDetail.Quantity, isReturnPostFee);

                if (res.Code != CodeEnum.Success.GetValue())
                {
                    isFailed = true;
                }
            }

            #endregion

            #region 纯积分支付时，直接走退款成功流程

            /**
            *  如果仅用了积分支付，则在审核通过时，直接走退款成功流程，否则走创建退款单流程（废弃：因为已发货的订单是不退运费的）
            *  只要没有走“申请退款单”流程，则一定会走“审核通过退款”的流程（表示只退积分、不退金额）
            */
            if (isFailed == false && haveCashPay == false)
            {
                var refundNotifyRequest = new RefundNotifyRequest()
                {
                    RefundNo = orderReturn.RefundNo,
                    RefundTime = DateTime.Now,
                    Success = true
                };
                var notifyRes = RefundCallBack(refundNotifyRequest, isTiktok: order.PayType == PayType.TiktokPay);
                if (notifyRes.Code != CodeEnum.Success.GetValue())
                {
                    isFailed = true;
                }
                else
                {
                    // 退款成功更新优惠明细的 OrderTime值
                    orderPromotionDetailRep.UpdateOne(x => x.ReturnOrderID == orderReturn.ID && x.Type == OrderPromotionDetailType.OrderBack, x => x.Set(t => t.OrderTime, DateTime.Now));
                }
            }

            #endregion

            if (isFailed)
            {
                #region 失败时，需要回滚订单数据

                AutoCancelReturnOrder(userID, userName, order, orderReturn, orderDetail, returnOrderDetail);

                #endregion
            }

            #region 退还消费积分

            ReturnConsume(true, order, orderReturn, orderTrade);

            #endregion

            #region 用户退单提醒任务 -通知商户

            if (shopMessageConfig != null && shopMessageConfig.IsReturnRemind)
            {
                ShopMessageSendTaskBusiness.GetInstance.Add(new ShopMessageSendTask
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderId = order.ID,
                    ReturnOrderId = orderReturn.ID,
                    MessageType = ShoppingMall.Entity.ShopMessage.MessageType.ReturnOrder
                });
            }
            //退款申请的短信通知
            SendByReturn(order.MallID, userID, mallConfig.OrderReturnPhone, order.Receiver, order.OrderNo, mallConfig.OrderReturnSmsTemplate);
            #endregion

            #region 抖店来的订单不跟支付中心交互，所以直接调用退款成功回调来完成全部退款流程
            if (order.ProductSource3TP == ProductSource3TP.JDCPT && order.DataSource == DataSource.DouDian)
            {
                RefundNotifyRequest refundNotifyRequest = new RefundNotifyRequest()
                {
                    RefundNo = orderReturn.RefundNo,
                    RefundTime = DateTime.Now,
                    Success = true
                };
                var notifyRes = RefundCallBack(refundNotifyRequest);
                if (notifyRes.Code != CodeEnum.Success.GetValue())
                {
                    isFailed = true;
                }
                else
                {
                    // 退款成功更新优惠明细的 OrderTime值
                    orderPromotionDetailRep.UpdateOne(x => x.ReturnOrderID == orderReturn.ID && x.Type == OrderPromotionDetailType.OrderBack, x => x.Set(t => t.OrderTime, DateTime.Now));
                }
            }
            #endregion

            return isFailed;
        }

        /// <summary>
        /// 更新定制单相关信息
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="returnOrder"></param>
        /// <param name="backQuantity"></param>
        /// <param name="returnOrderDetail"></param>
        public void CustomOrderUpdateReunding(Order order, OrderDetail orderDetail, long uid, string uName, ReturnOrder returnOrder, int backQuantity, OrderDetail returnOrderDetail)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            //定制单
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID);
            double backServiceFee = Convert.ToDouble(Convert.ToDecimal(customOrder.BackServiceFee) + returnOrderDetail.BackServiceFee);
            decimal backServiceBonus = Convert.ToDecimal(customOrder.BackServiceBonus) + returnOrderDetail.BackServiceBonus;
            double subTotalPrice = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPrice) - returnOrder.ReturnAmount);
            double subTotalBonus = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPoints) - returnOrder.ReturnBonus);
            COrderStatus corderStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.Refunding : COrderStatus.SaleAftering;
            customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.COrderStatus, corderStatus)
            .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.SubTotalPoints, subTotalBonus)
            .Set(t => t.BackTotalPrice, Convert.ToDouble(Convert.ToDecimal(customOrder.BackTotalPrice) + returnOrder.ReturnAmount))
            .Set(t => t.BackPoints, Convert.ToDouble(Convert.ToDecimal(customOrder.BackPoints) + returnOrder.ReturnBonus))
            .Set(t => t.BackServiceFee, backServiceFee).Set(t => t.BackServiceBonus, backServiceBonus)
            .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));

            //定制单明细
            var customOrderDetail = customOrderDetailRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID);
            double backServiceFee1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.BackServiceFee) + returnOrderDetail.BackServiceFee);
            decimal backServiceBonus1 = Convert.ToDecimal(customOrderDetail.BackServiceBonus) + returnOrderDetail.BackServiceBonus;

            double subTotalPrice1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.SubTotalPrice) - returnOrder.ReturnAmount);
            double subTotalBonus1 = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.SubTotalPoints) - returnOrder.ReturnBonus);
            COrderDetailStatus status = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderDetailStatus.Refunding : COrderDetailStatus.SaleAftering;
            customOrderDetailRep.UpdateOne(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID, x => x.Set(t => t.COrderDetailStatus, status)
             .Set(t => t.SubTotalPrice, subTotalPrice1).Set(t => t.SubTotalPoints, subTotalBonus1)
             .Set(t => t.BackTotalPrice, Convert.ToDouble((decimal)customOrderDetail.BackTotalPrice + returnOrder.ReturnAmount))
             .Set(t => t.BackTotalPoints, Convert.ToDouble(Convert.ToDecimal(customOrderDetail.BackTotalPoints) + returnOrder.ReturnBonus))
             .Set(t => t.BackServiceFee, backServiceFee1).Set(t => t.BackServiceBonus, backServiceBonus1)
             .Inc(t => t.BackQuantity, backQuantity)
            .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
        }


        /// <summary>
        /// 昂捷商品退款 废弃 2022-01-04
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="isLastRefund"></param>
        /// <param name="returnOrderDetails"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        //private ResponseModel RMIS_Refund(Order order, ReturnOrder returnOrder, OrderDetail orderDetail, bool isLastRefund, List<OrderDetail> returnOrderDetails, List<OrderDetail> orderDetails)
        //{
        //    ResponseModel response = new ResponseModel();


        //    if (order.ProductSource3TP != ProductSource3TP.RMIS)
        //    {
        //        return response;
        //    }

        //    //售后退货
        //    if (returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct)
        //    {
        //        //先调用【2.7.4增加销售退单接口】
        //        List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID);
        //        var addRMISReturnOrderRes = RMIS_OrderService.GetInstance.RMIS_AddReturnSalesOrder<object>(returnOrder, order, returnOrderDetails, mallConfigRep.GetByMallID, orderPromotionDetails);
        //        if (!addRMISReturnOrderRes.IsSuccess)
        //        {
        //            response.Code = CodeEnum.Error.GetValue();
        //            response.Message = "昂捷增加销售退单失败：" + addRMISReturnOrderRes.Message;
        //            return response;
        //        }

        //        //再调用【2.8.1商品销售单退货入库】
        //        var salesOrderEntryRes = RMIS_OrderService.GetInstance.RMIS_SalesOrderEntry<object>(returnOrder.MallID, returnOrder.RefundNo);
        //        if (!salesOrderEntryRes.IsSuccess)
        //        {
        //            response.Code = CodeEnum.Error.GetValue();
        //            response.Message = "昂捷退货入库失败：" + salesOrderEntryRes.Message;
        //            return response;
        //        }
        //    }
        //    //未发货前退款
        //    else
        //    {
        //        if (isLastRefund)
        //        {
        //            //未发货全部退款，调用【2.7.3取消销售订单】
        //            var returnSalesOrderRes = RMIS_OrderService.GetInstance.ReturnSalesOrder<object>(order);
        //            if (!returnSalesOrderRes.IsSuccess)
        //            {
        //                response.Code = CodeEnum.Error.GetValue();
        //                response.Message = "昂捷取消销售订单失败：" + returnSalesOrderRes.Message;
        //                return response;
        //            }
        //        }
        //        else
        //        {

        //            //未发货部分退款，调用【2.7.2修改销售订单】
        //            List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.Order);
        //            var updateSalesOrderRes = RMIS_OrderService.GetInstance.UpdateSalesOrder<object>(order, orderDetails, orderDetail, mallConfigRep.GetByMallID, orderPromotionDetails);
        //            if (!updateSalesOrderRes.IsSuccess)
        //            {
        //                response.Code = CodeEnum.Error.GetValue();
        //                response.Message = "昂捷修改销售订单失败：" + updateSalesOrderRes.Message;
        //                return response;
        //            }
        //        }
        //    }

        //    return response;
        //}

        /// <summary>
        /// 券退还 sku 全退
        /// 退券条件：
        /// 1、单个Sku必须全部退款
        /// 2、同一笔交易单，无除此之外的订单使用该张优惠券
        /// 3、相同订单无别的商品使用该张优惠券
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        public void CouponReturn(EFContext context, Order order, long orderDetailId)
        {
            var promotionTypes = new List<PromotionType> {
                PromotionType.DiscountCoupon,
                PromotionType.Vouchers
                };
            var orderDetailPromotion = orderPromotionDetailRep.GetOrderDetailPromotion(order.ID, orderDetailId, promotionTypes);

            //判断是否使用优惠券
            if (orderDetailPromotion != null)
            {
                //获取同一笔交易单没有全部退款的订单
                var orderIds = context.Orders.Where(o => o.OrderTradeID == order.OrderTradeID && !o.IsAllRefund).Select(o => o.ID).ToList();
                List<PromotionItem> promotionItems = orderDetailPromotion.PromotionItems.Where(o => promotionTypes.Contains(o.Type)).ToList();
                //获取同笔交易单没有全部退款的订单明细
                var orderDetailIds = context.OrderDetails.Where(o => orderIds.Contains(o.OrderID) && o.ID != orderDetailId && !o.IsAllRefund && o.OrderMode == OrderMode.Order).Select(o => o.ID).ToList();

                //除次之外无别的商品，直接退券
                if (orderDetailIds.Count() == 0)
                {
                    AddCouponReturnTask(order, orderDetailId, promotionItems);
                }
                else
                {
                    List<PromotionItem> ReturnPromotionItems = new List<PromotionItem>();
                    foreach (var item in promotionItems)
                    {
                        //查找是否存在使用相同优惠券的未退款的订单明细，表示该优惠券不能退款
                        var isExist = orderPromotionDetailRep.IsExistCouponPromotionByVCode(orderIds, orderDetailIds, item.CouponID, item.CouponCode, item.VCode);
                        if (!isExist)
                        {
                            ReturnPromotionItems.Add(item);
                        }
                    }
                    if (ReturnPromotionItems.Count > 0)
                    {
                        AddCouponReturnTask(order, orderDetailId, ReturnPromotionItems);
                    }
                }

            }
        }

        /// <summary>
        /// 添加退券任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="promotionItems"></param>
        private void AddCouponReturnTask(Order order, long orderDetailId, List<PromotionItem> promotionItems)
        {
            var m = new CouponRollbackTask();
            m.MallID = order.MallID;
            m.OrderTradNo = order.OrderTradeNo;
            m.OrderId = order.ID;
            m.OrderDetailId = orderDetailId;
            m.Timce = 0;
            m.UID = order.UID;
            m.Coupons = promotionItems.Select(t => new CouponItem
            {
                VCode = t.VCode
            }).ToList();

            couponRollbackTaskRep.Insert(m);
        }

        /// <summary>
        /// 自动退款任务 
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CodeEnum>> AutoRefundTask(string taskId)
        {
            ResponseModel<CodeEnum> result = new ResponseModel<CodeEnum>();

            var task = autoRefundTaskRep.Get(taskId);
            if (task == null)
            {
                return result;
            }

            AutoRefundRequest request = new AutoRefundRequest()
            {
                MallID = task.MallID,
                ShopID = task.ShopID,
                UID = task.UID,
                UName = task.UName,
                OrderID = task.OrderID,
                OrderDetailID = task.OrderDetailID,
                BackQuantity = task.BackQuantity,
                ReturnNote = task.ReturnNote,
                ReturnReason = task.ReturnReason,
                IsForce = task.IsForce,
                NoReturnPostFee = task.NoReturnPostFee,
            };

            var autoRefundResult = await AutoRefund(request);
            result.Code = autoRefundResult.Code;
            result.Message = autoRefundResult.Message;

            if (result.Code == (int)CodeEnum.Success)
            {
                autoRefundTaskRep.DeleteOne(taskId);
            }

            return result;
        }



        /// <summary>
        /// 自动退支付（已有退款单时走此逻辑） 
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public ResponseModel AutoRefundPayTask(string taskId)
        {
            var task = autoRefundPayTaskRep.GetByID(taskId);
            if (task == null)
            {
                return new ResponseModel() { Code = CodeEnum.DataIsNull.GetValue(), Message = "未获取到对应任务" };
            }

            AutoRefundPayRequest request = ModelConverter.ConvertObject<AutoRefundPayTask, AutoRefundPayRequest>(task);
            var result = AutoRefundPay(request);
            if (result.Code == (int)CodeEnum.Success)
            {
                autoRefundPayTaskRep.DeleteByID(taskId);
            }

            return result;
        }


        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> AutoRejectTask(string taskId)
        {
            ResponseModel<CodeEnum> result = new ResponseModel<CodeEnum>();

            var task = refundAutoRejectTaskRep.Get(x => x.ID == taskId && x.Status == Status.Normal);
            if (task == null)
            {
                return result;
            }

            if (task.AutoRejectTime > DateTime.Now)
            {
                result.Code = (int)CodeEnum.Error;
                result.Message = "自动驳回时间未到" + task.AutoRejectTime;
                return result;
            }

            //驳回
            RefundOrderRejectRequest request = new RefundOrderRejectRequest()
            {
                ReturnOrderID = task.ReturnOrderID,
                Reason = task.Reason,
                UpdateID = 0,
                UpdateName = "自动驳回"
            };
            ResponseModel rejectResponse = RefundOrderReject(request);
            if (rejectResponse.Code != (int)CodeEnum.Success)
            {
                result.Code = rejectResponse.Code;
                result.Message = rejectResponse.Message;
                refundAutoRejectTaskRep.FailTask(task.ID, result.Message);
                return result;
            }

            //删除任务
            refundAutoRejectTaskRep.UpdateOne(x => x.ID == task.ID, u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now));

            return result;
        }


        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel RefundOrderReject(RefundOrderRejectRequest request)
        {
            ReturnOrder orderReturn;
            Order order;
            OrderDetail orderDetail;
            using (UnitOfWork work = new UnitOfWork())
            {
                #region 基础数据获取和校验

                orderReturn = work.ReturnOrderRep.Get(request.ReturnOrderID);
                if (orderReturn == null)
                {
                    return new ResponseModel() { Code = (int)CodeEnum.ParamsError, Message = "未查询到退款单数据" };
                }
                if (orderReturn.ReturnOrderStatus != ReturnOrderStatus.Approved && orderReturn.ReturnOrderStatus != ReturnOrderStatus.Request)
                {
                    //Delivering状态时表示用户已经退货，所以不可驳回
                    return new ResponseModel() { Code = (int)CodeEnum.ConfigIsError, Message = "售后单非审核状态，不可自动驳回" };
                }
                order = work.OrderRep.Get(orderReturn.OrderID);
                if (order == null)
                {
                    return new ResponseModel() { Code = (int)CodeEnum.DataIsNull, Message = "未查询到对应订单数据" };
                }
                orderDetail = work.OrderDetailRep.Get(r => r.ID == orderReturn.OrderDetailID);
                var returnOrderDetails = work.OrderDetailRep.GetList(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                   r.OrderMode == OrderMode.ReplenishOrder &&
                                                                   r.ID == orderReturn.ReturnOrderDetailID &&
                                                                   r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                   r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                if (returnOrderDetails.Count == 0)
                {
                    return new ResponseModel() { Code = (int)CodeEnum.DataIsNull, Message = "没有退款中的商品" };
                }
                #endregion

                #region 退款单更新

                orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Reject;
                orderReturn.ReturnOrderStatus = ReturnOrderStatus.Reject;
                orderReturn.CheckReturnTime = DateTime.Now;
                orderReturn.UpdatorID = request.UpdateID;
                orderReturn.Updator = request.UpdateName;
                orderReturn.RejectReason = request.Reason;
                work.ReturnOrderRep.Update(orderReturn);

                #endregion

                #region 判断是否订单是否还有其它正在退款的退款单

                var allOtherReturnOrder = work.ReturnOrderRep.GetList(x => x.OrderID == order.ID && x.ID != request.ReturnOrderID &&
                                (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                || x.ReturnOrderStatus == ReturnOrderStatus.Request
                                || x.ReturnOrderStatus == ReturnOrderStatus.WaitReturn)).ToList();

                if (allOtherReturnOrder.Count > 0)
                {
                    order.IsRefunding = true;
                }
                else
                {
                    order.IsRefunding = false;
                }

                #endregion

                #region 订单Order更新

                order.UpdatorID = request.UpdateID;
                order.Updator = request.UpdateName;
                order.UpdateTime = DateTime.Now;
                order.TotalPoints2 = order.TotalPoints2 + Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                order.BackTotalPoints -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                order.BackTotalPrice -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPrice));
                order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                if (order.BackTotalPrice < 0 || order.BackTotalPoints < 0)
                {
                    return new ResponseModel() { Code = (int)CodeEnum.DataIsError, Message = "驳回金额计算异常" };
                }
                work.OrderRep.Update(order);

                #endregion

                #region 原订单明细更新

                orderDetail.IsRefunding = false;
                orderDetail.BackQuantity -= returnOrderDetails.Sum(x => x.BackQuantity);
                orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPrice));
                orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPoints));
                orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                work.OrderDetailRep.Update(orderDetail);
                #endregion

                #region 退款单明细更新

                foreach (var item in returnOrderDetails)
                {
                    item.Status = Mc.Mall.Enum.Status.Deleted;
                    item.OrderDetailStatus = OrderDetailStatus.SystemClose;
                    item.Updator = request.UpdateName;
                    item.UpdatorID = request.UpdateID;
                    item.UpdateTime = DateTime.Now;
                    work.OrderDetailRep.Update(item);
                }
                #endregion

                work.Save();

                #region 更新订单优惠明细
                foreach (var item in returnOrderDetails)
                {
                    CancelOrderPromotionDetail(orderDetail, item, orderReturn);
                }
                #endregion


                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, order.UID, order.UserName, request.Reason, OrderOperateType.Refund_Pay);
            }
            AddMsgPool(order, orderReturn);
            return new ResponseModel() { Message = "操作成功" };
        }



        /// <summary>
        ///指定订单状态变更添加消息池
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        private void AddMsgPool(Order order, ReturnOrder returnOrder, int status = 30)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDJingXuan)
            {
                return;
            }
            var orderExpand = orderExpandRep.GetByOrderID(order.ID) ?? new OrderExpand();
            if (string.IsNullOrWhiteSpace(orderExpand.DownstreamOrderNo))
            {
                _logger.Error($"橙券订单取消未获取到业务单号,需重新添加到消息池");
                return;
            }
            var content = Newtonsoft.Json.JsonConvert.SerializeObject(new VirtualRefundMsgModel(orderExpand.DownstreamOrderNo, (int)ProductPlatformEnum.JDPlus_Direct, status, returnOrder.RejectReason));
            MsgPoolService.GetInstance.AddOrderMsg(ShoppingMall.Enum.other.SubMessageType.ORDER_REFUND_RESULT, orderExpand.DownstreamOrderNo, content, order.ProductSource3TP, order.MallID);
        }

        /// <summary>
        /// 添加退款记录
        /// </summary>
        public void AddReturnOrderRecord(long mallId, long shopId, long returnOrderId, NewRefundRequest request)
        {
            var returnOrderRetry = new ReturnOrderRecord();
            returnOrderRetry.MallId = mallId;
            returnOrderRetry.ShoppId = shopId;
            returnOrderRetry.ReturnNo = request.RefundNo;
            returnOrderRetry.ReturnOrderId = returnOrderId;
            returnOrderRetry.SharingReturnNo = request.SharingReturnNo;
            returnOrderRetry.SubsidyReturnNo = request.SubsidyReturnEntity?.SubsidyReturnNo ?? "";
            returnOrderRetry.ReqJson = JsonConvert.SerializeObject(request);
            returnOrderRecordRep.Insert(returnOrderRetry);
        }

        /// <summary>
        /// 更新退款记录状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="returnOrderId"></param>
        /// <param name="refundNo"></param>
        /// <param name="status"></param>
        public void UpdateReturnOrderRecord(long mallId, long shopId, long returnOrderId, string refundNo, ReturnOrderRecordStatus status)
        {
            returnOrderRecordRep.UpdateMany(x => x.MallId == mallId && x.ShoppId == shopId && x.ReturnOrderId == returnOrderId && x.ReturnNo == refundNo, t => t.Set(o => o.Status, status).Set(x => x.UpdateTime, DateTime.Now));
        }

        #region 查询退款单数据

        /// <summary>
        /// 查询退款单信息
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public ResponseModel<ReturnOrderSearchResponse> Search(ReturnOrderSearchRequest search)
        {
            using (var context = new OrderUnitOfWork())
            {
                ResponseModel<ReturnOrderSearchResponse> result = new ResponseModel<ReturnOrderSearchResponse>()
                {
                    Data = new ReturnOrderSearchResponse()
                };
                Dictionary<long, Tuple<string, string>> productsDic = new Dictionary<long, Tuple<string, string>>();
                try
                {
                    var predicate = GetSearchWhere(search, context);
                    var query = context.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    query = SortBuilder.OrderBy<ReturnOrder>(query, "CreateTime", "");
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var ReturnOrders = query.Skip(skip).Take(search.PageSize).ToList();

                    //获取退款单明细
                    var returnOrderDetailIds = ReturnOrders.Select(r => r.ReturnOrderDetailID).ToList();
                    var returnOrderIds = ReturnOrders.Select(x => x.ID).ToList();
                    var orderDetailsReturnList = context.OrderDetailRep.GetList(r => returnOrderDetailIds.Contains(r.ID) && r.OrderMode == OrderMode.ReplenishOrder).ToList();
                    var orderDetailsReturn = orderDetailsReturnList.GroupBy(x => x.ID).ToDictionary(x => x.Key);
                    var productIds = orderDetailsReturnList.Select(x => x.ProductID).ToList();
                    //获取订单明细
                    var orderDetailIds = ReturnOrders.Select(r => r.OrderDetailID).ToList();
                    var orderDetailList = context.OrderDetailRep.GetList(r => orderDetailIds.Contains(r.ID) && r.OrderMode == OrderMode.Order).ToList();
                    productsDic = context.ProductRep.GetList(x => productIds.Contains(x.ID)).ToDictionary(x => x.ID, t => new Tuple<string, string>(t.Remark1, t.Remark2));
                    var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => returnOrderIds.Contains(o.ReturnOrderID) && o.Type == OrderPromotionDetailType.OrderBack).ToList();
                    var orderPromotionDetailDic = orderPromotionDetailList.GroupBy(x => x.ReturnOrderID).ToDictionary(x => x.Key);
                    List<ReturnOrderItem> returnData = new List<ReturnOrderItem>();
                    var orderIds = ReturnOrders.Select(x => x.OrderID).Distinct().ToList();
                    var orders = context.OrderRep.GetList(x => orderIds.Contains(x.ID)).Select(x => new
                    {
                        x.ID,
                        x.OrderTradeID,
                        x.PayType,
                        x.PayTime,
                        x.TotalPoints,
                        x.CreateTime
                    }).ToList();
                    Dictionary<long, Tuple<decimal, decimal>> ppRate = OrderBusiness.GetInstance.GetPricePointsRate(search.MallID, orders.Select(x => x.OrderTradeID).Distinct().ToList());
                    foreach (var returnOrder in ReturnOrders)
                    {
                        if (orderDetailsReturn.ContainsKey(returnOrder.ReturnOrderDetailID) == false)
                        {
                            continue;
                        }

                        //退款单信息
                        ReturnOrderSModel returnOrderSModel = new ReturnOrderSModel();
                        returnOrderSModel.ReturnOrderItem = ModelConverter.ConvertObject<ReturnOrder, ReturnOrderItem>(returnOrder);
                        var order = orders.FirstOrDefault(x => x.ID == returnOrder.OrderID);
                        returnOrderSModel.ReturnOrderItem.PayType = (int)order.PayType;
                        returnOrderSModel.ReturnOrderItem.PayTime = order.PayTime.HasValue ? order.PayTime.Value : order.CreateTime;
                        //退款单明细信息
                        var returnOrderDetailList = orderDetailsReturn[returnOrder.ReturnOrderDetailID].ToList();
                        returnOrderSModel.ReturnOrderDetailList = ModelConverter.ConvertObject<List<OrderDetail>, List<OrderDetailItem>>(returnOrderDetailList);


                        //优惠信息
                        if (orderPromotionDetailDic != null && orderPromotionDetailDic.Count > 0 && orderPromotionDetailDic.ContainsKey(returnOrder.ID))
                        {
                            //含有积分的情况需要转换
                            var _orderPromotionDetails = orderPromotionDetailDic.ContainsKey(returnOrder.ID) ? orderPromotionDetailDic[returnOrder.ID].ToList() : new List<OrderPromotionDetail>();
                            foreach (var item in _orderPromotionDetails)
                            {
                                var detailItems = item.PromotionItems ?? new List<PromotionItem>();
                                foreach (var it in detailItems)
                                {
                                    //优惠积分转换
                                    var productMoney = item.ProductMoney > 0 ? item.ProductMoney : ppRate[order.OrderTradeID].Item1;
                                    var productBonus = item.ProductBonus > 0 ? item.ProductBonus : ppRate[order.OrderTradeID].Item2;
                                    it.PromotionPrice += ProductHelper.GetPriceByPoint(productMoney, productBonus, it.PromotionPoints);
                                    it.SubPromotionPrice += ProductHelper.GetPriceByPoint(productMoney, productBonus, it.SubPromotionPoints);
                                    it.BackPromotionPrice += ProductHelper.GetPriceByPoint(productMoney, productBonus, it.BackPromotionPoints);
                                }
                            }
                            returnOrderSModel.OrderPromotionDetailItems = ModelConverter.ConvertObject<List<OrderPromotionDetail>, List<ReturnOrderPromotionDetailItem>>(_orderPromotionDetails);
                        }

                        foreach (var x in returnOrderSModel.ReturnOrderDetailList)
                        {
                            var returnOrderDetail = returnOrderDetailList.FirstOrDefault(t => t.ID == x.ID);
                            x.Remark1 = productsDic.ContainsKey(x.ProductID) ? productsDic[x.ProductID].Item1 : "";
                            x.Remark2 = productsDic.ContainsKey(x.ProductID) ? productsDic[x.ProductID].Item2 : "";
                            var orderDetail = orderDetailList.FirstOrDefault(t => t.ID == returnOrderDetail.SourceOrderDetailID);
                            if (ppRate.ContainsKey(order.OrderTradeID))
                            {
                                var productMoney = ppRate[order.OrderTradeID].Item1;
                                var productBonus = ppRate[order.OrderTradeID].Item2;
                                if (orderDetail.OrlSalePrice.HasValue)
                                {
                                    var pointMoney = (orderDetail.Price) * x.BackQuantity - (orderDetail.SubTotalPrice + returnOrderSModel.OrderPromotionDetailItems.Where(t => t.OrderDetailId == x.ID).SelectMany(t => t.PromotionItems).Sum(o => o.BackPromotionPrice));
                                    if (pointMoney <= 0)
                                    {
                                        pointMoney = (x.Price - x.OrlSalePrice.Value) * x.BackQuantity;
                                    }
                                    x.PointsDeductionPrice = ProductHelper.GetPriceByPoint(productMoney, productBonus, Convert.ToDecimal(x.BackPoints));
                                    if (pointMoney < x.PointsDeductionPrice)
                                    {
                                        x.PointsDeductionPrice = pointMoney;
                                    }
                                }
                                else
                                {
                                    x.PointsDeductionPrice = ProductHelper.GetPriceByPoint(productMoney, productBonus, Convert.ToDecimal(x.BackPoints));
                                }
                            }

                        }



                        result.Data.ReturnOrderSModels.Add(returnOrderSModel);
                    }

                    result.Data.ReturnOrderCount = query.Count();

                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }

                return result;
            }
        }

        private Expression<Func<ReturnOrder, bool>> GetSearchWhere(ReturnOrderSearchRequest search, OrderUnitOfWork work)
        {
            var predicate = PredicateBuilder.True<ReturnOrder>();
            var predicate_returnOrderDetail = PredicateBuilder.True<OrderDetail>();
            if (search.ShopID > 0)
            {
                predicate = predicate.And(r => r.ShopID == search.ShopID);
                predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.ShopID == search.ShopID);
            }
            if (search.MallID > 0)
            {
                List<long> mallids = new List<long> { search.MallID };
                if (search.IsGroup)
                {
                    var malls = Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mc.Mall.Service.ContractModel.GetGroupMallRequest { MallID = search.MallID }).GetAwaiter().GetResult();
                    if (malls.Code == 1)
                    {
                        mallids = malls.Data.List.Select(o => o.MallID).ToList();
                    }
                    else
                    {
                        throw new Exception("获取集团下的商场出错");
                    }
                }
                predicate = predicate.And(r => mallids.Contains(r.MallID));
                predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => mallids.Contains(r.MallID));
            }
            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                predicate = predicate.And(r => r.OrderNo == search.OrderNo);
            }

            if (search.ReturnOrderIds != null && search.ReturnOrderIds.Count > 0)
            {
                predicate = predicate.And(r => search.ReturnOrderIds.Contains(r.ID));
            }

            #region 关键字查询
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.OrderMode == OrderMode.ReplenishOrder && r.ProductName.Contains(search.Keyword));
                //订单编号查询
                if (search.Keyword.IndexOf("smo") == 0)
                {
                    predicate = predicate.And(r => r.OrderNo == search.Keyword);
                }
                else //可能是商品名称查询
                {
                    var orderIDs = work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate_returnOrderDetail).Select(r => r.OrderID).ToList();
                    predicate = predicate.And(r => orderIDs.Contains(r.OrderID) || r.OrderNo == search.Keyword);
                }
            }
            #endregion

            #region 退款状态查询
            if (search.ReturnOrderStatus > 0)
            {
                //已完成（包含退款完成和退款驳回）
                if (search.ReturnOrderStatus == 97)
                {
                    predicate = predicate.And(r => r.ReturnOrderStatus == ReturnOrderStatus.Returned || r.ReturnOrderStatus == ReturnOrderStatus.Reject);
                }
                else if (search.ReturnOrderStatus == 6)
                { //猫管家 查询处理中的订单 传的是6审核通过(7退货中、5退货失败 、3打款中 也是在处理中的状态)
                    predicate = predicate.And(r => r.ReturnOrderStatus == ReturnOrderStatus.Approved || r.ReturnOrderStatus == ReturnOrderStatus.Delivering || r.ReturnOrderStatus == ReturnOrderStatus.ReturnFail || r.ReturnOrderStatus == ReturnOrderStatus.WaitReturn);
                }
                else
                {
                    var status = (ReturnOrderStatus)search.ReturnOrderStatus;
                    predicate = predicate.And(r => r.ReturnOrderStatus == status);
                }
            }
            #endregion

            if (search.StartTime.HasValue)
            {
                predicate = predicate.And(r => r.CreateTime >= search.StartTime.Value);
            }
            if (search.EndTime.HasValue)
            {
                var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.CreateTime <= time);
            }

            #region 退款完成时间
            if (search.ReturnedTimeStart.HasValue)
            {
                predicate = predicate.And(r => r.ReturnedTime >= search.ReturnedTimeStart.Value);
            }
            if (search.ReturnedTimeEnd.HasValue)
            {
                var time = search.ReturnedTimeEnd.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.ReturnedTime <= time);
            }
            #endregion

            #region 订单层级类别
            if (search.OrderLevel > 0)
            {
                switch (search.OrderLevel)
                {
                    case 1: //公共库商品订单
                        predicate = predicate.And(r => r.ShopID == BusinessConfig.VirtulShopID);
                        break;
                    case 2: //商场自建商品订单
                        predicate = predicate.And(r => r.ShopID != BusinessConfig.VirtulShopID);
                        break;
                }
            }
            #endregion

            return predicate;
        }
        #endregion


        #region 昂捷订单退款 此逻辑有两处

        /// <summary>
        /// 昂捷售后
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="isLastReturnOrder"></param>
        private ResponseModel RMISAfterSale(OrderUnitOfWork work, Order order, ReturnOrder returnOrder, OrderDetail orderDetail, bool isLastRefund, List<OrderDetail> returnOrderDetails, List<OrderDetail> orderDetails)
        {
            var result = new ResponseModel();
            if (order.ProductSource3TP != ProductSource3TP.RMIS && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.CreateFailed && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.None && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.UnPayed)
            {
                return result;
            }
            try
            {

                //售后退货
                if (returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct)
                {
                    return RMISReturn(order, returnOrder, returnOrderDetails);

                }
                //未发货前退款
                else
                {
                    //昂捷自提订单 如已发货 需要走售后流程
                    if (order.DeliverType == DeliverType.StorePickup && order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Send)
                    {
                        return RMISReturn(order, returnOrder, returnOrderDetails);
                    }
                    else
                    {
                        return RMISRefund(work, order, orderDetail, orderDetails, isLastRefund);
                    }
                }
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = ex.ToString();
            }

            return result;

        }

        /// <summary>
        /// 昂捷退货
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderDetails"></param>
        private ResponseModel RMISReturn(Order order, ReturnOrder returnOrder, List<OrderDetail> returnOrderDetails)
        {
            MallConfig mallConfig = mallConfigRep.GetByMallID(order.MallID);
            var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
            ResponseModel response = new ResponseModel();
            //先调用【2.7.4增加销售退单接口】
            List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID);
            var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
            var addRMISReturnOrderRes = RMIS_OrderService.GetInstance.RMIS_AddReturnSalesOrder<object>(returnOrder, order, mallConfig, orderExpand, returnOrderDetails, mallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpandList);
            if (!addRMISReturnOrderRes.IsSuccess)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "昂捷增加销售退单失败：" + addRMISReturnOrderRes.Message;
                return response;
            }

            //再调用【2.8.1商品销售单退货入库】
            var salesOrderEntryRes = RMIS_OrderService.GetInstance.RMIS_SalesOrderEntry<object>(returnOrder.MallID, returnOrder.RefundNo);
            if (!salesOrderEntryRes.IsSuccess)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "昂捷退货入库失败：" + salesOrderEntryRes.Message;
                return response;
            }
            return response;
        }

        /// <summary>
        /// 昂捷退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailOrl"></param>
        /// <param name="isLastReturnOrder"></param>
        private ResponseModel RMISRefund(OrderUnitOfWork work, Order order, OrderDetail orderDetail, List<OrderDetail> orderDetails, bool isLastRefund)
        {
            ResponseModel response = new ResponseModel();
            if (isLastRefund)
            {
                //未发货全部退款，调用【2.7.3取消销售订单】
                var returnSalesOrderRes = RMIS_OrderService.GetInstance.ReturnSalesOrder<object>(order);
                if (!returnSalesOrderRes.IsSuccess)
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "昂捷取消销售订单失败：" + returnSalesOrderRes.Message;
                    return response;
                }
            }
            else
            {
                MallConfig mallConfig = mallConfigRep.GetByMallID(order.MallID);
                var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
                //未发货部分退款，调用【2.7.2修改销售订单】
                List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.Order);
                var orderAllDetails = work.OrderDetailRep.GetList(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                   r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                var returnOrderDetailIds = work.ReturnOrderRep.GetList(x => x.OrderID == order.ID && (x.ReturnOrderStatus == ReturnOrderStatus.Approved || x.ReturnOrderStatus == ReturnOrderStatus.ReturnFail || x.ReturnOrderStatus == ReturnOrderStatus.Delivering)).Select(x => x.ReturnOrderDetailID).ToList();
                var returnOrderDetails = work.OrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderMode == OrderMode.ReplenishOrder && returnOrderDetailIds.Contains(x.ID)).ToList();
                List<OrderPromotionDetail> returnOrderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.OrderBack && returnOrderDetailIds.Contains(x.OrderDetailId));
                var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
                var updateSalesOrderRes = RMIS_OrderService.GetInstance.UpdateSalesOrder<object>(order, mallConfig, orderExpand, orderDetails, orderDetail, mallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpandList, returnOrderDetails, returnOrderPromotionDetails);
                if (!updateSalesOrderRes.IsSuccess)
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "昂捷修改销售订单失败：" + updateSalesOrderRes.Message;
                    return response;
                }
            }

            return response;
        }

        #endregion

        /// <summary>
        /// 退单成功 分销单相关处理
        /// </summary>
        /// <param name="returnOrder"></param>
        private void DrpOrderRefund(ReturnOrder returnOrder, Order order)
        {

            var task = new DrpOrderCreateTask(returnOrder.MallID, order.OrderTradeID, false);
            task.Type = 2;
            task.ReturnOrderID = returnOrder.ID;
            drpOrderCreateTaskRep.Insert(task);

        }


        /// <summary>
        /// 西瓜券退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public async Task<ResponseModel> RefundXGCoupon(Order order, OrderDetail orderDetail)
        {
            var result = new ResponseModel();
            if (order.DeliverType != DeliverType.Coupon || orderDetail.ProductPlatform != ProductPlatformEnum.XGCoupon)
            {
                return result;
            }
            //西瓜券目前仅每次购买一个数量
            var couponOrderDetail = couponOrderDetailRep.GetList(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID).FirstOrDefault();
            var thirdCode = McCouponUtil.GetThirdVCode(couponOrderDetail.VCode);
            var xGCouponDetail = xGCouponDetailRep.Get(x => x.VCode == thirdCode);
            if (xGCouponDetail == null)
            {
                result.Message = "未获取到西瓜券相关信息";
                return result;
            }
            //免费券不需要退款
            if (xGCouponDetail.IsFree)
            {
                return result;
            }
            var config = xGCouponConfigRep.Get(order.MallID);
            var res = await CouponRefundService.GetInstance.Execute(new CouponRefundRequest { }, config, thirdCode);
            if (!res.isSuccess())
            {
                result.Message = "西瓜券退款失败:" + res.message;
            }
            return result;
        }
    }
}
