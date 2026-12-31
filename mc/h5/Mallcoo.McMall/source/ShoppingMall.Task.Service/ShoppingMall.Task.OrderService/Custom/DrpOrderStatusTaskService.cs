using Mc.HF.ContractModels;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.ContractModel.Message.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Custom;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.OrderService.Config;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.LaXin;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 订单状态变更任务
    /// </summary>
    public class DrpOrderStatusTaskService
    {
        #region GetInstance
        private static Lazy<DrpOrderStatusTaskService> _instance = new Lazy<DrpOrderStatusTaskService>(() => new DrpOrderStatusTaskService());
        public static DrpOrderStatusTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 状态变更任务
        /// </summary>
        private static DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();
        private static OrderRebateTaskRepository orderRebateTaskRep => RepositoryContainer.Resolve<OrderRebateTaskRepository>();

        /// <summary>
        /// 定制订单仓储
        /// </summary>
        private static CustomOrderRepository CustomOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 分账任务
        /// </summary>
        private static DrpSubAmountTaskRepository drpSubAmountTaskRep => RepositoryContainer.Resolve<DrpSubAmountTaskRepository>();

        /// <summary>
        /// 分账支付相关信息
        /// </summary>
        private static DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        private static OrderTradeInvoiceCommonRepository orderTradeInvoiceCommonRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();

        private static CustomOrderDetailRepository CustomOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        private static OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        private static ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private static WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();
        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        /// <summary>
        /// 经销商优惠返点任务
        /// </summary>
        private static OrderPromotionRebateTaskRepository orderPromotionRebateTaskRep => RepositoryContainer.Resolve<OrderPromotionRebateTaskRepository>();
        private static DrpPickUpNotifyTaskRepository drpPickUpNotifyTaskRep => RepositoryContainer.Resolve<DrpPickUpNotifyTaskRepository>();

        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 员工拉新活动
        /// </summary>
        private StaffLaXinTaskRepository laXinTaskRep => RepositoryContainer.Resolve<StaffLaXinTaskRepository>();

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JobResponse DrpOrderStatusJob()
        {
            var res = new JobResponse();
            var tasks = drpOrderStatusTaskRep.GetList(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute, sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: 10);
            if (tasks.Count == 0) { return res; }
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var orders = work.OrderRep.GetList(x => x.OrderTradeID == task.OrderTradeID).ToList();
                    if (orders.Exists(x => x.OrderType == OrderType.CustomTastWineBoxDeposit || x.OrderType == OrderType.CustomTasteWine || x.OrderType == OrderType.CustomTastWineBox))
                    {

                        DalSpecOrder(work, task);
                        work.Save();
                        continue;
                    }
                    var orderIds = orders.Select(x => x.ID).ToList();
                    #region 判断同比交易单 是否全部生成分销订单
                    var drpShopOrders = work.DrpShopOrderRep.GetList(x => orderIds.Contains(x.RefOrderID)).ToList();
                    if (drpShopOrders.Count < orders.Count())
                    {
                        continue;
                    }
                    var drpOrders = work.DrpOrderRep.GetList(x => x.TradeID == task.OrderTradeID).ToList();
                    if (drpOrders.Count == 0)
                    {
                        continue;
                    }
                    #endregion

                    #region 判断Charge数据是否生成
                    var drpOrderIds = drpOrders.Where(x => x.Amount > 0).Select(x => x.ID).ToList();
                    var drpChargs = work.DrpChargeRep.GetList(x => drpOrderIds.Contains(x.OrderID));
                    if (drpOrderIds.Count > drpChargs.Select(x => x.OrderID).Distinct().Count())
                    {
                        continue;
                    }
                    #endregion
                    var useId = work.OrderTradeRep.Get(x => x.ID == task.OrderTradeID).UID;

                    switch (task.OrderStatus)
                    {
                        case COrderStatus.UnPay:
                            //UpdateDrpShopOrderStautus(work,task, 1);
                            break;
                        case COrderStatus.UnCustom:
                            UpdateDrpShopOrderStautus(work, task, 11, " drp_shop_order.order_status=1", DrpOrderStatus.Paid, DrpOrderStatus.Created);
                            if (task.OrderID > 0)
                            {
                                var drpShopOrder = drpShopOrders.FirstOrDefault(x => x.RefOrderID == task.OrderID);
                                drpOrders = drpOrders.Where(x => x.ID == drpShopOrder.OrderID).ToList();
                            }
                            foreach (var drpOrder in drpOrders)
                            {
                                SaveOrderActivity(work, useId, task, drpOrder, drpOrder.OrderType == 3 ? DrpOrderActionType.DrpCreated : DrpOrderActionType.SelfBuyCreated, DrpOrderStatus.Paid, DrpOrderStatus.Created);
                            }
                            break;
                        case COrderStatus.PickUp:
                            var order = work.OrderRep.Get(x => x.ID == task.OrderID);
                            var isRepect = AddOrderRebateTask(work, task, order);
                            if (isRepect) { break; }
                            UpdateDrpShopOrderStautus(work, task, 12, " drp_shop_order.order_status=11", 0, 0);
                            orderRebateTaskRep.Insert(new OrderRebateTask(task.MallID, task.OrderID, order.UID));
                            work.DrpShopOrderRep.UpdateRebateTime(work, task.OrderID, task.CreateTime);
                            SaveSubAccountTask(work, task, order);
                            UpdateOrderStatus(work, order, OrderStatus.Accepted);
                            if (task.OrderID > 0)
                            {
                                var drpShopOrder = drpShopOrders.FirstOrDefault(x => x.RefOrderID == task.OrderID);
                                drpOrders = drpOrders.Where(x => x.ID == drpShopOrder.OrderID).ToList();
                            }
                            foreach (var drpOrder in drpOrders)
                            {
                                UpdateDrpOrderInvoice(work, task.OrderID, drpOrder.TradeID, order);
                            }
                            SavePickUpNotify(order);
                            AddIMSTask(work, order);
                            AddConsumeTask(order);
                            break;
                        case COrderStatus.Customing:
                        case COrderStatus.UnSend:
                            UpdateDrpShopOrderStautus(work, task, 2, " drp_shop_order.order_status=12", 0, 0);
                            break;
                        case COrderStatus.UnDeposit:
                            UpdateDrpShopOrderStautus(work, task, 2, " drp_shop_order.order_status=12", DrpOrderStatus.Paid, DrpOrderStatus.Created);
                            break;
                        case COrderStatus.Refunding:
                            break;
                        case COrderStatus.Refunded:
                            UpdateDrpShopOrderStautus(work, task, 5, "  drp_shop_order.order_status!=1 and   drp_shop_order.order_status!=6", 0, 0);
                            break;
                        case COrderStatus.Send:
                            UpdateDrpShopOrderStautus(work, task, 3, "  drp_shop_order.order_status=2 or  drp_shop_order.order_status=12", 0, 0);
                            break;
                        case COrderStatus.Deposit:
                            UpdateDrpShopOrderStautus(work, task, 2, " drp_shop_order.order_status=12", 0, 0);
                            //更新酒窖单 寄存时间
                            UpdateWineCellar(task);
                            break;
                        case COrderStatus.Gifted:
                            UpdateDrpShopOrderStautus(work, task, 2, " drp_shop_order.order_status=12", 0, 0);
                            break;
                        case COrderStatus.Accomplished:
                            UpdateDrpShopOrderStautus(work, task, 4, "1=1", 0, 0);
                            break;
                        case COrderStatus.SaleAftering:
                        case COrderStatus.SaleAftered:
                            UpdateDrpShopOrderStautus(work, task, 5, "  drp_shop_order.order_status!=1 and   drp_shop_order.order_status!=6", 0, 0);
                            break;
                        case COrderStatus.UserClose:
                        case COrderStatus.SystemClose:
                            UpdateDrpShopOrderStautus(work, task, 6, " drp_shop_order.order_status=1", DrpOrderStatus.Cancel, DrpOrderStatus.Created);
                            var customOrder = CustomOrderRep.Get(x => x.OrderTradeID == task.OrderTradeID);
                            foreach (var drpOrder in drpOrders)
                            {
                                SaveOrderActivity(work, useId, task, drpOrder, customOrder.OrderType == CustomOrderType.Normal ? DrpOrderActionType.DrpCreated : DrpOrderActionType.SelfBuyCreated, DrpOrderStatus.Cancel, DrpOrderStatus.Created);
                            }
                            work.Save();
                            break;
                        default:
                            break;
                    }
                    drpOrderStatusTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now)
                         .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteSuccess).Inc(t => t.ExecuteCount, 1));
                }

            }
            return res;
        }

        /// <summary>
        /// 品鉴相关订单处理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="task"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void DalSpecOrder(UnitOfWork work, DrpOrderStatusTask task)
        {
            switch (task.OrderStatus)
            {
                case COrderStatus.None:
                case COrderStatus.UnPay:
                case COrderStatus.UnCustom:
                case COrderStatus.PickUp:
                    break;
                case COrderStatus.Customing:
                    break;
                case COrderStatus.UnSend:
                    var order = work.OrderRep.Get(x => x.ID == task.OrderID);
                    UpdateOrderStatus(work, order, OrderStatus.Accepted);
                    AddConsumeTask(order);
                    AddInvoiceTask(order);
                    break;
                case COrderStatus.UnDeposit:
                case COrderStatus.Refunding:
                    break;
                case COrderStatus.Refunded:
                    break;
                case COrderStatus.Send:
                    break;
                case COrderStatus.Deposit:
                    break;
                case COrderStatus.Gifted:
                    break;
                case COrderStatus.Accomplished:
                    break;
                case COrderStatus.SaleAftering:
                    break;
                case COrderStatus.SaleAftered:
                    break;
                case COrderStatus.UserClose:
                    break;
                case COrderStatus.SystemClose:
                    break;
                default:
                    break;
            }
            drpOrderStatusTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now)
                       .Set(t => t.ExecuteStatus, ExecuteStatusEnum.ExecuteSuccess).Inc(t => t.ExecuteCount, 1).Set(t => t.Msg, $"品鉴订单特殊处理"));

        }

        private void AddInvoiceTask(Order order)
        {
            if (order.OrderType != OrderType.CustomTastWineBox) { return; }
            InvoiceService.GetInstance.AddInvoiceTask(order.MallID, order.ShopID, order.ID, order.OrderTradeID, DateTime.Now);
        }

        /// <summary>
        /// 添加消费积分任务
        /// </summary>
        /// <param name="order"></param>
        private void AddConsumeTask(Order order)
        {
            if (order.PayType != Mallcoo.Lib.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
            {
                //创建一条消费积分任务
                var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                if (shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };
                    consumeTaskRep.Insert(consumeTask);
                }
            }
        }

        private void SavePickUpNotify(Order order)
        {
            laXinTaskRep.Insert(new StaffLaXinTask(order.MallID, order.UID, order.ID));
            drpPickUpNotifyTaskRep.Insert(new DrpPickUpNotifyTask(order.MallID, order.ID, order.UID));
        }


        /// <summary>
        /// 拣货成功后订单变成已受理
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="orderStatus"></param>
        private void UpdateOrderStatus(UnitOfWork work, Order order, OrderStatus orderStatus)
        {
            work.OrderRep.OrderAccept(order, orderStatus);
        }

        /// <summary>
        /// 添加IMS消息推送记录
        /// </summary>
        /// <param name="cOrder"></param>
        private void AddIMSTask(UnitOfWork work, Order order)
        {
            var invite = inviteRecordRep.Get(x => x.InviteeUID == order.UID) ?? new Entity.Other.InviteRecord();
            //没有邀请记录 不做处理
            var customOrderDetails = CustomOrderDetailRep.GetList(x => x.OrderID == order.ID);
            var task = new ImsPickUpMessageTask();
            var model = new OrderAcceptMv();
            model.MallID = order.MallID;
            model.ShopID = order.ShopID;
            model.OrderNo = order.OrderNo;
            model.OrderID = order.ID;
            model.AcceptTime = DateTime.Now;
            model.InviterID = invite.UID;
            model.UserID = order.UID;
            model.NickName = order.UserName;
            model.OrderAmount = Convert.ToDouble(order.TotalPrice2);
            model.ShopName = ShowShopListService.GetInstance.GetShopShowConfigByShopID(model.MallID, model.ShopID)?.ShopName ?? "";
            var count = CustomOrderRep.Count(x => x.OrderID != order.ID && x.UID == order.UID && x.MallID == order.MallID
            && x.COrderStatus != COrderStatus.SystemClose && x.COrderStatus != COrderStatus.UnPay
            && x.COrderStatus != COrderStatus.UserClose);
            model.InviterType = 0;
            if (invite.ID>0)
            {
                model.InviterType = (int)(work.DrpUserRep.Get(x => x.UID == model.InviterID)?.Type ?? DrpUserType.General);
            }
            model.FirstOrder = count == 0 ? 1 : 0;
            task.MallID = order.MallID;
            task.IMSMessageType = IMSMessageType.OrderAccept;

            task.JsonStr = JsonConvert.SerializeObject(model);

            imsPickUpMessageTaskRep.Insert(task);
            if (invite.ID > 0)
            {
                invite.TotalAmount = Convert.ToDouble(Convert.ToDecimal(invite.TotalAmount) + order.TotalPrice2);
                inviteRecordRep.UpdateOne(x => x.ID == invite.ID, x => x.Set(t => t.TotalAmount, invite.TotalAmount).Inc(t => t.OrderNum, 1)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, 0).Set(t => t.Updator, "系统任务"));
            }
        }

        private void UpdateWineCellar(DrpOrderStatusTask task)
        {
            var customOrder = CustomOrderRep.Get(x => x.OrderID == task.OrderID);
            if (customOrder == null) { return; }
            var orderDeposits = orderDepositRep.GetList(x => x.COrderID == customOrder.ID);
            var wineCellars = wineCellarRep.GetList(x => x.COrderID == customOrder.ID && x.CellarStatus != CellarStatus.Invalid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var nowTime = task.CreateTime;
            foreach (var item in wineCellars)
            {
                var orderDeposit = orderDeposits.FirstOrDefault(x => x.COrderID == item.COrderID && item.COrderDetailID == x.COrderDetailID);
                var startTime = nowTime;
                var expireTime = nowTime.AddMonths(GetDepositTime(orderDeposit));
                var lastPayTime = GetTime(expireTime, -orderDeposit.RenewTime, orderDeposit.RenewType);
                var recycleTime = GetTime(expireTime, orderDeposit.RecycleTime, orderDeposit.RecycleType);
                var startChargeTime = GetTime(expireTime, orderDeposit.BillTime, orderDeposit.BillType);
                wineCellarRep.UpdateOne(x => x.ID == item.ID && !x.StartTime.HasValue, x => x.Set(t => t.StartTime, startTime)
                 .Set(t => t.ExpireTime, expireTime).Set(t => t.LastPayTime, lastPayTime).Set(t => t.RecycleTime, recycleTime)
                 .Set(t => t.StartChargeTime, startChargeTime));

                //酒窖单过期提醒任务
                CellarNotifyTaskService.GetInstance.SaveCellarExpireTask(item.MallID, item.ID, expireTime);
            }

            //添加订阅事件推送
            SaveClientMessage(task, customOrder, orderDeposits);
        }


        /// <summary>
        /// 获取储存时长 按照1年12个月来算
        /// </summary>
        /// <param name="orderDeposit"></param>
        /// <returns></returns>
        private int GetDepositTime(OrderDeposit orderDeposit)
        {
            if (orderDeposit.FreeDuration > 0)
            {
                return (int)orderDeposit.FreeDuration;
            }
            return 12;
        }

        /// <summary>
        /// 根据类型获取时间
        /// </summary>
        /// <param name="now"></param>
        /// <param name="time"></param>
        /// <param name="recycleType"></param>
        /// <returns></returns>
        private DateTime GetTime(DateTime now, int time, DateTimePeriodType recycleType)
        {
            switch (recycleType)
            {
                case DateTimePeriodType.Day:
                    return now.AddDays(time);
                case DateTimePeriodType.Week:
                    return now.AddDays(time * 7);
                case DateTimePeriodType.Mouth:
                    return now.AddMonths(time);
                case DateTimePeriodType.YEAR:
                    return now.AddYears(time);
                default:
                    return default(DateTime);
            }

        }

        /// <summary>
        /// 保存订阅消息
        /// </summary>
        /// <param name="task"></param>
        private void SaveClientMessage(DrpOrderStatusTask task, CustomOrder customOrder, List<OrderDeposit> orderDeposits)
        {

            if (customOrder == null) { return; }
            var customOrderDetails = CustomOrderDetailRep.GetList(x => x.OrderID == task.OrderID);
            var orderDeposit = orderDeposits.FirstOrDefault(x => x.COrderID == customOrder.ID && customOrderDetails.FirstOrDefault().ID == x.COrderDetailID);
            var message = new ClientMessageTask();

            var json = new DepositSuccessMessageMv
            {
                OrderNo = customOrder.OrderNo,
                OrderID = task.OrderID,
                DepositDate = task.CreateTime,
                DepositName = orderDeposit?.Name ?? "",
                MallID = task.MallID,
                ProductName = string.Join(",", customOrderDetails.Select(x => x.ProductName).Distinct().ToList()),
                UID = customOrder.UID,
            };
            message.ClientMessageType = Enum.ClientMessageType.DepositSuccess;
            message.MallID = customOrder.MallID;
            message.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(message);
        }

        /// <summary>
        /// 拣货后更新 分销订单的开发票状态
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderID"></param>
        /// <param name="tradeID"></param>
        private void UpdateDrpOrderInvoice(UnitOfWork work, long orderID, long tradeID, Order order)
        {
            var orderTradeInvoice = orderTradeInvoiceCommonRep.GetOrderInvoice(tradeID, orderID);
            if (orderTradeInvoice == null || orderTradeInvoice.ID <= 0) { return; }
            var drpShopOrderList = work.DrpShopOrderRep.GetList(x => x.RefOrderID == orderID).ToList();
            var drpOrderItemList = work.DrpOrderItemRep.GetList(x => x.RefOrderID == orderID).ToList();
            foreach (var item in drpShopOrderList)
            {
                var orderItem = drpOrderItemList.FirstOrDefault(x => x.StockItemID > 0);
                if (orderItem == null) { continue; }
                item.InvoiceStatus = 1;
                item.InvoiceShopID = orderItem.ShopID;
                work.DrpShopOrderRep.UpdateInvoice(work, orderID, item.InvoiceStatus, item.InvoiceShopID);
            }
            //var order = work.OrderRep.Get(x => x.ID == orderID);
            //定制单 拣货后 就可以开发票
            InvoiceService.GetInstance.AddInvoiceTask(order.MallID, order.ShopID, orderID, order.OrderTradeID, DateTime.Now);
        }

        private bool AddOrderRebateTask(UnitOfWork work, DrpOrderStatusTask task, Order order)
        {

            var info = orderPromotionRebateTaskRep.Get(x => x.OrderID == task.OrderID, readPreference: ReadPreference.PrimaryPreferred);
            try
            {

                orderPromotionRebateTaskRep.Insert(new OrderPromotionRebateTask(task.MallID, order.OrderTradeID, task.OrderID));
            }
            catch (Exception ex)
            {

            }
            return info != null;
        }

        private void SaveOrderActivity(UnitOfWork work, long useId, DrpOrderStatusTask task, DrpOrder drpOrder, DrpOrderActionType drpOrderActionType, DrpOrderStatus toStatus, DrpOrderStatus onStatus)
        {
            try
            {
                if (task.OrderID > 0)
                {
                    if (work.DrpActivityRep.Count(x => x.RefID == drpOrder.ID && x.ActionID == drpOrderActionType) > 0)
                    {
                        return;
                    }
                    work.DrpActivityRep.Insert(new DrpActivity(useId, drpOrder.ID, (int)onStatus, (int)toStatus, drpOrderActionType));
                    return;
                }
                var drpOrders = work.DrpOrderRep.GetList(x => x.TradeID == task.OrderTradeID).ToList();
                foreach (var item in drpOrders)
                {
                    if (work.DrpActivityRep.Count(x => x.RefID == item.ID && x.ActionID == drpOrderActionType) > 0)
                    {
                        return;
                    }
                    work.DrpActivityRep.Insert(new DrpActivity(useId, item.ID, (int)onStatus, (int)toStatus, drpOrderActionType));
                    return;
                }
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 分账任务
        /// </summary>
        /// <param name="customOrder"></param>
        public void SaveSubAccountTask(UnitOfWork work, DrpOrderStatusTask task, Order order)
        {
            var customOrder = CustomOrderRep.Get(x => x.OrderID == order.ID && x.MallID == order.MallID);

            var orderItems = work.DrpOrderItemRep.GetList(x => x.RefOrderID == order.ID).ToList();
            var orderItemIds = orderItems.Select(x => x.ID).ToList();
            var drpCharges = work.DrpChargeRep.GetList(x => orderItemIds.Contains(x.OrderItemID) && x.Side == DrpFinanceType.Income).ToList();
            var drpSubAccoumt = drpSubAccountRep.Get(x => x.OrderTradeID == customOrder.OrderTradeID);
            foreach (var item in orderItems)
            {
                var paymentCharge = drpCharges.FirstOrDefault(x => x.Type == DrpChargeType.Payment && x.OrderItemID == item.ID);
                if (paymentCharge == null) { continue; }
                drpSubAmountTaskRep.Insert(new DrpSubAccountTask(customOrder.MallID, customOrder.OrderTradeID
                    , drpSubAccoumt.TradeRebateNo
                    , item.OrderID, item.ID
                    , paymentCharge.ShopID
                    , customOrder.OrderType == CustomOrderType.SelfBuy));
            }
        }

        private void UpdateDrpShopOrderStautus(UnitOfWork work, DrpOrderStatusTask task, int status
            , string condition1,
            DrpOrderStatus drpOrderStatus, DrpOrderStatus condition2)
        {
            if (task.OrderID > 0)
            {
                work.DrpShopOrderRep.UpdateStatus(work, task.OrderID, status, condition1);
                if (drpOrderStatus != 0)
                {

                    work.DrpOrderRep.UpdateStatus(work, task.OrderID, drpOrderStatus, condition2);
                }

            }
            else
            {

                work.DrpShopOrderRep.UpdateManyStatus(work, task.OrderTradeID, task.MallID, status, condition1);
                if (drpOrderStatus != 0)
                {
                    work.DrpOrderRep.UpdateManyStatus(work, task.OrderTradeID, task.MallID, drpOrderStatus, condition2);

                }
            }
        }
    }
}
