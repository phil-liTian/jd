using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.OrderCoupon;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class OrderNewService
    {
        #region GetInstance
        private static Lazy<OrderNewService> _instance = new Lazy<OrderNewService>(() => new OrderNewService());
        public static OrderNewService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓库
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private ShopShowConfigRepository ShopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private ConsumeTaskRepository ConsumeTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ConsumeTaskRepository>();

        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();

        /// <summary>
        /// 分销订单
        /// </summary>
        private static DistributionOrderRepository disOrderRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionOrderRepository>();

        /// <summary>
        /// 分销交易单
        /// </summary>
        private static DistributionTradeRepository disTradeRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionTradeRepository>();



        private static CouponOrderDetailRepository couponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();


        private static DistributionOrderDetailRepository distributionOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<DistributionOrderDetailRepository>();


        /// <summary>
        /// 分销交易解冻任务 仓储
        /// </summary>
        private static DistributionReleaseTaskRepository disReleaseTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<DistributionReleaseTaskRepository>();


        /// <summary>
        /// 分销releaseTask 数据补偿任务
        /// </summary>
        private static DistributionMakeUpTaskRepository disMakeUpTaskRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<DistributionMakeUpTaskRepository>(); } }


        /// <summary>
        /// 定制订单仓储
        /// </summary>
        private static CustomOrderRepository CustomOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();


        private static OrderExpandRepository orderExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderExpandRepository>();

        private static TradeRebateThawTaskRepository trThawTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        OrderSkuMappingRepository orderSkuMappingRep
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>(); }
        }

        #endregion


        /// <summary>
        /// 未支付订单提醒
        /// </summary>
        public void UnPayRemind()
        {
            var traceId = Loger.GetInstance.GetTraceId();
            try
            {
                Loger.GetInstance.LogInfo("Start---UnpayReminder", traceId);

                string orderNo = "";

                using (UnitOfWork work = new UnitOfWork())
                {
                    var timeOutOrders = GetUnpayReminderOrders(work);
                    foreach (var timeOutOrder in timeOutOrders)
                    {
                        try
                        {
                            orderNo = timeOutOrder.OrderNo;
                            UnPayOrderRemind(work, timeOutOrder);
                            Loger.GetInstance.LogInfo("订单OrderNo:" + timeOutOrder.OrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统提醒成功", traceId);
                        }
                        catch (Exception ex)
                        {
                            Loger.GetInstance.LogError("支付超时系统提醒失败,OrderNo:" + orderNo + "---" + ex.Message, ex, traceId);
                        }
                    }
                }

                Loger.GetInstance.LogInfo("Stop---UnpayReminder", traceId);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError(ex.Message, ex, traceId);
            }
        }


        /// <summary>
        /// 生成正常，但是五分钟内未支付的订单需要推送微信模板小心
        /// </summary>
        /// <returns></returns>
        public List<Order> GetUnpayReminderOrders(UnitOfWork work)
        {
            var timeout = DateTime.Now.AddMinutes(-5);//五分钟未支付时提醒
            var endTime = timeout.AddMinutes(-30);
            //超时未支付订单
            OrderProcessState ops_UnSuccess = OrderProcessState.Processed | OrderProcessState.Succes;
            List<Order> orders = null;
            orders = work.OrderRep.GetList(r => r.Status == Mallcoo.Lib.Enum.Status.Normal &&
                                                       r.OrderProcessState == ops_UnSuccess &&
                                                       r.OrderStatus != OrderStatus.SystemClose &&
                                                       r.OrderStatus != OrderStatus.AuditClose &&
                                                       r.OrderPayStatus == Enum.OrderPayStatus.Unpay &&
                                                       r.IsUnPayRemind == false &&//未提醒过
                                                       r.CreateTime <= timeout &&
                                                       r.CreateTime >= endTime, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                                                       .Take(50).ToList();
            return orders;
        }

        /// <summary>
        /// 未支付订单微信模板信息提醒
        /// </summary>
        /// <param name="order"></param>
        public void UnPayOrderRemind(UnitOfWork work, Order order)
        {
            var remindOrder = work.OrderRep.Get(order.ID);
            if (remindOrder != null && remindOrder.IsUnPayRemind == false && remindOrder.Status == Mallcoo.Lib.Enum.Status.Normal && remindOrder.OrderPayStatus == Enum.OrderPayStatus.Unpay)
            {
                #region 推送消息，失败后不再重试
                CreateClientMessageTask(order);
                #endregion

                //订单状态变更
                remindOrder.IsUnPayRemind = true;
                work.OrderRep.UpdPayRemaind(remindOrder.ID, remindOrder.IsUnPayRemind);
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
        /// 已发货的订单超时后自动完成
        /// </summary>
        /// <param name="sentOutOrder"></param>
        public void CompleteOrder(Order sentOutOrder)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                CompleteOrder(work, sentOutOrder);
            }
        }

        /// <summary>
        /// 订单完成
        /// </summary>
        /// <param name="work"></param>
        /// <param name="sentOutOrder"></param>
        /// <exception cref="Exception"></exception>
        public void CompleteOrder(UnitOfWork work, Order sentOutOrder)
        {
            var order = work.OrderRep.Get(sentOutOrder.ID);
            if (order != null)
            {
                //防止重复执行完成逻辑
                if (order.OrderStatus == OrderStatus.Accomplished && order.LogisticsStatus == LogisticsStatus.Received)
                {
                    return;
                }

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

                if (order.PayType != Mallcoo.Lib.Enum.PayType.NoSelect && order.TotalPrice2 > 0 && sentOutOrder.OrderType != OrderType.CustomTastWineBoxDeposit)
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


                #region 开普勒订单、京东VOP确认收货
                if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                {
                    var skuMappingList = orderSkuMappingRep.GetListByOrderId(order.ID);
                    var jdOrderIds = skuMappingList.Select(x => x.ThirdPartyOrderNo).Distinct().ToList();

                    foreach (var jdOrderId in jdOrderIds)
                    {
                        CPT_ConfirmDeliveryRequest confirmDeliveryRequest = new CPT_ConfirmDeliveryRequest()
                        {
                            customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTCustomerID"]),
                            clientPort = "8080",
                            channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTChannelID"]),
                            traceId = Guid.NewGuid().ToString(),
                            clientIp = "127.0.0.1",
                            appKey = ConfigurationManager.AppSettings["JDCPTApp_key"],
                            pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                            orderId = Convert.ToInt64(jdOrderId)
                        };

                        var getLogisticresponse = ConfirmDeliveryService.GetInstance.InvokeSync(confirmDeliveryRequest, order.MallID, jdOrderId, ThirdApiType.JDCPT);

                        if (getLogisticresponse.code == "0" && getLogisticresponse.result.success)
                        {
                            //1. 非自营订单才需要调此接口，自营订单调此接口会抛出4002：订单类型不正确，无需重试的错误
                            //1.1 但是我们无法区分该订单是何类型订单，可直接调此接口，接口抛错，我们不再处理
                            //订单状态：‘待用户确认收货’状态
                            //非自营订单如果未调‘确认收货API’， 无法售后。 一定时间后，JD侧会自动确认收货，此时才能售后
                        }
                    }
                }
                else if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                {
                    var skuMappingList = orderSkuMappingRep.GetListByOrderId(order.ID);
                    var jdOrderIds = skuMappingList.Select(x => x.ThirdPartyOrderNo).Distinct().ToList();

                    foreach (var jdOrderId in jdOrderIds)
                    {
                        JDVOPRpcResult<bool> getDeliveryInfoRes = JDVOPService.GetInstance.VopOrderConfirmReceiveByOrder(order.MallID, Convert.ToInt64(jdOrderId));

                        if (getDeliveryInfoRes.Success && getDeliveryInfoRes.Result != null)
                        {
                            //1. 非自营订单才需要调此接口，自营订单调此接口会抛出4002：订单类型不正确，无需重试的错误
                            //1.1 但是我们无法区分该订单是何类型订单，可直接调此接口，接口抛错，我们不再处理
                            //订单状态：‘待用户确认收货’状态
                            //非自营订单如果未调‘确认收货API’， 无法售后。 一定时间后，JD侧会自动确认收货，此时才能售后
                        }
                    }
                }
                #endregion

                if (!CustomHelper.IsCustomOrder(order.OrderType))
                {
                    ///添加开票任务
                    InvoiceService.GetInstance.AddInvoiceTask(order.MallID, order.ShopID, order.ID, order.OrderTradeID);
                }

                //定制单调整
                CustomOrderComplete(sentOutOrder, work);
            }
            else
            {
                throw new Exception("订单不存在");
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
    }
}
