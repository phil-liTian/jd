using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Model.Custom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.Curve;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.Task.Repository.Task;
using ShoppingMall.Web.Util;
using System.Data.Entity;
using System.Transactions;
using TransactionOptions = System.Transactions.TransactionOptions;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 批量下单生成定制单任务
    /// </summary>
    public class CreateCustomOrderTaskService
    {
        #region GetInstance
        private static Lazy<CreateCustomOrderTaskService> _instance = new Lazy<CreateCustomOrderTaskService>(() => new CreateCustomOrderTaskService());
        public static CreateCustomOrderTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        #region 仓储

        private CreateCustomOrderTaskRepository createCustomOrderTaskRep => RepositoryContainer.Resolve<CreateCustomOrderTaskRepository>();

        private BCImportDetailRepository bcImportDetailRep => RepositoryContainer.Resolve<BCImportDetailRepository>();
        private BCOrderPromotionDetailRepository bCOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();

        private _AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<_AutoIncrementedRepository>();

        private OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();


        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 状态变更任务
        /// </summary>
        private DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();



        /// <summary>
        /// 定制单 明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        private ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();


        /// <summary>
        /// 定制明细
        /// </summary>
        private OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 定制商品配置
        /// </summary>
        private CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();


        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>
        private CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        private BatchCustomDrpRepository batchCustomDrpRep => RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        private DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        private DrpAgentOrderTaskRepository drpAgentOrderTaskRep => RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();


        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        private DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        /// <summary>
        /// 定制活动数据添加任务
        /// </summary>
        private CustomStatisticsTaskRepository customStatisticsTaskRep => RepositoryContainer.Resolve<CustomStatisticsTaskRepository>();

        /// <summary>
        /// 订单相关事件任务
        /// </summary>
        private OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        private OrderTradeInvoiceCommonRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        private OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();
        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        private DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();
        private BCConsumeTaskRepository bCConsumeTaskRep => RepositoryContainer.Resolve<BCConsumeTaskRepository>();
        private DrpInvoiceCreateTaskRepository drpInvoiceCreateTaskRep => RepositoryContainer.Resolve<DrpInvoiceCreateTaskRepository>();

        private BCOrderInvoiceTaskRepository bCOrderInvoiceTaskRep => RepositoryContainer.Resolve<BCOrderInvoiceTaskRepository>();

        private CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 订单生成事件
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();
        private CustomOrderSourceTaskRepository customOrderSourceTaskRep => RepositoryContainer.Resolve<CustomOrderSourceTaskRepository>();

        #endregion

        public JobResponse Job()
        {
            var result = new JobResponse();
            var task = createCustomOrderTaskRep.GetTask();
            if (task == null)
            {
                result.Message = "暂无可执行任务";
                return result;
            }
            var list = bcImportDetailRep.GetList(x => x.MallID == task.MallID && x.Status == Status.Normal && x.BCOrderID == task.BCOrderID && x.ImportStatus == Enum.BatchCustom.BCImportStatus.Generating, readPreference: ReadPreference.PrimaryPreferred);
            if (list.Count == 0)
            {
                result.Code = -1;
                result.Message = "当前不存在可执行的导入明细，请检查";
                createCustomOrderTaskRep.UpdTask(task.ID, ExecuteStatusEnum.ExecuteFail, "当前不存在可执行的导入明细");
                return result;
            }
            var orderDetailIDs = list.Select(x => x.BCOrderDetailID).Distinct().ToList();
            var orderPromotions = bCOrderPromotionDetailRep.GetList(x => orderDetailIDs.Contains(x.OrderDetailId));
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            var bcImportDetailList = bcImportDetailRep.GetList(x => x.MallID == task.MallID && x.Status == Status.Normal && x.BCOrderID == task.BCOrderID, readPreference: ReadPreference.PrimaryPreferred, sortExp: x => x.ID, sortType: SortType.Descending);
            string createBatchNo = bcImportDetailList.Where(x => !string.IsNullOrWhiteSpace(x.CreateBatchNo))?.OrderByDescending(x => x.ID)?.FirstOrDefault()?.CreateBatchNo ?? "0";
            int.TryParse(createBatchNo, out int createBatchNbr);
            createBatchNbr = createBatchNbr == 0 ? 1 : (createBatchNbr + 1);
            createBatchNo = createBatchNbr.ToString("D3");
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    var bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.MallID == task.MallID && x.ID == task.BCOrderID);
                    if (bcOrder == null)
                    {
                        result.Message = "参数错误，未查询到指定订单";
                        createCustomOrderTaskRep.UpdTask(task.ID, ExecuteStatusEnum.ExecuteFail, "参数错误，未查询到指定订单");
                        return result;
                    }
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == bcOrder.OrderTradeID);
                    var bcOrderDetails = context.BatchCustomOrderDetail.Where(x => x.MallID == task.MallID && x.BCOrderID == bcOrder.ID && orderDetailIDs.Contains(x.ID)).ToList();
                    var importDetailIds = list.Select(x => x.ID).ToList();
                    try
                    {
                        CreateCustomOrder(context, orderTrade, bcOrder, bcOrderDetails, orderPromotions, list);
                        UpdateBCOrderStatus(context, bcOrder);
                        context.SaveChanges();
                        scope.Complete();
                        bcImportDetailRep.UpdateMany(x => importDetailIds.Contains(x.ID), x => x.Set(t => t.ImportStatus, Enum.BatchCustom.BCImportStatus.Generated)
                        .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.CreateBatchNo, createBatchNo));
                        createCustomOrderTaskRep.UpdTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "执行成功");
                        SaveTask(bcOrder);
                        //订单生成任务，保存订单优惠类型
                        SaveOrderCreateTask(orderTrade.MallID, orderTrade.ID);
                    }
                    catch (Exception ex)
                    {
                        createCustomOrderTaskRep.UpdTask(task.ID, ExecuteStatusEnum.WaitExecute, ex.ToString());
                        result.Code = -1;
                        result.Message = ex.ToString();
                    }

                    return result;
                }
            }

        }

        /// <summary>
        /// 订单生成事件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderTradeId"></param>
        private void SaveOrderCreateTask(long mallId, long orderTradeId)
        {
            orderCreateEventTaskRep.Insert(new OrderCreateEventTask(mallId, orderTradeId));
        }

        /// <summary>
        /// 添加相关任务
        /// </summary>
        /// <param name="bcOrder"></param>
        private void SaveTask(BatchCustomOrder bcOrder)
        {
            try
            {
                //添加唯一索引
                bCConsumeTaskRep.Insert(new BatchCustomConsumeTask(bcOrder.MallID, bcOrder.ID));
            }
            catch (Exception ex)
            {

            }
            try
            {
                var invoiceTask = drpInvoiceCreateTaskRep.Get(x => x.OrderID == bcOrder.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (invoiceTask == null)
                {
                    //添加唯一索引
                    drpInvoiceCreateTaskRep.Insert(new DrpInvoiceCreateTask(bcOrder.MallID, bcOrder.ID));
                }
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 更新定制单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcOrder"></param>
        private void UpdateBCOrderStatus(EFContext context, BatchCustomOrder bcOrder)
        {
            int count = context.BatchCustomOrderDetail.Count(x => x.BCOrderID == bcOrder.ID && x.RemainQuantity > 0);
            BCOrderStatus bCOrderStatus = BCOrderStatus.Completed;
            if (count > 0)
            {
                bCOrderStatus = BCOrderStatus.PartCompleted;
            }

            string sql = "  update `batch_custom_order` set " +
                   "bc_order_status = @bc_order_status," +
                   "update_time = @updateTime " +
                   "where id = @id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",bcOrder.ID),
                new MySqlParameter("@bc_order_status",(int)bCOrderStatus),
                new MySqlParameter("@updateTime",DateTime.Now),
           };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 生成定制单
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcOrder"></param>
        /// <param name="bcOrderDetails"></param>
        /// <param name="orderPromotions"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        private void CreateCustomOrder(EFContext context, OrderTrade batchOrderTrade, BatchCustomOrder bcOrder, List<BatchCustomOrderDetail> bcOrderDetails
            , List<BCOrderPromotionDetail> orderPromotions, List<BatchCustomImportDetail> list)
        {
            var importDetailOrderGp = list.GroupBy(x => new
            {
                Province = x.Province,
                City = x.City,
                District = x.District,
                ReceiveAddress = x.ReceiveAddress,
                Receiver = x.Receiver,
                ReceiverPhone = x.ReceiverPhone
            }).ToDictionary(x => new GroupAddressModel
            {
                Province = x.Key.Province,
                City = x.Key.City,
                District = x.Key.District,
                ReceiveAddress = x.Key.ReceiveAddress,
                Receiver = x.Key.Receiver,
                ReceiverPhone = x.Key.ReceiverPhone
            }, x => x.Select(t => t).ToList());


            var orderList = new List<Order>();
            var orderDetails = new List<OrderDetail>();
            OrderTrade orderTrade = GetOrderTrade(context, bcOrder, batchOrderTrade);
            List<OrderPromotionDetail> orderPromotionDetailList = new List<OrderPromotionDetail>();
            //OrderDetail与BatchCustomImportDetail 对应关系
            Dictionary<long, long> dict = new Dictionary<long, long>();
            foreach (var item in importDetailOrderGp)
            {
                Order order = GetOrderEntity(context, item, bcOrder, orderTrade);
                orderList.Add(order);
                var tuple = GetOrderDetails(context, item, bcOrder, bcOrderDetails, orderPromotions, order, dict);
                orderPromotionDetailList.AddRange(tuple.Item1);
                orderDetails.AddRange(tuple.Item2);
            }

            //更新定制单优惠明细
            if (orderPromotionDetailList.Count > 0)
            {
                foreach (var item in orderPromotions)
                {
                    bCOrderPromotionDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.PromotionItems, item.PromotionItems));
                }
                orderPromotionDetailRep.InsertBatch(orderPromotionDetailList);
            }
            //创建定制单相关
            CreateCustomOrder(bcOrder, orderList, orderDetails, list, dict, orderTrade, batchOrderTrade);

            //添加支付成功事件
            orderEventTaskRep.AddTask(orderTrade.MallID, orderTrade.ID, OrderEventType.Paid);

            SaveOrderTradeExpand(batchOrderTrade, orderTrade);

            SaveInvoceTask(batchOrderTrade, bcOrder);
            //保存发票信息 批量下单由批量下单发开发票
            //SaveInvoice(batchOrderTrade, orderTrade, orderList);
        }

        private void SaveInvoceTask(OrderTrade batchOrderTrade, BatchCustomOrder bcOrder)
        {
            //唯一索引
            bCOrderInvoiceTaskRep.SaveTask(new BCOrderInvoiceTask(bcOrder.MallID, bcOrder.ShopID, batchOrderTrade.ID));
        }

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        /// <param name="batchOrderTrade"></param>
        /// <param name="orderTrade"></param>
        private void SaveOrderTradeExpand(OrderTrade batchOrderTrade, OrderTrade orderTrade)
        {
            var orderTradeExpand = orderTradeExpandRep.Get(x => x.OrderTradeID == batchOrderTrade.ID);
            if (orderTradeExpand != null) { return; }
            orderTradeExpandRep.Insert(new OrderTradeExpand(orderTrade.MallID, orderTrade.ID, orderTradeExpand.ProductMoney, orderTradeExpand.ProductBonus));
        }

        /// <summary>
        /// 添加发票信息
        /// </summary>
        /// <param name="batchOrderTrade"></param>
        /// <param name="orderTrade"></param>
        private void SaveInvoice(OrderTrade batchOrderTrade, OrderTrade orderTrade, List<Order> orderList)
        {
            var invoice = invoiceRep.Get(x => x.OrderTradeID == batchOrderTrade.ID);
            if (invoice == null) { return; }
            invoice.ID = 0;
            invoice.OrderTradeID = orderTrade.ID;
            invoice.CreateTime = DateTime.Now;
            invoice.UpdateTime = DateTime.Now;
            invoice.Updator = "task任务";
            invoice.UpdatorID = 0;
            invoiceRep.Insert(invoice);
            foreach (var item in orderList)
            {
                orderExpandRep.UpdateInvoice(item.MallID, item.ShopID, item.ID, InvoiceStatusEnum.Apply);
            }
        }

        /// <summary>
        /// 生成定制单
        /// </summary>
        /// <param name="bcOrder"></param>
        /// <param name="orderList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="list"></param>
        /// <param name="dict"></param>
        private void CreateCustomOrder(BatchCustomOrder bcOrder, List<Order> orderList, List<OrderDetail> orderDetailList, List<BatchCustomImportDetail> list, Dictionary<long, long> dict
            , OrderTrade orderTrade, OrderTrade batchOrderTrade)
        {
            var actId = list.FirstOrDefault().ActID;
            List<CustomConfig> customConfigs = customConfigRep.GetConfigs(x => x.Status == Status.Normal && x.MallID == bcOrder.MallID);
            var batchCustomDrp = batchCustomDrpRep.Get(x => x.OrderTradeID == bcOrder.OrderTradeID);
            var act = customActivityRep.Get(x => x.ID == actId);
            List<DrpOrderCreateTask> tasks = new List<DrpOrderCreateTask>();
            foreach (var order in orderList)
            {
                CustomOrder customOrder = SaveCustomOrder(order, bcOrder, act, batchCustomDrp.TransactionIds?.Distinct().ToList() ?? new List<string>());
                var orderDetails = orderDetailList.Where(x => x.OrderID == order.ID).ToList();
                var cOrderDetails = SaveCustomOrderDetail(customOrder, orderDetails, list, dict, customConfigs);
                var task = SaveDrpOrderCreateTask(batchCustomDrp, customOrder, cOrderDetails);
                SaveDrpOrderStatusTask(customOrder);
                SaveDrpAgentOrderTask(customOrder);
                //SaveDrpVaultCreateTask(customOrder);
                SaveSustomStatisticsTask(customOrder, cOrderDetails);
                tasks.Add(task);
            }
            if (tasks.Count > 0)
            {
                drpOrderCreateTaskRep.InsertBatch(tasks);
            }
            SaveDrpSubAccount(batchCustomDrp, tasks, orderTrade, batchOrderTrade);
            //添加订单来源任务
            customOrderSourceTaskRep.Insert(new CustomOrderSourceTask(orderTrade.MallID, orderTrade.ID, bcOrder.UID));
        }

        private void SaveDrpSubAccount(BatchCustomDrp batchCustomDrp, List<DrpOrderCreateTask> tasks
            , OrderTrade orderTrade, OrderTrade batchOrderTrade)
        {
            var batchCustomDrpSubAccounts = drpSubAccountRep.GetList(x => x.OrderTradeID == batchOrderTrade.ID);
            var list = tasks.SelectMany(x => x.Items)
                .Select(x => new DrpOrderCreateTaskItem { ShopID = x.ShopID, Amount = x.Amount, Quantity = x.Quantity, RefShopID = x.RefShopID })
               .ToList();
            var gpList = list.GroupBy(x => x.ShopID).ToList();
            List<DrpSubAccount> drpSubAccounts = new List<DrpSubAccount>();
            foreach (var gp in gpList)
            {
                if (gp.Sum(x => x.Amount) == 0) { continue; }
                string tradeRebateNo = batchCustomDrpSubAccounts.FirstOrDefault(x => x.ShopID == gp.Key)?.TradeRebateNo ?? "";
                var drpSubAccount = new DrpSubAccount(orderTrade.MallID, orderTrade.ID, orderTrade.UID, gp.Key, tradeRebateNo);
                drpSubAccount.TotalPrice = gp.Sum(x => x.Amount);
                drpSubAccount.Quantity = gp.Sum(x => x.Quantity);
                drpSubAccount.PayOrderId = batchOrderTrade.PayOrderID;
                drpSubAccounts.Add(drpSubAccount);
            }
            if (drpSubAccounts.Count > 0)
            {
                drpSubAccountRep.InsertBatch(drpSubAccounts);
            }
        }

        private void SaveDrpOrderStatusTask(CustomOrder customOrder)
        {
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, customOrder.COrderStatus));
        }

        /// <summary>
        /// 定制活动数据统计
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetails"></param>
        private void SaveSustomStatisticsTask(CustomOrder customOrder, List<CustomOrderDetail> cOrderDetails)
        {
            var actIds = cOrderDetails.Select(x => x.ActID).Distinct().ToList();
            foreach (var actId in actIds)
            {
                var _orderDetails = cOrderDetails.Where(x => x.ActID == actId).ToList();
                customStatisticsTaskRep.Insert(new CustomStatisticsTask(customOrder.UID, customOrder.UserName)
                {
                    ActID = actId,
                    MallID = customOrder.MallID,
                    ShopID = customOrder.ShopID,
                    COrderID = customOrder.ID,
                    TotalPrice = (double)_orderDetails.Sum(x => Convert.ToDecimal(x.TotalPrice)),
                    TotalPoints = (double)_orderDetails.Sum(x => Convert.ToDecimal(x.TotalPoints)),
                });
            }
        }

        /// <summary>
        /// 分销钱包任务
        /// </summary>
        /// <param name="customOrder"></param>
        private void SaveDrpVaultCreateTask(CustomOrder customOrder)
        {
            var info = drpVaultCreateTaskRep.Get(x => x.TargetID == customOrder.OrderTradeID && x.Type == 1);
            if (info == null)
            {
                var entity = new DrpVaultCreateTask(customOrder.MallID, customOrder.OrderTradeID, 1);
                entity.ExecuteTime = DateTime.Now.AddMinutes(3);
                drpVaultCreateTaskRep.Insert(entity);
            }
        }

        /// <summary>
        /// 经销商订单通知
        /// </summary>
        /// <param name="customOrder"></param>
        private void SaveDrpAgentOrderTask(CustomOrder customOrder)
        {
            drpAgentOrderTaskRep.Insert(new DrpAgentOrderTask(customOrder.MallID, customOrder.OrderID, customOrder.UID));
        }

        /// <summary>
        /// 分销订单创建任务
        /// </summary>
        /// <param name="batchCustomDrp"></param>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetails"></param>
        private DrpOrderCreateTask SaveDrpOrderCreateTask(BatchCustomDrp batchCustomDrp, CustomOrder customOrder, List<CustomOrderDetail> cOrderDetails)
        {
            var task = new DrpOrderCreateTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.UID, false);
            task.CreateVaultTask = true;
            var createTaskItems = batchCustomDrp.Items.Where(x => x.StockItemID > 0).OrderByDescending(x => x.StockItemID).ToList();
            createTaskItems.AddRange(batchCustomDrp.Items.Where(x => x.StockItemID == 0).ToList());
            foreach (var orderDetail in cOrderDetails)
            {
                var qty = orderDetail.Quantity;
                foreach (var item in createTaskItems)
                {

                    if (orderDetail.PropertyValueIds != item.RefSkuID) { continue; }
                    int reaminQty = item.Quantity - item.CustomQuantity;
                    if (reaminQty <= 0) { continue; }
                    var taskItem = ModelConverter.ConvertObject<BatchCustomDrpItem, DrpOrderCreateTaskItem>(item);
                    if (reaminQty <= qty)
                    {
                        taskItem.Quantity = reaminQty;
                        taskItem.Amount = item.Amount - item.CustomAmount;
                        taskItem.Bonus = item.Bonus - item.Bonus;
                        //暂无服务费 不考虑
                    }
                    else
                    {
                        decimal amount = item.Amount - item.CustomAmount;
                        decimal bonus = item.Bonus - item.CustomBonus;

                        taskItem.Quantity = qty;
                        taskItem.Amount = Convert.ToDecimal(Math.Floor(amount * 100 * taskItem.Quantity / reaminQty) / 100);
                        taskItem.Bonus = Math.Floor(bonus * taskItem.Quantity / reaminQty);
                    }
                    item.CustomAmount += taskItem.Amount;
                    item.CustomBonus += taskItem.Bonus;
                    taskItem.OrderNo = customOrder.OrderNo;
                    taskItem.OrderID = customOrder.OrderID;
                    taskItem.OrderDetailID = orderDetail.OrderDetailID;
                    qty -= taskItem.Quantity;
                    task.Items.Add(taskItem);
                    item.CustomQuantity += taskItem.Quantity;
                    if (qty <= 0)
                    {
                        break;
                    }
                }
            }


            batchCustomDrpRep.UpdateOne(x => x.ID == batchCustomDrp.ID, x => x.Set(t => t.Items, batchCustomDrp.Items));
            return task;
        }

        /// <summary>
        /// 定制明细创建
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="orderDetails"></param>
        /// <param name="list"></param>
        /// <param name="dict"></param>
        /// <param name="customConfigs"></param>
        /// <returns></returns>
        private List<CustomOrderDetail> SaveCustomOrderDetail(CustomOrder customOrder, List<OrderDetail> orderDetails, List<BatchCustomImportDetail> list, Dictionary<long, long> dict, List<CustomConfig> customConfigs)
        {
            List<CustomOrderDetail> cOrderDetails = new List<CustomOrderDetail>();
            foreach (var orderDeatil in orderDetails)
            {
                CustomOrderDetail cOrderDetail = ModelConverter.ConvertObject<OrderDetail, CustomOrderDetail>(orderDeatil);
                var bcImportDetailId = dict[orderDeatil.ID];
                BatchCustomImportDetail bcImportDetail = list.FirstOrDefault(x => x.ID == bcImportDetailId);
                cOrderDetail.ID = 0;
                cOrderDetail.COrderID = customOrder.ID;
                cOrderDetail.OrderDetailID = orderDeatil.ID;
                cOrderDetail.COrderDetailStatus = Enum.Custom.COrderDetailStatus.UnCustom;
                cOrderDetail.TotalPrice = cOrderDetail.SubTotalPrice;
                cOrderDetail.TotalPoints = cOrderDetail.SubTotalPoints;
                cOrderDetail.Creator = customOrder.Creator;
                cOrderDetail.Updator = customOrder.Updator;
                cOrderDetail.ActID = bcImportDetail.ActID;
                var salePrice = Math.Floor((Convert.ToDecimal(cOrderDetail.SubTotalPrice) - Convert.ToDecimal(cOrderDetail.ServiceFee)) * 100 / cOrderDetail.Quantity) / 100;
                cOrderDetail.SalePrice = Convert.ToDouble(salePrice);
                var salePoints = Math.Floor(Convert.ToDecimal(cOrderDetail.SubTotalPoints) * 100 / cOrderDetail.Quantity) / 100;
                cOrderDetail.SalePoints = Convert.ToDouble(salePoints);
                customOrderDetailRep.Insert(cOrderDetail);
                cOrderDetails.Add(cOrderDetail);
                //添加sku批次销量统计任务 
                SaveBatchSaleTask(cOrderDetail);
                SaveOrderCustionize(customOrder, cOrderDetail, bcImportDetail, customConfigs);
                SaveImg(cOrderDetail, bcImportDetail);

            }
            return cOrderDetails;
        }

        /// <summary>
        /// 定制相关图片保存
        /// </summary>
        /// <param name="cOrderDetail"></param>
        /// <param name="bcImportDetail"></param>
        private void SaveImg(CustomOrderDetail cOrderDetail, BatchCustomImportDetail bcImportDetail)
        {
            var title_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishTitle, bcImportDetail.WishTitleImg);
            var content_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishContent, bcImportDetail.WishContentImg);
            customPhotoRep.InsertBatch(new List<CustomPhoto> {
             title_photo,
             content_photo
            });
        }

        List<CustomConfigType> types = new List<CustomConfigType> {
        CustomConfigType.WineBody,
        CustomConfigType.Relish,
        CustomConfigType.WineLabel,
        CustomConfigType.WineLabelBack,
        CustomConfigType.Wishes,
        };
        /// <summary>
        /// 定制信息保存
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetail"></param>
        /// <param name="bcImportDetail"></param>
        /// <param name="customConfigs"></param>
        private void SaveOrderCustionize(CustomOrder customOrder, CustomOrderDetail cOrderDetail, BatchCustomImportDetail bcImportDetail, List<CustomConfig> customConfigs)
        {
            List<OrderCustomizeDetail> orderCustomizeDetails = new List<OrderCustomizeDetail>();
            int i = 1;
            Dictionary<CustomConfigType, long> dict = new Dictionary<CustomConfigType, long>();
            dict.Add(CustomConfigType.WineBody, bcImportDetail.WineBodyID);
            dict.Add(CustomConfigType.Relish, bcImportDetail.RelishID);
            dict.Add(CustomConfigType.WineLabel, bcImportDetail.WineLabelID);
            dict.Add(CustomConfigType.WineLabelBack, bcImportDetail.WineLabelBackID);
            dict.Add(CustomConfigType.Wishes, bcImportDetail.WineWishID);

            foreach (var type in types)
            {

                long configID = dict[type];
                var config = customConfigs.FirstOrDefault(x => x.Type == type && configID == x.ID) ?? new CustomConfig();
                OrderCustomizeDetail detail = ModelConverter.ConvertObject<CustomConfig, OrderCustomizeDetail>(config);
                detail.ID = 0;
                detail.ShopID = cOrderDetail.ShopID;
                detail.COrderID = customOrder.ID;
                detail.COrderDetailID = cOrderDetail.ID;
                detail.Sort = i;
                detail.Type = type;
                i++;
                detail.CustomStatus = CustomStatus.UnCustom;
                detail.CreateTime = DateTime.Now;
                detail.Creator = customOrder.Creator;
                detail.CreatorID = customOrder.CreatorID;
                detail.UpdateTime = DateTime.Now;
                detail.Updator = customOrder.Creator;
                detail.UpdatorID = customOrder.CreatorID;
                detail.CustomConfigID = config.ID;
                detail.Status = Status.Normal;
                if (detail.Type != CustomConfigType.Wishes)
                {
                    orderCustomizeDetails.Add(detail);
                    continue;
                }
                detail.FontAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<FontAttribute>>(config.ColorAttr);
                detail.Property1 = bcImportDetail.WishTitle;
                detail.Property2 = bcImportDetail.WishContent;
                foreach (var item in detail.FontAttr)
                {
                    int index = detail.FontAttr.IndexOf(item);
                    if (customOrder.ActType == ActTypeEnum.Creation)
                    {
                        item.Typeface = config.ColorAttr[index].Font;
                        //if (item.Type == ColorTypeEnum.Wishes) { item.Size = item.Size; }
                    }
                    else
                    {
                        item.Typeface = item.Type == ColorTypeEnum.MainTitle ? bcImportDetail.WTFont : bcImportDetail.WCFont;
                        if (item.Type == ColorTypeEnum.Wishes)
                        {
                            item.Size = bcImportDetail.WCFontSize;
                            item.TextAlign = bcImportDetail.WCTextAlign;
                            item.VerticalAlign = bcImportDetail.WCVerticalAlign;
                        }
                    }

                }
                orderCustomizeDetails.Add(detail);
            }
            if (orderCustomizeDetails.Count > 0) { orderCustomizeDetailRep.InsertBatch(orderCustomizeDetails); }
        }

        /// <summary>
        /// 批次销售数量任务
        /// </summary>
        /// <param name="cOrderDetail"></param>
        private void SaveBatchSaleTask(CustomOrderDetail cOrderDetail)
        {
            var tasks = new List<ProductSaleTask>();
            for (int i = 0; i < cOrderDetail.Quantity; i++)
            {
                tasks.Add(new ProductSaleTask(cOrderDetail.MallID, cOrderDetail.ShopID, cOrderDetail.ProductID, SaleType.Order, cOrderDetail.ID, cOrderDetail.PropertyValueIds, ""));
            }
            if (tasks.Count > 0)
            {
                productSaleTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 定制单保存
        /// </summary>
        /// <param name="order"></param>
        /// <param name="bcOrder"></param>
        /// <param name="transactionIds"></param>
        /// <returns></returns>
        private CustomOrder SaveCustomOrder(Order order, BatchCustomOrder bcOrder, CustomActivity act, List<string> transactionIds)
        {
            CustomOrder customOrder = ModelConverter.ConvertObject<Order, CustomOrder>(order);
            customOrder.ID = 0;
            customOrder.OrderID = order.ID;
            customOrder.SubTotalPrice = customOrder.TotalPrice;
            customOrder.SubTotalPoints = customOrder.TotalPoints;
            customOrder.DeliverType = CDeliverTypeEnum.Logistics;
            customOrder.COrderStatus = COrderStatus.UnCustom;
            customOrder.OrderPostStatus = OrderPostStatusEnum.MakeTag;
            customOrder.OrderDepositStatus = OrderDepositStatusEnum.MakeTag;
            customOrder.CreateTime = DateTime.Now;
            customOrder.Creator = "task任务";
            customOrder.CreatorID = 0;
            customOrder.UpdateTime = DateTime.Now;
            customOrder.Updator = "task任务";
            customOrder.UpdatorID = 0;
            customOrder.ActType = ActTypeEnum.Normal;
            customOrder.OrderType = CustomOrderType.Normal;
            customOrder.PayType = order.PayType;
            customOrder.CardLevel = bcOrder.CardLevel;
            customOrder.CardTitle = bcOrder.CardTitle;
            customOrder.BCOrderID = bcOrder.ID;
            customOrder.BCOrderNo = bcOrder.BCOrderNo;
            customOrder.TransactionIds = transactionIds;
            customOrder.PayTime = DateTime.Now;
            customOrder.WorkShopType = act.WorkShopType;
            if (order.PayType == PayType.OfflineRemit)
            {
                customOrder.RemitStatus = RemitStatusEnum.Completed;
            }
            customOrderRep.Insert(customOrder);

            return customOrder;
        }

        /// <summary>
        /// 交易单保存
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcOrder"></param>
        /// <param name="orderTrade"></param>
        /// <returns></returns>
        private OrderTrade GetOrderTrade(EFContext context, BatchCustomOrder bcOrder, OrderTrade orderTrade)
        {
            OrderTrade orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = DateTime.Now;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = 0;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = bcOrder.MallID;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Payed;
            orderTradeModel.UID = bcOrder.UID;
            orderTradeModel.PayType = orderTrade.PayType;
            orderTradeModel.PayDateTime = orderTrade.PayDateTime;
            orderTradeModel.PaymentTradeNo = orderTrade.PaymentTradeNo;
            orderTradeModel.PayOrderID = orderTrade.PayOrderID;
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = autoIncrementedRep.GetOrderTradeNo(bcOrder.MallID);//编号需要先生成
            orderTradeModel.IsCombinePay = true;
            context.OrderTrades.Add(orderTradeModel);
            context.SaveChanges();
            return orderTradeModel;
        }

        /// <summary>
        /// 订单明细
        /// </summary>
        /// <param name="context"></param>
        /// <param name="item"></param>
        /// <param name="bcOrder"></param>
        /// <param name="bcOrderDetails"></param>
        /// <param name="orderPromotions"></param>
        /// <param name="order"></param>
        /// <param name="dict"></param>
        /// <returns></returns>
        private Tuple<List<OrderPromotionDetail>, List<OrderDetail>> GetOrderDetails(EFContext context, KeyValuePair<GroupAddressModel, List<BatchCustomImportDetail>> item, BatchCustomOrder bcOrder
            , List<BatchCustomOrderDetail> bcOrderDetails, List<BCOrderPromotionDetail> orderPromotions, Order order, Dictionary<long, long> dict)
        {
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            var importDetailGp = item.Value.GroupBy(x => new
            {
                x.WineLabelID,
                x.WineLabelBackID,
                x.WineWishID,
                x.WTFont,
                x.WishTitle,
                x.WishContent,
                x.WCFont,
                x.WCFontSize,
                x.SkuID
            }).ToDictionary(x => x.Key, x => x.Select(t => t).ToList());
            List<OrderPromotionDetail> orderPromotionDetailList = new List<OrderPromotionDetail>();

            foreach (var detail in importDetailGp)
            {
                OrderDetail orderDetail = new OrderDetail();
                var skuId = detail.Key.SkuID;
                var bcOrderDetail = bcOrderDetails.FirstOrDefault(x => x.PropertyValueIds == skuId);
                var promotion = orderPromotions.FirstOrDefault(x => x.OrderDetailId == bcOrderDetail.ID && x.Type == OrderPromotionDetailType.Order);
                orderDetail.CreateTime = DateTime.Now;
                orderDetail.PropertyIds = bcOrderDetail.PropertyIds;
                orderDetail.PropertyNames = bcOrderDetail.PropertyNames;
                orderDetail.PropertyValueIds = bcOrderDetail.PropertyValueIds;
                orderDetail.PropertyValueNames = bcOrderDetail.PropertyValueNames;
                orderDetail.UID = bcOrder.UID;
                orderDetail.UserName = bcOrder.UserName;
                orderDetail.ProductID = bcOrderDetail.ProductID;
                orderDetail.ProductName = bcOrderDetail.ProductName;
                orderDetail.ProductSpecCode = bcOrderDetail.ProductSpecCode;
                orderDetail.OrlSalePrice = bcOrderDetail.Price;
                orderDetail.OrlSalePoint = bcOrderDetail.Point;
                orderDetail.OrderTradeID = order.OrderTradeID;
                orderDetail.OrderTradeNo = order.OrderTradeNo;
                orderDetail.OrderID = order.ID;
                orderDetail.OrderNo = order.OrderNo;
                orderDetail.VipCode = order.CardNo;
                orderDetail.MallID = order.MallID;
                orderDetail.ShopID = order.ShopID;
                orderDetail.ShopCode = order.ShopCode;

                //商品编码
                orderDetail.ProductCode = bcOrderDetail.ProductCode;

                orderDetail.MarketPrice = bcOrderDetail.MarketPrice;
                orderDetail.Price = bcOrderDetail.SumPrice;

                orderDetail.Quantity = detail.Value.Sum(x => x.Quantity);
                orderDetail.BackQuantity = 0;

                orderDetail.ExpensesType = ExpensesType.Cash;

                orderDetail.OrderDetailNbr = Guid.NewGuid().ToString("n");

                //订单详情保存成本价
                orderDetail.CostPrice = bcOrderDetail.CostPrice;

                orderDetail.Status = Status.Normal;
                orderDetail.OrderDetailStatus = OrderDetailStatus.Normal;
                orderDetail.OrderMode = OrderMode.Order;

                //商品类别
                orderDetail.ProductPrepaidType = ProductPrepaidType.Common;
                orderDetail.OrderProcessState = (OrderProcessState)(OrderProcessState.Processed | OrderProcessState.Succes);


                //剩余定制数量 
                var quantity = bcOrderDetail.RemainQuantity;

                var remainTotalPrice = bcOrderDetail.SubTotalPrice2 - bcOrderDetail.CustomTotalPrice;
                var remainTotalPoint = bcOrderDetail.SubTotalPoints2 - bcOrderDetail.CustomTotalPoints;
                orderDetail.SubTotalPrice = Convert.ToDecimal(Math.Floor(remainTotalPrice * (orderDetail.Quantity) * 100 / quantity) / 100);
                orderDetail.SubTotalPoints = Convert.ToDecimal(Math.Floor(remainTotalPoint * (orderDetail.Quantity) / quantity));
                decimal subTotalPrice = orderDetail.OrlSalePrice.Value * orderDetail.Quantity;
                if (orderDetail.SubTotalPrice > remainTotalPrice)
                {
                    orderDetail.SubTotalPrice = remainTotalPrice;
                }
                if (orderDetail.SubTotalPoints > remainTotalPoint)
                {
                    orderDetail.SubTotalPoints = remainTotalPoint;
                }
                orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice;
                orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints;

                bcOrderDetail.RemainQuantity -= orderDetail.Quantity;
                bcOrderDetail.CustomTotalPrice += orderDetail.SubTotalPrice;
                bcOrderDetail.CustomTotalPoints += orderDetail.SubTotalPoints;
                order.TotalPrice += orderDetail.SubTotalPrice;
                order.TotalPoints += orderDetail.SubTotalPoints;
                order.TotalPrice2 = order.TotalPrice3 = order.TotalPrice;
                order.TotalPoints2 = order.TotalPoints;
                order.TotalPoints3 = order.TotalPoints;
                context.Set<BatchCustomOrderDetail>().Attach(bcOrderDetail);
                context.Entry<BatchCustomOrderDetail>(bcOrderDetail).State = EntityState.Modified;
                context.OrderDetails.Add(orderDetail);
                context.SaveChanges();
                orderDetails.Add(orderDetail);
                OrderPromotionDetail orderPromotionDetail = GetPromotions(promotion, orderDetail, quantity);
                if (orderPromotionDetail != null)
                {
                    orderPromotionDetailList.Add(orderPromotionDetail);
                }
                dict.Add(orderDetail.ID, detail.Value.FirstOrDefault().ID);
            }
            context.Set<Order>().Attach(order);
            context.Entry<Order>(order).State = EntityState.Modified;
            context.SaveChanges();
            return new Tuple<List<OrderPromotionDetail>, List<OrderDetail>>(orderPromotionDetailList, orderDetails);
        }

        /// <summary>
        /// 计算优惠
        /// </summary>
        /// <param name="promotion"></param>
        /// <param name="orderDetail"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private OrderPromotionDetail GetPromotions(BCOrderPromotionDetail promotion, OrderDetail orderDetail, int quantity)
        {

            if (promotion == null)
            {
                return null;
            }
            var info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.UpdateTime = DateTime.Now;
            info.Updator = "task任务";
            info.UpdatorID = 0;
            info.OrderID = orderDetail.OrderID;
            info.OrderDetailId = orderDetail.ID;
            info.MallID = orderDetail.MallID;
            info.ShopID = orderDetail.ShopID;
            info.PropertyValueIds = orderDetail.PropertyValueIds;
            info.OrderNo = orderDetail.OrderNo;
            info.OrderDetailNbr = orderDetail.OrderDetailNbr;
            info.Type = OrderPromotionDetailType.Order;
            info.OrderTime = DateTime.Now;
            info.PromotionItems = new List<PromotionItem>();
            foreach (var item in promotion.PromotionItems)
            {
                var promotionItem = ModelConverter.ConvertObject<PromotionItem, PromotionItem>(item);

                var promotionPrice = item.SubPromotionPrice - item.CustomPromotion;
                var promotionPoints = item.SubPromotionPoints - item.CustomPoints;
                if (item.Type == PromotionType.DiscountCoupon || item.Type == PromotionType.Vouchers || item.Type == PromotionType.ProductBonus)
                {
                    promotionItem.SubPromotionPrice = promotionItem.PromotionPrice = Convert.ToDecimal(Math.Floor(promotionPrice * 100 * orderDetail.Quantity / quantity) / 100);
                    promotionItem.BackPromotionPrice = 0;

                }
                if (promotionItem.Type == PromotionType.ProductBonus)
                {
                    promotionItem.SubPromotionPoints = promotionItem.PromotionPoints = Convert.ToDecimal(Math.Floor(promotionPoints * 100 * orderDetail.Quantity / quantity) / 100);
                    promotionItem.BackPromotionPoints = 0;
                }
                info.PromotionItems.Add(promotionItem);

                item.CustomPromotion += promotionItem.SubPromotionPrice;
                item.CustomPoints += promotionItem.SubPromotionPoints;
            }
            return info;
        }

        /// <summary>
        /// 生成订单信息
        /// </summary>
        /// <param name="item"></param>
        /// <param name="bcOrder"></param>
        /// <returns></returns>
        private Order GetOrderEntity(EFContext context, KeyValuePair<GroupAddressModel, List<BatchCustomImportDetail>> item, BatchCustomOrder bcOrder, OrderTrade orderTrade)
        {
            var order = new Order();
            order.CreateTime = DateTime.Now;
            order.Mobile = bcOrder.Mobile;
            order.CardNo = bcOrder.CardNo;
            order.OrderType = Enum.OrderType.Custom;
            order.OrderTradeID = orderTrade.ID;
            order.OrderTradeNo = orderTrade.OrderTradeNo;
            order.PayType = orderTrade.PayType;
            #region 收货地址

            order.Province = item.Key.Province;
            order.ProvinceID = 0;
            order.City = item.Key.City;
            order.CityID = 0;
            order.District = item.Key.District;
            order.DistrictID = 0;
            order.ReceiveAddress = item.Key.ReceiveAddress;
            order.Receiver = item.Key.Receiver;
            order.ReceiverPhone = item.Key.ReceiverPhone;

            #endregion

            order.OrderStatus = OrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Payed;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = ProductSource3TP.MallCoo;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;
            order.IsConsumed = true;
            order.UID = bcOrder.UID;
            order.UserName = bcOrder.UserName;
            order.MallID = bcOrder.MallID;
            order.ShopID = bcOrder.ShopID;
            order.ShopCode = item.Value.FirstOrDefault().ShopCode;
            order.ChannelID = 0;
            order.TransportFormType = TransportFormType.Express;

            order.DeliverType = DeliverType.Logistics;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = 0;
            order.TotalPoints = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;
            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.DataSource = DataSource.MiniWeixin;


            //订单
            order.OrderProcessState = (OrderProcessState)(OrderProcessState.Processed | OrderProcessState.Succes);
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = autoIncrementedRep.GetOrderNo(bcOrder.MallID);
            context.Orders.Add(order);
            context.SaveChanges();
            return order;
        }
    }
}
