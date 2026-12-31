using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 批量下单 经销上发票信息生成任务
    /// </summary>
    public class DrpInvoiceCreateTaskService
    {
        #region GetInstance
        private static Lazy<DrpInvoiceCreateTaskService> _instance = new Lazy<DrpInvoiceCreateTaskService>(() => new DrpInvoiceCreateTaskService());
        public static DrpInvoiceCreateTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private DrpInvoiceCreateTaskRepository drpInvoiceCreateTaskRep => RepositoryContainer.Resolve<DrpInvoiceCreateTaskRepository>();

        private BatchCustomDrpRepository batchCustomDrpRep => MongoDB.Repository.RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceCommonRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceCommonRepository>();


        #endregion

        /// <summary>
        /// 生成经销商开票任务
        /// </summary>
        /// <returns></returns>
        public JobResponse Job()
        {
            var res = new JobResponse();
            var startDate = DateTime.Now.AddDays(-1);
            var tasks = drpInvoiceCreateTaskRep.GetList(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteTime < DateTime.Now && x.ExecuteTime >= startDate
            , sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: 5);
            if (tasks.Count == 0)
            {
                res.Message = "暂无可执行任务";
                return res;
            }
           
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            var orderIds = tasks.Select(x => x.OrderID).ToList();
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    var bacthCustomOrders = context.BatchCustomOrder.Where(x => orderIds.Contains(x.ID)).ToList();
                    var orderTradeIds = bacthCustomOrders.Select(x => x.OrderTradeID).Distinct().ToList();
                    var orderTradeIncoiceList = invoiceRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID));
                    foreach (var task in tasks)
                    {
                        var drpShopInvoce = context.DrpShopInvoice.FirstOrDefault(x => x.OrderID == task.ID && x.SourceType == DrpInvoiceType.BatchCustomOrder);
                        if (drpShopInvoce != null)
                        {
                            UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "已生成");
                            continue;
                        }
                        var bcOrder = bacthCustomOrders.FirstOrDefault(x => x.ID == task.OrderID);
                        if (bcOrder == null)
                        {
                            UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "未查询到订单信息");
                            continue;
                        }
                        if (bcOrder.BCOrderStatus != BCOrderStatus.Completed && bcOrder.BCOrderStatus != BCOrderStatus.PartCompleted) {
                            UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "当前订单还未定制，稍后执行",DateTime.Now.AddHours(1));
                            continue;
                        }
                        var bcDrp = batchCustomDrpRep.Get(x => x.OrderTradeID == bcOrder.OrderTradeID && x.Type == 1);
                        if (bcDrp == null)
                        {
                            UpdateTask(task.ID,  ExecuteStatusEnum.ExecuteFail, "未查询到下单时经销商扣库存记录");
                            continue;
                        }
                        var items = bcDrp.Items.Where(x => x.StockItemID > 0 && x.OrderID == bcOrder.ID).ToList();
                        if (items.Count == 0)
                        {
                            UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "经销商无需开票");
                            continue;
                        }
                        var gp = items.GroupBy(x => x.ShopID).ToList();
                        foreach (var gpItem in gp)
                        {
                            var status = orderTradeIncoiceList.FirstOrDefault(x => x.OrderTradeID == bcOrder.OrderTradeID) == null
                                ? DrpInvoiceStatusEnum.None : DrpInvoiceStatusEnum.Uninvoiced;
                            var drpInvoice = new DrpShopInvoice();
                            drpInvoice.InvoiceStatus = status;
                            drpInvoice.MallID = bcOrder.MallID;
                            drpInvoice.OrderID = bcOrder.ID;
                            drpInvoice.ShopID = gpItem.Key;
                            drpInvoice.SourceType = DrpInvoiceType.BatchCustomOrder;
                            drpInvoice.AgentID = gpItem.FirstOrDefault().AgentID;
                            drpInvoice.UserID = bcOrder.UID;
                            drpInvoice.UpdatorID = 0;
                            drpInvoice.Updator = "系统任务";
                            drpInvoice.CreatorID = 0;
                            drpInvoice.Creator = "系统任务";
                            context.DrpShopInvoice.Add(drpInvoice);
                            context.SaveChanges();
                            var details = gpItem.ToList();
                            foreach (var it in details)
                            {
                                var item = new DrpShopInvoiceItem();
                                item.DrpShopInvoiceID = drpInvoice.ID;
                                item.OrderDetailID = it.OrderDetailID;
                                item.OrderID = it.OrderID;
                                item.Quantity = it.Quantity;
                                item.StockItemID = it.StockItemID;
                                item.Amount = it.Amount;
                                item.UpdatorID = 0;
                                item.Updator = "系统任务";
                                item.CreatorID = 0;
                                item.Creator = "系统任务";
                                context.DrpShopInvoiceItem.Add(item);
                                context.SaveChanges();
                            }
                        }

                        UpdateTask(task.ID, ExecuteStatusEnum.ExecuteSuccess, "生成成功");
                    }
                    scope.Complete();
                }
               
                return res;
            }

        }

        /// <summary>
        /// 成功处理
        /// </summary>
        /// <param name="ctID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void UpdateTask(long taskId,  ExecuteStatusEnum excuteStatus, string msg, DateTime? excuteTime = null)
        {
            if (excuteTime == null)
            {
                excuteTime = DateTime.Now;
            }
            drpInvoiceCreateTaskRep.UpdateOne(x => x.ID == taskId, DrpInvoiceCreateTaskRepository.Update.Set(x => x.ExecuteTime, excuteTime.Value)
                .Set(x => x.ExecuteStatus, excuteStatus).Inc(x => x.ExcuteCount, 1).Set(t => t.Msg, msg));
        }
    }
}
