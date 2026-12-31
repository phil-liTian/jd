using Mc.Mall.Enum;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.Task.Repository.MemberPromotion;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.Web.Util.Custom;

namespace ShoppingMall.Task.OrderService
{
    public class OrderService
    {

        #region GetInstance
        private static Lazy<OrderService> _instance = new Lazy<OrderService>(() => new OrderService());
        public static OrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private InventoryReturnNewRepository InventoryReturnNewRep => RepositoryContainer.Resolve<InventoryReturnNewRepository>();

        private CommonServiceRepository CommonServiceRep => RepositoryContainer.Resolve<CommonServiceRepository>();

        private BonusReturnTaskRepository BonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        private ConsumeTaskRepository ConsumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        private ShopShowConfigRepository ShopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private UserGetProductRecordRepository ugprRep => RepositoryContainer.Resolve<UserGetProductRecordRepository>();

        private static OrderPromotionDetailRepository OrderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        private static CouponRollbackTaskRepository couponRollbackTaskRep => RepositoryContainer.Resolve<CouponRollbackTaskRepository>();

        private static TradeRebateThawTaskRepository trThawTaskRep => RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        private static GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        private static GroupJoinRepository gJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();

        /// <summary>       
        /// 订单商品快照        
        /// </summary>        
        OrderProductSnapshootRepository snapshootRep => RepositoryContainer.Resolve<OrderProductSnapshootRepository>();

        UserGetProductRecordForPeriodRepository userGetPfpRep => RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>();

        /// <summary>
        /// 分销交易单
        /// </summary>
        private static DistributionTradeRepository disTradeRepo => RepositoryContainer.Resolve<DistributionTradeRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        private static DistributionOrderRepository disOrderRepo => RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        private static DistributionReleaseTaskRepository disReleaseTaskRepo => RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();

        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        /// <summary>
        /// 分销releaseTask 数据补偿任务
        /// </summary>
        private static DistributionMakeUpTaskRepository disMakeUpTaskRep { get { return RepositoryContainer.Resolve<DistributionMakeUpTaskRepository>(); } }

        /// <summary>
        /// 逾期未支付订单取消任务
        /// </summary>
        private static UnPayOrderCancelTaskRepository unPayOrderCancelTaskRep => RepositoryContainer.Resolve<UnPayOrderCancelTaskRepository>();

        private static CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private static DistributionOrderDetailRepository distributionOrderDetailRep => RepositoryContainer.Resolve<DistributionOrderDetailRepository>();

        private static OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 定制订单仓储
        /// </summary>
        private static CustomOrderRepository CustomOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        private WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();
        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();
        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();

        /// <summary>
        /// 分账任务
        /// </summary>
        DrpSubAmountTaskRepository drpSubAmountTaskRep => RepositoryContainer.Resolve<DrpSubAmountTaskRepository>();

        /// <summary>
        /// 分账支付相关信息
        /// </summary>
        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private BrokerageShareTaskRepository brokerageShareTaskRep => RepositoryContainer.Resolve<BrokerageShareTaskRepository>();
        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();
        /// <summary>
        /// 满减预算退还任务
        /// </summary>
        private MoneyOffBudgetReturnTaskRepository moneyOffBudgetReturnRep => RepositoryContainer.Resolve<MoneyOffBudgetReturnTaskRepository>();

        private PointsCashBudgetReturnTaskRepository pointsCashBudgetReturnTaskRep => RepositoryContainer.Resolve<PointsCashBudgetReturnTaskRepository>();
        private MemberBudgetReturnTaskRepository memberBudgetReturnTaskRep => RepositoryContainer.Resolve<MemberBudgetReturnTaskRepository>();


        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep
        {
            get { return RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>(); }
        }


        /// <summary>
        /// 正常和生成异常的超时订单（未支付和生成异常的订单）
        /// </summary>
        /// <returns></returns>
        public List<Order> GetNormalUnpayTimeOutOrders(int limit)
        {
            var timeout = DateTime.Now.AddMinutes(ConfigHelper.OrderTimeoutMinutes);
            var tasks = unPayOrderCancelTaskRep.GetList(x => (x.OrderTime < timeout && !x.CancelTime.HasValue) || (x.CancelTime.HasValue && x.CancelTime.Value < DateTime.Now),limit: limit, readPreference:ReadPreference.PrimaryPreferred);
            if (tasks.Count == 0)
            {
                return new List<Order>();
            }
            var _orderIds = tasks.Select(x => x.OrderId).ToList();
            //异常订单
            OrderProcessState ops_Success = OrderProcessState.Processed | OrderProcessState.UnSucces;
            //超时未支付订单
            OrderProcessState ops_UnSuccess = OrderProcessState.Processed | OrderProcessState.Succes;
            List<Order> orders = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(r => r.Status == Status.Normal &&
                                                      (r.OrderProcessState == ops_Success || r.OrderProcessState == ops_UnSuccess) &&
                                                       r.OrderStatus != OrderStatus.SystemClose &&
                                                       r.OrderStatus != OrderStatus.AuditClose &&
                                                       r.OrderPayStatus == Enum.OrderPayStatus.Unpay &&
                                                      _orderIds.Contains(r.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                                                       .ToList();
            }
            if (orders.Count == 0) return orders;

            var orderIds = orders.Select(x => x.ID).ToList();

            var delOrderIds = _orderIds.Except(orderIds).ToList();
            //删除 不需要取消的task任务
            if (delOrderIds.Count > 0)
            {
                Loger.GetInstance.LogInfo($"当前不需要取消的订单ID：{JsonConvert.SerializeObject(delOrderIds)}");
                DelUnPayOrderCancelTask(delOrderIds);
            }
            return orders;
        }

        /// <summary>
        /// 生成正常，但是五分钟内未支付的订单需要推送微信模板小心
        /// </summary>
        /// <returns></returns>
        public List<Order> GetUnpayReminderOrders()
        {
            var timeout = DateTime.Now.AddMinutes(-5);//五分钟未支付时提醒
            //超时未支付订单
            OrderProcessState ops_UnSuccess = OrderProcessState.Processed | OrderProcessState.Succes;
            List<Order> orders = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(r => r.Status == Status.Normal &&
                                                       r.OrderProcessState == ops_UnSuccess &&
                                                       r.OrderStatus != OrderStatus.SystemClose &&
                                                       r.OrderStatus != OrderStatus.AuditClose &&
                                                       r.OrderPayStatus == Enum.OrderPayStatus.Unpay &&
                                                       r.IsUnPayRemind == false &&//未提醒过
                                                       r.CreateTime <= timeout, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                                                       .Take(100).ToList();
            }
            return orders;
        }

        /// <summary>
        /// 正常的待确认收货超时订单（已发货订单）
        /// </summary>
        /// <returns></returns>
        public List<Order> GetSentTimeOutOrders()
        {
            var timeout = DateTime.Now.AddDays(ConfigHelper.OrderAutoAcceptDay);
            List<Order> orders = null;
            var startTime = timeout.AddDays(-20);
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(r => r.Status == Status.Normal &&
                                                  (r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes)) &&
                                                   r.OrderStatus == Enum.OrderStatus.Send &&
                                                   r.DeliverType == DeliverType.Logistics &&
                                                   r.LogisticsStatus == Enum.LogisticsStatus.Sent &&
                                                   r.ShipTime.HasValue && r.ShipTime >= startTime &&
                                                   r.ShipTime <= timeout, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                                                   .Take(10).ToList();
            }
            return orders;
        }

        /// <summary>
        /// 超时和异常的订单自动取消
        /// </summary>
        /// <param name="order"></param>
        public void CancelOrder(Order order)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var cancelOrder = work.OrderRep.Get(order.ID);
                if (cancelOrder != null && cancelOrder.Status == Status.Normal && cancelOrder.OrderPayStatus == Enum.OrderPayStatus.Unpay)
                {
                    //获取订单交易数据
                    OrderTrade orderTrade = work.OrderTradeRep.Get(x => x.ID == cancelOrder.OrderTradeID);

                    //订单详情集合
                    var orderDetails = work.OrderDetailRep.GetList(r => r.OrderID == cancelOrder.ID).ToList();
                    if (orderDetails == null || orderDetails.Count == 0)
                    {
                        return;
                    }

                    //订单状态变更
                    CancelStatus(work, orderTrade, cancelOrder, orderDetails);

                    //退还积分
                    BonusReturn(work, orderTrade, cancelOrder);

                    //退还库存
                    if (cancelOrder.OrderType != OrderType.Custom && cancelOrder.OrderType != OrderType.CustomCreation)
                    {
                        InventoryReturn(cancelOrder, orderDetails);
                    }
                    else
                    {
                        CustomReturnInventroy(cancelOrder, orderDetails, work);
                    }

                    //重置用户对于该商品的购买数量记录
                    ProductCommonBusiness.GetInstance.QtyLimitUpdateCountReset(orderTrade.OrderTradeNo, orderDetails);

                    //如有使用优惠券则需要回滚券
                    CouponRollback(orderTrade, orderDetails);
                }

                //团订单参团时，需要回滚剩余可参与人数
                if (order.OrderType == OrderType.Group)
                {
                    ResetGroupOrder(order.OrderNo);//重置拼团订单
                    CloseGroupJoin(order.OrderNo);//关闭拼团参与
                }
                moneyOffBudgetReturnRep.Insert(new MoneyOffBudgetReturnTask(order.MallID, order.OrderTradeNo, order.ID, 0, 2));
                pointsCashBudgetReturnTaskRep.Insert(new PointsCashBudgetReturnTask(order.MallID, 1, order.OrderTradeNo, 0, 0));
                memberBudgetReturnTaskRep.Insert(new MemberBudgetReturnTask(order.MallID, order.OrderTradeNo, order.ID, 0, 2));
            }


        }

        /// <summary>
        /// 定制单退还库存
        /// </summary>
        /// <param name="cancelOrder"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="work"></param>
        private void CustomReturnInventroy(Order cancelOrder, List<OrderDetail> orderDetailList, UnitOfWork work)
        {
            var task = new DrpReturnStockTask();
            task.OrderTradeID = cancelOrder.OrderTradeID;
            task.UID = cancelOrder.UID;
            task.ReturnType = 1;
            task.MallID = cancelOrder.MallID;
            drpReturnStockTaskRep.Insert(task);
        }

        /// <summary>
        /// 未支付订单微信模板信息提醒
        /// </summary>
        /// <param name="order"></param>
        public void UnPayOrderRemind(Order order)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var remindOrder = work.OrderRep.Get(order.ID);
                if (remindOrder != null && remindOrder.IsUnPayRemind == false && remindOrder.Status == Status.Normal && remindOrder.OrderPayStatus == Enum.OrderPayStatus.Unpay)
                {
                    #region 推送消息，失败后不再重试
                    CreateClientMessageTask(order);
                    #endregion

                    //订单状态变更
                    remindOrder.IsUnPayRemind = true;
                    work.OrderRep.UpdPayRemaind(remindOrder.ID, remindOrder.IsUnPayRemind);
                }

            }
        }
        /// <summary>
        /// 创建未支付订单提醒消息推送任务
        /// </summary>
        /// <param name="gOrder"></param>
        private void CreateClientMessageTask(Order order)
        {
            if (order == null || order.IsUnPayRemind)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new OrderUnPayRemindMessageMv { OrderID = order.ID };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.OrderUnPayRemind;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 还原订单剩余可参与人数
        /// </summary>
        /// <param name="orderNo"></param>
        public void ResetGroupOrder(string orderNo)
        {
            var gJoin = gJoinRep.Get(x => x.OrderNo == orderNo);
            if (gJoin == null)
            {
                return;
            }

            var gOrder = gOrderRep.Get(x => x.GroupOrderNo == gJoin.GroupOrderNo);
            if (gOrder == null)
            {
                return;
            }

            //新团，如果取消时，需要关闭拼团订单
            if (gOrder.GroupOrderStatus == GroupOrderStatus.Request)
            {
                CloseGroupOrder(gOrder.ID);
            }
            else
            {
                gOrderRep.OperatingRemainCount(gOrder.ID, 1, gOrder.Size);
            }
        }

        /// <summary>
        /// 关闭拼团订单
        /// </summary>
        /// <param name="gOrderID"></param>
        public void CloseGroupOrder(long gOrderID)
        {
            gOrderRep.UpdateOne(x => x.ID == gOrderID, u =>
                u.Set(x => x.GroupOrderStatus, GroupOrderStatus.SystemClose)
                .Set(x => x.RemainCount, 0));
        }

        /// <summary>
        /// 关闭拼团参与
        /// </summary>
        /// <param name="orderNo"></param>
        public void CloseGroupJoin(string orderNo)
        {
            gJoinRep.FindOneAndUpdate(x => x.OrderNo == orderNo, u =>
                     u.Set(x => x.JoinStatus, JoinStatus.Failed));
        }

        /// <summary>
        /// 订单状态变更
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="cancelOrder"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private bool CancelStatus(UnitOfWork work, OrderTrade orderTrade, Order cancelOrder, List<OrderDetail> orderDetails)
        {
            if (cancelOrder == null || cancelOrder.Status != Status.Normal || cancelOrder.OrderPayStatus != Enum.OrderPayStatus.Unpay)
            {
                return false;
            }
            if (orderTrade == null)
            {
                return false;
            }
            if (orderDetails == null || orderDetails.Count == 0)
            {
                return false;
            }

            DateTime nowTime = DateTime.Now;


            #region 异常订单
            OrderProcessState ops_UnSuccess = OrderProcessState.Processed | OrderProcessState.UnSucces;
            if (cancelOrder.OrderProcessState == ops_UnSuccess)
            {
                orderTrade.Status = Status.Deleted;
                orderTrade.UpdateTime = nowTime;
                work.OrderTradeRep.Update(orderTrade);

                cancelOrder.Status = Status.Deleted;
            }
            #endregion
            cancelOrder.OrderStatus = Enum.OrderStatus.SystemClose;
            cancelOrder.UpdateTime = DateTime.Now;
            work.OrderRep.Update(cancelOrder);
            work.Save();
            var historySerivce = new OrderHistoryService();
            //保存订单历史记录
            historySerivce.AddOneOrderHistory(cancelOrder.ID, 0, "系统", "系统自动取消", OrderOperateType.Order_Cancel);

            //取消定制订单
            CancelCustomOrder(cancelOrder);

            return true;
        }

        /// <summary>
        /// 取消定制订单
        /// </summary>
        /// <param name="cancelOrder"></param>
        private void CancelCustomOrder(Order cancelOrder)
        {
            if (!CustomHelper.IsCustomOrder(cancelOrder.OrderType))
            {
                return;
            }

            //取消订单
            CustomOrderRep.Cancel(cancelOrder.OrderTradeID);

            //只要存在售后，分销侧 展示已售后
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(cancelOrder.MallID, cancelOrder.OrderTradeID, 0, COrderStatus.SystemClose));
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="cancelOrder"></param>
        private void BonusReturn(UnitOfWork work, OrderTrade orderTrade, Order cancelOrder)
        {
            //非超时订单不用退还积分
            if (cancelOrder.OrderProcessState != (OrderProcessState.Processed | OrderProcessState.Succes))
            {
                return;
            }

            if (!cancelOrder.MemberPay)
            {
                //下单时没有用积分支付过，则此处无需退还积分
                return;
            }

            /**
             * 处理超时订单是以Order为单位，但实际退还积分时是以 OrderTrade 为单位
             * 一个 OrderTrade 可能对应多个 Order，此处防止重复退还积分，故先强制从主库中查询
             */
            var brTask = BonusReturnTaskRep.Get(x => x.IdentityID == orderTrade.OrderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (brTask != null && string.IsNullOrWhiteSpace(brTask.ID))
            {
                return;
            }

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTaskEntity = new BonusReturnTask()
            {
                Bonus = (double)orderTrade.TotalPoints,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderTrade.OrderTradeNo,
                OrderTradeNo = orderTrade.OrderTradeNo,
                MallID = cancelOrder.MallID,
                UserID = cancelOrder.UID,
                Reason = "超时订单自动退还抵扣积分"
            };
            BonusReturnTaskRep.Insert(brTaskEntity);
            #endregion

            #region 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderTrade.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.AutoRefund,
                OrderTradeID = orderTrade.ID,
                OrderTradeNo = orderTrade.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = PayType.NoSelect,
                TotalPoints = orderTrade.TotalPoints,
                Desc = brTaskEntity.Reason
            };
            work.OrderTradeDetailRep.Add(tradeDetail);
            #endregion
        }

        /// <summary>
        /// 退还库存
        /// </summary>
        /// <param name="cancelOrder"></param>
        /// <param name="orderDetails"></param>
        private void InventoryReturn(Order cancelOrder, List<OrderDetail> orderDetails)
        {
            //非本地库存的接口，如果连第三方接口的流程都没有调用成功，则不需要做还库存的操作
            if (cancelOrder.InventoryThirdType != InventoryThirdType.Mall && cancelOrder.OrderThirdPartyProcess == OrderThirdPartyProcess.NoCall)
            {
                return;
            }

            var shopCode = CommonServiceRep.GetShopCode(cancelOrder.ShopID);
            var returnInventory = new InventoryReturnNew();
            returnInventory.MallID = cancelOrder.MallID;
            returnInventory.ShopID = cancelOrder.ShopID;
            returnInventory.ShopCode = shopCode;
            returnInventory.OrderNo = cancelOrder.OrderNo;
            returnInventory.ThirdType = cancelOrder.InventoryThirdType.HasValue ? cancelOrder.InventoryThirdType.Value : InventoryThirdType.Mall;
            returnInventory.VipCode = orderDetails[0].VipCode;
            //更新库存
            foreach (var orderDetail in orderDetails)
            {
                var returnItem = new ReturnItem()
                {
                    ProductID = orderDetail.ProductID,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    ItemSkuCode = orderDetail.ProductSpecCode,
                    Price = orderDetail.Price,
                    Points = orderDetail.Points,
                    Quantity = orderDetail.Quantity,
                    OrderTime = orderDetail.CreateTime,
                };
                returnInventory.ReturnItemList.Add(returnItem);
            }
            InventoryReturnNewRep.Insert(returnInventory);
        }


        /// <summary>
        /// 已发货的订单超时后自动完成 已迁移至 orderNewService中
        /// </summary>
        /// <param name="sentOutOrder"></param>
        public void CompleteOrder(Order sentOutOrder, bool needInvoice = true)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(sentOutOrder.ID);
                if (order != null)
                {
                    var historySerivce = new OrderHistoryService();
                    historySerivce.AddOld(order.ID);
                    order.OrderStatus = OrderStatus.Accomplished;
                    order.LogisticsStatus = LogisticsStatus.Received;
                    order.UpdateTime = DateTime.Now;
                    order.ReceiptTime = DateTime.Now;
                    work.OrderRep.Update(order);
                    work.Save();
                    historySerivce.AddNew();

                    #region 消费积分添加

                    if (order.PayType != PayType.NoSelect && order.TotalPrice2 > 0 && sentOutOrder.OrderType != OrderType.CustomTastWineBoxDeposit)
                    {
                        //创建一条消费积分任务
                        var shopConfig = ShopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                        if (shopConfig.IsConsume)
                        {
                            //创建一条消费积分任务
                            ConsumeTask consumeTask = new ConsumeTask()
                            {
                                OrderID = order.ID
                            };
                            ConsumeTaskRep.Insert(consumeTask);
                        }
                    }

                    #endregion

                    #region 分佣佣金解冻任务
                    AddDisReleaseTasks(order.ID, work);
                    #endregion

                    #region 推进订单分账
                    BrokerageShareTask shareTask = generalBrokerageShareTaskRep.ProcessTask(order.ID, order.ReceiptTime.Value);
                    //如果没有分账任务时才需要去做交易分账解冻，否则就会重复解冻导致问题
                    if (shareTask == null)
                    {
                        #region 交易分账解冻
                        CreateTradeRebateThawTask(order);
                        #endregion
                    }
                    #endregion

                    if (!CustomHelper.IsCustomOrder(order.OrderType) && needInvoice)
                    {
                        ///添加开票任务
                        InvoiceService.GetInstance.AddInvoiceTask(order);
                    }

                    //定制单调整
                    CustomOrderComplete(sentOutOrder, work);

                    if (order.DeliverType == DeliverType.Logistics)
                    {
                        var model = new OrderConfirmReceiptMv(order.MallID, order.ShopID, order.UID, order.OrderNo, order.TotalPrice3, order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1);
                        ImsPickUpMessageTask task = new ImsPickUpMessageTask
                        {
                            IMSMessageType = IMSMessageType.OrderConfirmReceipt,
                            CreateTime = DateTime.Now,
                            JsonStr = JsonConvert.SerializeObject(model),
                            MallID = 0,
                            UpdateTime = DateTime.Now,
                            Status = Mc.Mall.Enum.Status.Normal
                        };

                        imsPickUpMessageTaskRep.Insert(task);
                    }
                }
                else
                {
                    throw new Exception("订单不存在");
                }
            }
        }

        /// <summary>
        /// 定制单完成
        /// </summary>
        /// <param name="sentOutOrder"></param>
        private void CustomOrderComplete(Order sentOutOrder, UnitOfWork work)
        {
            if (!CustomHelper.IsCustomOrder(sentOutOrder.OrderType)) { return; }
            CustomOrderRep.UpdateOne(x => x.OrderID == sentOutOrder.ID, x => x.Set(t => t.COrderStatus, COrderStatus.Accomplished)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "系统自动确认").Set(t => t.UpdatorID, 0));
            //SaveSubAccountTask(sentOutOrder, work); 改成拣货后即可分账
        }



        public void CouponRollback(OrderTrade orderTrade, List<OrderDetail> orderDetails)
        {
            var orderDetailIdList = orderDetails.Select(o => o.ID).ToList();
            bool isPromotion = false;
            var orderPromotionDetails = OrderPromotionDetailRep.GetList(o => orderDetailIdList.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order);
            if (orderPromotionDetails != null)
            {
                foreach (var item in orderPromotionDetails)
                {
                    if (item.PromotionItems != null && item.PromotionItems.Count > 0 && item.PromotionItems.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Count() > 0)
                    {
                        isPromotion = true;
                        break;
                    }
                }
            }
            if (isPromotion)
            {
                var m = new CouponRollbackTask();
                m.MallID = orderTrade.MallID;
                m.OrderTradNo = orderTrade.OrderTradeNo;
                m.Timce = 0;
                m.UID = orderTrade.UID;
                couponRollbackTaskRep.Insert(m);
            }
        }

        #region Private Method
        /// <summary>
        /// 创建分账交易解冻任务
        /// </summary>
        /// <param name="order"></param>
        private void CreateTradeRebateThawTask(Order order)
        {
            if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
            {
                #region 分账交易单解冻


                Order unDisposeOrders = null;
                using (UnitOfWork work = new UnitOfWork())
                {
                    unDisposeOrders = work.OrderRep.Get(x => x.ID != order.ID && x.TradeRebateNo == order.TradeRebateNo
                    && (x.ReceiptTime.HasValue == false && x.LogisticsStatus != LogisticsStatus.Received && x.IsAllRefund == false));
                }
                //找到该商户维度下 没有确认收货且没有全额退款的 订单
                if (unDisposeOrders == null)
                {
                    #region 创建一条解冻任务
                    TradeRebateThawTask thawTask = new TradeRebateThawTask()
                    {
                        TradeRebateNo = order.TradeRebateNo,
                        OrderTradeID = order.OrderTradeID,
                    };
                    ///券订单 读取商户券解冻配置
                    if (order.DeliverType == DeliverType.Coupon)
                    {
                        var orderExpand = orderExpandRep.Get(x => x.MallID == order.MallID && x.OrderID == order.ID) ?? new OrderExpand();
                        //如果是券核销时 解冻则不添加解冻任务
                        if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                        {
                            return;
                        }
                        if (orderExpand.ThawType == ThawTypeEnum.OrderComplete)
                        {

                            CouponOrderThawTaskService.GetInstance.InsertTask(order.MallID, order.ID, orderExpand);
                            return;
                        }

                        //return;
                    }
                    trThawTaskRep.Insert(thawTask);
                    #endregion
                }

                #endregion
            }
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="receiptTime"></param>
        public void AddDisReleaseTasks(long orderID, UnitOfWork work)
        {
            //获取该订单下，待发放的分销订单
            var dOrder = disOrderRepo.Get(x => x.OrderID == orderID);
            if (dOrder == null)
            {
                //放到任务中进行补偿
                AddDistributionMakeUpTask(orderID);
                return;//不存在，则说明无须解冻
            }

            var dTradeList = disTradeRepo.GetList(x => x.DOrderNo == dOrder.DOrderNo && x.DTradeStatus == Enum.DTradeStatus.UnRelease);
            if (dTradeList.Count == 0)
            {
                //放到任务中进行补偿 
                AddDistributionMakeUpTask(orderID);
                return;//不存在，则说明无须解冻
            }


            #region 查找分销订单明细 以及券明细
            var couponOrderDetails = couponOrderDetailRep.GetCanRefundOrderIds(x => x.OrderID == orderID);
            var orderDetailIds = couponOrderDetails.Select(x => x.OrderDetailID).ToList();
            var disOrderDetails = distributionOrderDetailRep.GetDTradeNos(t => t.OrderID == orderID && t.IsValid && orderDetailIds.Contains(t.OrderDetailID) && t.DOrderDetailType == DOrderDetailType.Order);
            #endregion

            foreach (var dTrade in dTradeList)
            {
                //判断订单是否为电子券以及未自动退与随意退  如果电子券订单 未开启自动退或随意退 则立马解冻分销资金
                var disOrderDetail = disOrderDetails.FirstOrDefault(x => x.DTradeNo == dTrade.DTradeNo);
                bool releaseNow = disOrderDetail != null;
                if (releaseNow)
                {
                    var couponOrderDetail = couponOrderDetails.FirstOrDefault(x => x.OrderDetailID == disOrderDetail.OrderDetailID);
                    releaseNow = couponOrderDetail != null && !couponOrderDetail.AnyRefund && !couponOrderDetail.ExpireAutoRefund;
                }
                var freeTime = releaseNow ? DateTime.Now.AddDays(-15) : DateTime.Now;
                disReleaseTaskRepo.AddTask(dTrade.ID, freeTime);
            }
        }

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="orderId"></param>
        private void AddDistributionMakeUpTask(long orderId)
        {
            var entity = new DistributionMakeUpTask();
            entity.OrderID = orderId;
            entity.IsSuccess = false;
            disMakeUpTaskRep.Insert(entity);
        }
        #endregion


        /// <summary>
        /// 删除逾期未支付取消订单任务
        /// </summary>
        public void DelUnPayOrderCancelTask(List<long> orderIds)
        {
            if (orderIds.Count > 0)
            {
                unPayOrderCancelTaskRep.DeleteMany(x => orderIds.Contains(x.OrderId));
            }
        }


        /// <summary>
        /// 订单取消
        /// </summary>
        public void CancelOrderTask(int limit)
        {
            try
            {
                Loger.GetInstance.LogInfo($"Start---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                var service = new OrderService();
                string orderNo = "";
                var timeOutOrders = service.GetNormalUnpayTimeOutOrders(limit);
                Loger.GetInstance.LogInfo($"【订单取消任务】当前需要执行取消{timeOutOrders.Count}条超时未支付订单");
                foreach (var timeOutOrder in timeOutOrders)
                {
                    try
                    {
                        orderNo = timeOutOrder.OrderNo;
                        service.CancelOrder(timeOutOrder);
                        Loger.GetInstance.LogInfo("【订单取消任务】订单OrderNo:" + timeOutOrder.OrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统关闭成功");
                        service.DelUnPayOrderCancelTask(new List<long> { timeOutOrder.ID });
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError("【订单取消任务】支付超时系统关闭失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                    }
                }
                Loger.GetInstance.LogInfo($"Stop---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }

        /// <summary>
        /// 已发货订单超时处理（默认15天）
        /// </summary>
        public void AcceptOrder()
        {
            try
            {
                Loger.GetInstance.LogInfo("Start---AcceptOrder");

                string orderNo = "";
                var SentOutOrders = GetSentTimeOutOrders();
                var day = ConfigHelper.OrderAutoAcceptDay * -1;
                foreach (var sentOutOrder in SentOutOrders)
                {
                    try
                    {
                        orderNo = sentOutOrder.OrderNo;
                        CompleteOrder(sentOutOrder);
                        Loger.GetInstance.LogInfo("订单OrderNo:" + sentOutOrder.OrderNo + ",OrderId:" + sentOutOrder.ID + "因已发货超时" + day + "天订单成功");

                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError("已发货超时" + day + "天默认订单失败,OrderNO:" + orderNo + "---" + ex.Message, ex);
                    }
                }
                Loger.GetInstance.LogInfo("Stop---AcceptOrder");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }

        /// <summary>
        /// 未支付订单提醒
        /// </summary>
        public void UnPayRemind()
        {
            try
            {
                Loger.GetInstance.LogInfo("Start---UnpayReminder");

                string orderNo = "";
                var timeOutOrders = GetUnpayReminderOrders();
                foreach (var timeOutOrder in timeOutOrders)
                {
                    try
                    {
                        orderNo = timeOutOrder.OrderNo;
                        UnPayOrderRemind(timeOutOrder);
                        Loger.GetInstance.LogInfo("订单OrderNo:" + timeOutOrder.OrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统提醒成功");
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError("支付超时系统提醒失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                    }
                }
                Loger.GetInstance.LogInfo("Stop---UnpayReminder");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex);
            }
        }
    }
}
