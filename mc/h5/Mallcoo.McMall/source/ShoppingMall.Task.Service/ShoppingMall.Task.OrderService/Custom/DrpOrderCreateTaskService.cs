using Mc.HF.ContractModels;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Respository;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 分销订单生成任务
    /// </summary>
    public class DrpOrderCreateTaskService
    {
        #region GetInstance
        private static Lazy<DrpOrderCreateTaskService> _instance = new Lazy<DrpOrderCreateTaskService>(() => new DrpOrderCreateTaskService());
        public static DrpOrderCreateTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private DrpOrderCreateTaskRepository drpOrderCreateTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        private static AutoIncrementedRepository autoIncrementedRep => MongoDB.Repository.RepositoryContainer.Resolve<AutoIncrementedRepository>();
        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        private static DrpVaultCreateTaskRepository drpVaultCreateTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        private static OrderTradeInvoiceCommonRepository orderTradeInvoiceCommonRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();
        private static OrderReturnNotifyTaskRepository orderReturnNotifyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderReturnNotifyTaskRepository>();

        private static DrpAgentOrderTaskRepository drpAgentOrderTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();
        private static DrpOrderChannelTaskRepository drpOrderChannelTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpOrderChannelTaskRepository>();

        #endregion

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        /// <returns></returns>
        public JobResponse DrpOrderCreateJob()
        {
            var task = drpOrderCreateTaskRep.GetOne();
            if (task == null) { return new JobResponse(); }
            if (task.IsCancel)
            {
                return CancelOrder(task);
            }
            //若是退款
            if (task.Type == 2)
            {
                return CreateDrpOrderByRefund(task);
            }

            return CreateDrpOrder(task);

        }

        /// <summary>
        /// 下单数据创建
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse CreateDrpOrder(DrpOrderCreateTask task)
        {
            var result = new JobResponse();
            var items = task.Items.GroupBy(x => x.UserID).ToList();
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            var channelTasks = new List<DrpOrderChannelTask>();
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    //var order = context.Orders.FirstOrDefault(x => x.OrderTradeID == task.OrderTradeID);
                    var _orderCount = context.Orders.Count(x => x.OrderTradeID == task.OrderTradeID);
                    if (_orderCount == 0)
                    {
                        drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "订单还未生成，稍后重试");
                        return result;
                    }
                    var orderIds = task.Items.Select(x => x.OrderID).ToList();
                    var _drpShopOrder = context.DrpShopOrder.FirstOrDefault(x => orderIds.Contains(x.RefOrderID));
                    if (_drpShopOrder != null)
                    {
                        drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "重复生成");
                        return result;
                    }
                    foreach (var gp in items)
                    {
                        var first = gp.FirstOrDefault();
                        //分销单
                        var orderType = task.SelfBuy ? 4 : 3;
                        if (!string.IsNullOrWhiteSpace(task.DistributOrderNo))
                        {
                            orderType = 7;
                        }
                        DrpOrder drpOrder = new DrpOrder(task.MallID, task.OrderTradeID, first.ShareID, first.SuperiorUserID, gp.Key, first.SharerType, orderType);

                        drpOrder.Amount = gp.Sum(x => x.Amount);
                        drpOrder.Bonus = gp.Sum(x => x.Bonus);
                        drpOrder.Quantity = gp.Sum(x => x.Quantity);
                        drpOrder.OrderNbr = autoIncrementedRep.GetDrpTradeNo(task.MallID);
                        if (drpOrder.Amount == 0)
                        {
                            drpOrder.OrderStatus = DrpOrderStatus.Traw;
                        }
                        context.DrpOrder.Add(drpOrder);
                        context.SaveChanges();
                        channelTasks.Add(new DrpOrderChannelTask(drpOrder.MallID, drpOrder.ID, task.UID));

                        //分销订单变更记录
                        DrpActivity drpActivity = new DrpActivity(task.UID, drpOrder.ID, 0, (int)drpOrder.OrderStatus, task.SelfBuy ? DrpOrderActionType.SelfBuyCreated : DrpOrderActionType.DrpCreated);

                        context.DrpActivity.Add(drpActivity);
                        context.SaveChanges();

                        var details = gp.Select(t => t).ToList();
                        List<DrpShopOrder> drpShopOrderList = new List<DrpShopOrder>();
                        List<DrpOrderItem> drpOrderItemList = new List<DrpOrderItem>();
                        foreach (var it in details)
                        {
                            // 分销订单与电商订单关系表
                            if (drpShopOrderList.Count(x => x.OrderID == drpOrder.ID && x.RefOrderID == it.OrderID) == 0)
                            {
                                DrpShopOrder drpShopOrder = new DrpShopOrder(drpOrder.ID, it.OrderID, task.UID, it.OrderNo, it.OrderType, 1);
                                drpShopOrder.ProjectID = task.MallID;
                                context.DrpShopOrder.Add(drpShopOrder);
                                context.SaveChanges();
                                drpShopOrderList.Add(drpShopOrder);
                            }

                            long shopID = it.ShopID == 0 ? it.RefShopID : it.ShopID;
                            //分销单明细
                            DrpOrderItem drpOrderItem = new DrpOrderItem(task.MallID, it.SkuID, shopID, drpOrder.ID, it.OrderID, it.OrderDetailID, it.StockItemID);
                            drpOrderItem.Quantity = it.Quantity;
                            drpOrderItem.Amount = it.Amount + it.ServiceFee;
                            drpOrderItem.Price = it.Price;
                            drpOrderItem.Bonus = it.Bonus;
                            context.DrpOrderItem.Add(drpOrderItem);
                            drpOrderItemList.Add(drpOrderItem);
                            context.SaveChanges();

                            // 费用表
                            decimal totalBkge = 0;
                            //1.分销员
                            if (it.UserID > 0 && it.BkgeRate > 0)
                            {
                                //保留两位 向下取
                                decimal amount = Math.Floor(it.Amount * it.BkgeRate) / 100;
                                totalBkge += amount;
                                SaveCharge(context, it.UserID, 0, it.PayID, drpOrder.ID, drpOrderItem.ID, DrpChargeType.Brokerage, DrpFinanceType.Income, it.BkgeRate, amount);
                            }

                            //2.上级分销
                            if (it.SuperiorUserID > 0 && it.SuperiorBkgeRate > 0)
                            {
                                //保留两位 向下取
                                decimal amount = Math.Floor(it.Amount * it.SuperiorBkgeRate) / 100;
                                totalBkge += amount;
                                SaveCharge(context, it.SuperiorUserID, 0, it.SuperiorPayID, drpOrder.ID, drpOrderItem.ID, DrpChargeType.SuperiorBkge, DrpFinanceType.Income, it.SuperiorBkgeRate, amount);
                            }


                            //3.平台包装费
                            if (it.PkgSvcRate > 0)
                            {
                                //保留两位 向下取
                                decimal amount = Math.Floor(it.Amount * it.PkgSvcRate) / 100;
                                if (task.SelfBuy)
                                {
                                    amount = Math.Floor(it.Quantity * it.Price * it.PkgSvcRate) / 100;
                                }
                                totalBkge += amount;
                                SaveCharge(context, it.PlatformUserID, it.PlatformShopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.PlatformPkgFee, DrpFinanceType.Income, it.PkgSvcRate, amount);
                            }

                            //4.平台抽成
                            if (it.PkgBkgeRate > 0)
                            {
                                //保留两位 向下取
                                decimal amount = Math.Floor(it.Amount * it.PkgBkgeRate) / 100;
                                if (task.SelfBuy)
                                {
                                    amount = Math.Floor(it.Quantity * it.Price * it.PkgBkgeRate) / 100;
                                }
                                totalBkge += amount;
                                SaveCharge(context, it.PlatformUserID, it.PlatformShopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.PlatformSvcFee, DrpFinanceType.Income, it.PkgBkgeRate, amount);
                            }

                            //5.平台复购抽成
                            if (it.ReBkgeRate > 0)
                            {
                                //保留两位 向下取
                                decimal amount = Math.Floor(it.Amount * it.ReBkgeRate) / 100;
                                if (task.SelfBuy)
                                {
                                    amount = Math.Floor(it.Quantity * it.Price * it.ReBkgeRate) / 100;
                                }
                                totalBkge += amount;
                                SaveCharge(context, it.PlatformUserID, it.PlatformShopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.PlatformReBkgeFee, DrpFinanceType.Income, it.ReBkgeRate, amount);
                            }

                            //6.货款(经销商、厂商) 自用提货没有
                            if (!task.SelfBuy && it.StockItemID > 0)
                            {

                                SaveCharge(context, it.AgentID, shopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.Payment, DrpFinanceType.Income, 0, it.Amount - totalBkge);
                            }
                            //7.货款（电商商户ID）
                            if (!task.SelfBuy && it.StockItemID == 0)
                            {

                                SaveCharge(context, 0, it.RefShopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.Payment, DrpFinanceType.Income, 0, it.Amount - totalBkge);
                            }

                            //8.寄存服务费
                            SaveCharge(context, 0, it.PlatformShopID, 0, drpOrder.ID, drpOrderItem.ID, DrpChargeType.StoreServiceFee, DrpFinanceType.Income, 0, it.ServiceFee);

                        }

                    }

                    context.SaveChanges();
                    scope.Complete();
                }
            }
            if (task.CreateVaultTask)
            {
                SaveDrpVaultTask(task);
            }
            drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "生成成功");

            if (channelTasks.Count > 0)
            {
                drpOrderChannelTaskRep.InsertBatch(channelTasks);
            }
            return result;
        }

        private void SaveDrpVaultTask(DrpOrderCreateTask task)
        {
            //防止同比交易单,多个创建订单任务
            if (drpOrderCreateTaskRep.Count(x => x.OrderTradeID == task.OrderTradeID && x.Type == task.Type && x.ID != task.ID && x.ExecuteStatus == ExecuteStatusEnum.WaitExecute) > 0)
            {
                return;
            }
            var info = drpVaultCreateTaskRep.Get(x => x.TargetID == task.OrderTradeID && x.Type == 1);
            if (info == null)
            {
                var entity = new DrpVaultCreateTask(task.MallID, task.OrderTradeID, 1);
                drpVaultCreateTaskRep.Insert(entity);
            }
        }



        /// <summary>
        /// 保存charge 表
        /// </summary>
        /// <param name="context"></param>
        /// <param name="uid"></param>
        /// <param name="shopID"></param>
        /// <param name="payID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderItemID"></param>
        /// <param name="type"></param>
        /// <param name="side"></param>
        /// <param name="rate"></param>
        /// <param name="amount"></param>
        private void SaveCharge(EFContext context, long uid, long shopID, long payID, long orderID, long orderItemID, DrpChargeType type, DrpFinanceType side, decimal rate, decimal amount)
        {
            if (amount == 0)
            {
                return;
            }
            DrpCharge charge = new DrpCharge(uid, shopID, payID, orderID, orderItemID, type, side, rate, amount);
            context.DrpCharge.Add(charge);
            context.SaveChanges();
        }

        /// <summary>
        /// 退单数据调整
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse CreateDrpOrderByRefund(DrpOrderCreateTask task)
        {
            var result = new JobResponse();
            ReturnOrder returnOrder = null;
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    returnOrder = context.ReturnOrders.FirstOrDefault(x => x.ID == task.ReturnOrderID);
                    var _drpOrderReturn = context.DrpOrderReturn.FirstOrDefault(x => x.RefReturnID == returnOrder.ID);
                    if (_drpOrderReturn != null)
                    {
                        drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "重复生成");
                        return result;
                    }

                    var orderDetail = context.OrderDetails.FirstOrDefault(x => x.ID == returnOrder.OrderDetailID);
                    var returnOrderDetail = context.OrderDetails.FirstOrDefault(x => x.ID == returnOrder.ReturnOrderDetailID);
                    int backQuantity = returnOrderDetail.BackQuantity;

                    var drpOrderItems = context.DrpOrderItem.Where(x => x.RefOrderID == orderDetail.OrderID && x.RefOrderItemID == orderDetail.ID).ToList();
                    if (drpOrderItems.Count == 0)
                    {
                        //可能订单还没有生成 需要再次执行
                        drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, " 可能订单还没有生成 需要再次执行", DateTime.Now.AddSeconds(30));
                        result.Message = "未查到订单数据";
                        result.Code = -1;
                        return result;
                    }
                    var orderItemIds = drpOrderItems.Select(x => x.ID).ToList();
                    var drpCharges = context.DrpCharge.Where(x => orderItemIds.Contains(x.OrderItemID)).ToList();
                    var drpOrderItemList = drpOrderItems.Where(x => x.SkuID > 0).OrderBy(x => x.StockItemID).ToList();
                    drpOrderItemList.AddRange(drpOrderItems.Where(x => x.SkuID == 0).ToList());

                    var _orderItemIds = drpCharges.Select(x => x.OrderItemID).ToList();
                    var _drpOrderItemList = drpOrderItemList.Where(x => _orderItemIds.Contains(x.ID));
                    int tempBackQuantity = backQuantity;
                    decimal tempBackPrice = 0;
                    decimal tempBackBonus = 0;

                    decimal returnAmount = returnOrder.ReturnAmount - tempBackPrice;
                    decimal returnBonus = returnOrder.ReturnBonus - tempBackBonus;
                    var drpOrder = context.DrpOrder.FirstOrDefault(x => x.TradeID == task.OrderTradeID);
                    foreach (var item in drpOrderItemList)
                    {
                        if (item.Quantity - item.ReturnQuantity == 0) { continue; }
                        decimal _returnAmount = item.Amount - item.ReturnAmount;
                        decimal _returnBonus = item.Bonus - item.ReturnBonus;
                        if (_returnAmount > returnAmount)
                        {
                            _returnAmount = returnAmount;
                            _returnBonus = returnBonus;
                        }
                        if (tempBackQuantity == 0) { break; }
                        var drpChargeList = drpCharges.Where(x => x.OrderItemID == item.ID).ToList();
                        if (item.Quantity - item.ReturnQuantity >= tempBackQuantity)
                        {
                            DrpOrderReturn orderReturn = new DrpOrderReturn(item.OrderID, item.ID, returnOrder.ID, tempBackQuantity);
                            orderReturn.Bonus = _returnBonus;
                            context.DrpOrderReturn.Add(orderReturn);
                            context.SaveChanges();

                            SaveChargeData(drpChargeList, item, tempBackQuantity, _returnAmount, returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct, context, orderReturn, drpOrder);

                            // 更新Item 
                            bool isOk = UpdateReturnItemData(item, tempBackQuantity, _returnAmount, _returnBonus, context);
                            if (!isOk)
                            {
                                drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, " 生成数据失败");
                                result.Message = "生成数据失败";
                                result.Code = -1;
                                return result;
                            }
                            break;
                        }
                        tempBackQuantity -= (item.Quantity - item.ReturnQuantity);
                        decimal backPrice = _returnAmount;
                        decimal backBonus = _returnBonus;
                        if (tempBackQuantity > 0)
                        {

                            backPrice = Math.Floor(item.Amount * (item.Quantity - item.ReturnQuantity) * 100 / item.Quantity) / 100M;
                            backBonus = Math.Floor(item.Bonus * (item.Quantity - item.ReturnQuantity) * 100 / item.Quantity) / 100M;
                        }
                        tempBackPrice += backPrice;
                        DrpOrderReturn orderReturn1 = new DrpOrderReturn(item.OrderID, item.ID, returnOrder.ID, item.Quantity - item.ReturnQuantity);

                        context.DrpOrderReturn.Add(orderReturn1);
                        context.SaveChanges();

                        SaveChargeData(drpChargeList, item, (item.Quantity - item.ReturnQuantity), backPrice, returnOrder.ReturnOrderType == ReturnOrderType.ReturnProduct, context, orderReturn1, drpOrder);

                        //更新Item
                        bool isSave = UpdateReturnItemData(item, (item.Quantity - item.ReturnQuantity), backPrice, backBonus, context);
                        if (!isSave)
                        {
                            result.Message = "生成数据失败";
                            result.Code = -1;
                            drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, " 生成数据失败");
                            return result;
                        }
                    }

                    var order = context.Orders.FirstOrDefault(x => x.ID == returnOrder.OrderID);
                    if (order.IsAllRefund)
                    {
                        var drpShopOrder = context.DrpShopOrder.FirstOrDefault(x => x.RefOrderID == order.ID);
                        var drpOrders = context.DrpOrder.Where(x => x.ID == drpShopOrder.OrderID).ToList();
                        foreach (var item in drpOrders)
                        {
                            UpdateDrpOrderStatus(item.ID, DrpOrderStatus.AllRefund, context);
                            context.DrpActivity.Add(new DrpActivity(returnOrder.UID, item.ID, (int)item.OrderStatus, (int)DrpOrderStatus.AllRefund, item.OrderType == 3 ? DrpOrderActionType.DrpAllRefund : DrpOrderActionType.SelfBuyAllRefund));
                        }
                        context.SaveChanges();
                    }

                    scope.Complete();
                }
            }
            var info = drpVaultCreateTaskRep.Get(x => x.TargetID == returnOrder.ID && x.Type == 2);
            if (info == null)
            {
                var vaultCreateTask = new DrpVaultCreateTask(returnOrder.MallID, returnOrder.ID, 2);
                drpVaultCreateTaskRep.Insert(vaultCreateTask);
            }

            drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "生成成功");
            orderReturnNotifyTaskRep.Insert(new OrderReturnNotifyTask(task.MallID, returnOrder.OrderID, returnOrder.UID));
            return result;
        }

        private void UpdateDrpOrderStatus(long id, DrpOrderStatus orderStatus, EFContext context)
        {
            string sqlStr = "update `drp_customer_order` set order_status =@orderStatus,update_time=@updateTime where id=@id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@orderStatus",(int)orderStatus),
                new MySqlParameter("@updateTime",DateTime.Now),
           };

            context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        public bool UpdateReturnItemData(DrpOrderItem item, int backQuantity, decimal banckAmount, decimal banckBonus, EFContext context)
        {
            string sqlStr = "update `drp_customer_order_item` set return_qty =return_qty+@backQuantity,return_amt=return_amt+@banckAmount,return_bonus=return_bonus+@banckBonus,update_time=@updateTime where id=@id;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@banckAmount",banckAmount),
                new MySqlParameter("@banckBonus",banckBonus),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",item.ID)
           };
            return context.Database.ExecuteSqlCommand(sqlStr, parms) > 0;
        }

        private JobResponse CancelOrder(DrpOrderCreateTask task)
        {
            var result = new JobResponse();
            using (UnitOfWork work = new UnitOfWork())
            {
                var list = work.DrpOrderRep.GetList(x => x.MallID == task.MallID && x.TradeID == task.OrderTradeID && !x.IsDelete).ToList();
                if (list.Count == 0)
                {
                    drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "订单还未生成", DateTime.Now);
                    return result;
                }
                var orderIds = list.Select(x => x.ID).ToList();
                var orderItems = work.DrpOrderItemRep.GetList(x => x.MallID == task.MallID && orderIds.Contains(x.OrderID) && !x.IsDelete).ToList();
                var orderDetails = work.OrderDetailRep.GetList(x => x.MallID == task.MallID && x.OrderTradeID == task.OrderTradeID).ToList();
                foreach (var item in list)
                {
                    item.OrderStatus = DrpOrderStatus.Cancel;
                    work.DrpOrderRep.Update(item);
                }
                work.Save();
            }

            drpOrderCreateTaskRep.UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "订单取消成功");
            return result;
        }


        /// <summary>
        /// 保存佣金
        /// </summary>
        /// <param name="drpChargeList"></param>
        /// <param name="item"></param>
        /// <param name="backquantity"></param>
        /// <param name="backPrice"></param>
        /// <param name="isSaleAfter"></param>
        private decimal SaveChargeData(List<DrpCharge> drpChargeList, DrpOrderItem item, int backquantity, decimal backPrice
            , bool isSaleAfter, EFContext work, DrpOrderReturn orderReturn, DrpOrder drpOrder)
        {
            //是否是最后数量
            bool isLast = item.Quantity - item.ReturnQuantity == backquantity;
            //佣金
            decimal brokerage = 0;
            //平台服务费
            GetSearviceFee(drpChargeList, item, backquantity, isSaleAfter, work, orderReturn);
            // 佣金
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.Brokerage, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            //上级佣金
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.SuperiorBkge, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            //平台包装费
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.PlatformPkgFee, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            //平台抽成 
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.PlatformSvcFee, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            //平台复购抽成
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.PlatformReBkgeFee, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            //平台服务费
            brokerage += GetBrokerage(drpChargeList, item, backquantity, DrpChargeType.StoreServiceFee, backPrice, isLast, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);

            //货款
            GetPayment(drpChargeList, backPrice, brokerage, isSaleAfter, work, orderReturn, drpOrder.OrderType == 4);
            return brokerage;
        }

        private decimal GetSearviceFee(List<DrpCharge> drpChargeList, DrpOrderItem item, int backquantity, bool isSaleAfter, EFContext work, DrpOrderReturn orderReturn)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = drpChargeList.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side != DrpFinanceType.Income).ToList();

            brokerage = item.Quantity - item.ReturnQuantity == backquantity ? (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount)) : (Math.Floor(incomeDrpCharge.Amount * 100 * backquantity / item.Quantity) / 100);
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.StoreServiceFee
                , isSaleAfter ? DrpFinanceType.AfterSale : DrpFinanceType.Refund, incomeDrpCharge.Rate, brokerage);
            drpCharge.ReturnID = orderReturn?.ID ?? 0;
            work.DrpCharge.Add(drpCharge);
            work.SaveChanges();
            return brokerage;
        }

        /// <summary>
        /// 退货款计算
        /// </summary>
        /// <param name="drpChargeList"></param>
        /// <param name="payment"></param>
        /// <param name="backPrice"></param>
        /// <param name="brokerage"></param>
        /// <param name="isSaleAfter"></param>
        private void GetPayment(List<DrpCharge> drpChargeList, decimal backPrice, decimal brokerage, bool isSaleAfter, EFContext work, DrpOrderReturn orderReturn = null, bool selfBuy = false)
        {
            if (selfBuy) { return; }
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.Payment && x.Side == DrpFinanceType.Income);
            if (incomeDrpCharge == null) { return; }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
               , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.Payment
               , isSaleAfter ? DrpFinanceType.AfterSale : DrpFinanceType.Refund, incomeDrpCharge.Rate, backPrice - brokerage);
            drpCharge.ReturnID = orderReturn?.ID ?? 0;
            work.DrpCharge.Add(drpCharge);
            work.SaveChanges();
        }

        /// <summary>
        /// 退佣金计算
        /// </summary>
        /// <param name="drpChargeList"></param>
        /// <param name="brokerage"></param>
        /// <param name="backPrice"></param>
        /// <param name="isLast"></param>
        /// <returns></returns>
        private decimal GetBrokerage(List<DrpCharge> drpChargeList, DrpOrderItem item, int backquantity, DrpChargeType brokerageType, decimal backPrice, bool isLast, bool isSaleAfter, EFContext work, DrpOrderReturn orderReturn = null, bool selfBuy = false)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == brokerageType && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = drpChargeList.Where(x => x.Type == brokerageType && x.Side != DrpFinanceType.Income).ToList();
            decimal _amount = (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount));
            brokerage = isLast ? _amount : (Math.Floor(backPrice * incomeDrpCharge.Rate) / 100m);
            if (selfBuy)
            {
                brokerage = isLast ? _amount : (Math.Floor(_amount * 100 * backquantity) / (item.Quantity - item.ReturnQuantity) / 100);
            }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, brokerageType
                , isSaleAfter ? DrpFinanceType.AfterSale : DrpFinanceType.Refund, incomeDrpCharge.Rate, brokerage);
            drpCharge.ReturnID = orderReturn?.ID ?? 0;
            work.DrpCharge.Add(drpCharge);
            work.SaveChanges();
            return brokerage;
        }
    }
}
