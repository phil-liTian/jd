using Mc.HF.ContractModels;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 钱包数据生成任务
    /// </summary>
    public class DrpVaultCreateTaskService
    {
        #region GetInstance
        private static Lazy<DrpVaultCreateTaskService> _instance = new Lazy<DrpVaultCreateTaskService>(() => new DrpVaultCreateTaskService());
        public static DrpVaultCreateTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private static DrpVaultCreateTaskRepository drpVaultCreateTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        #endregion

        /// <summary>
        /// 钱包数据生成任务
        /// </summary>
        /// <returns></returns>
        public JobResponse DrpVaultCreateJob()
        {
            JobResponse result = new JobResponse();
            var task = drpVaultCreateTaskRep.GetOne();
            if (task == null)
            {
                return result;
            }
            if (task.Type == 2)
            {
                return CreateForReturn(task);
            }
            else if (task.Type == 1)
            {
                return CreateForTrade(task);
            }

            result.Code = -1;
            result.Message = "任务类型错误";
            drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "任务类型错误");
            return result;
        }

        /// <summary>
        /// 交易单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse CreateForTrade(Entity.Custom.YOD.TaskEntity.DrpVaultCreateTask task)
        {
            JobResponse result = new JobResponse();
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var work = new EFContext())
                {
                    var orders = work.Orders.Where(x => x.OrderTradeID == task.TargetID).ToList();
                    var order = orders.FirstOrDefault();
                    if (order.OrderStatus == Enum.OrderStatus.SystemClose || order.OrderStatus == Enum.OrderStatus.AuditClose)
                    {
                        drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "订单已取消");
                        return result;
                    }
                    var drpOrders = work.DrpOrder.Where(x => x.MallID == task.MallID && x.TradeID == task.TargetID && !x.IsDelete).ToList();
                    var orderIds = drpOrders.Select(x => x.ID).ToList();
                    if (orderIds.Count == 0)
                    {
                        //有可能还未生成 需要执行多次
                        drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "未找到相应的订单数据");
                        return result;
                    }
                   
                    var _orderIds = orders.Select(x => x.ID).ToList();
                    var drpOrderCount = work.DrpShopOrder.Count(x => _orderIds.Contains(x.RefOrderID));
                    if (drpOrderCount < orderIds.Count())
                    {
                        //有可能还未生成 需要执行多次
                        drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "未找到相应的订单数据");
                        return result;
                    }
                    orderIds = drpOrders.Where(x => x.Amount > 0).Select(x => x.ID).ToList();
                     var chargeList = work.DrpCharge.Where(x => !x.IsDelete && orderIds.Contains(x.OrderID)).ToList();
                    if (orderIds.Count != chargeList.Select(x => x.OrderID).Distinct().Count()) {
                        //有可能还未生成 需要执行多次
                        drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "未找到相应的chargeList数据");
                        return result;
                    }
                    var drpValutXactOrderIds = work.DrpVaultXact.Where(x => orderIds.Contains(x.OrderID)).Select(x=>x.OrderID).Distinct().ToList();
                    chargeList = chargeList.Where(x => !drpValutXactOrderIds.Contains(x.OrderID)).ToList();
                    // 钱包 
                    List<DrpVault> drpVaults = (from a in chargeList
                                                group a by new { a.UID, a.PayID, a.ShopID } into gp
                                                select new DrpVault
                                                {
                                                    UserID = gp.Key.UID,
                                                    ShopID = gp.Key.ShopID,
                                                    PayID = gp.Key.PayID,
                                                    Amount = gp.Sum(x => x.Amount),
                                                    CreateTime = DateTime.Now,
                                                    UpdateTime = DateTime.Now,
                                                }).ToList();
                    var userIDs = drpVaults.Select(x => x.UserID).ToList();
                    var ShopIDs = drpVaults.Select(x => x.ShopID).ToList();
                    var drpVaultList = work.DrpVault.Where(x => userIDs.Contains(x.UserID) && ShopIDs.Contains(x.ShopID)).ToList();
                    foreach (var drpVault in drpVaults)
                    {
                        var entity = drpVaultList.FirstOrDefault(x => x.UserID == drpVault.UserID && x.ShopID == drpVault.ShopID);
                        if (entity == null)
                        {
                            work.DrpVault.Add(drpVault);
                            work.SaveChanges();
                        }
                        else
                        {
                            entity.Amount += drpVault.Amount;
                            entity.UpdateTime = DateTime.Now;
                            // 不太好 需要考虑调整
                            //work.DrpVault.Update(entity);//todo
                            UpdateDrpVaultData(entity.ID, drpVault.Amount, work);
                            work.SaveChanges();
                        }

                    }
                    //钱包记录
                    List<DrpVaultXact> drpVaultXacts = (from a in chargeList
                                                        group a by new { a.UID, a.PayID, a.ShopID, a.OrderID, a.Type } into gp
                                                        select new DrpVaultXact
                                                        {
                                                            UserID = gp.Key.UID,
                                                            ShopID = gp.Key.ShopID,
                                                            PayID = gp.Key.PayID,
                                                            Amount = gp.Sum(x => x.Amount),
                                                            OrderID = gp.Key.OrderID,
                                                            Type = gp.Key.Type,
                                                            Side = gp.FirstOrDefault().Side,
                                                            CreateTime = DateTime.Now,
                                                            UpdateTime = DateTime.Now,
                                                        }).ToList();
                    foreach (var drpVaultXact in drpVaultXacts)
                    {
                        work.DrpVaultXact.Add(drpVaultXact);
                    }

                    work.SaveChanges();
                    scope.Complete();
                }
            }
            //更新任务状态
            drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "生成成功");
            return result;
        }

        public bool UpdateDrpVaultData(long id, decimal amount,  EFContext context)
        {
            string sqlStr = "update drp_vault set amount=amount+@amount,update_time=@updateTime where id=@id;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@amount",amount),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",id)
           };
            return context.Database.ExecuteSqlCommand(sqlStr, parms) > 0;
        }


        /// <summary>
        /// 退单
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse CreateForReturn(Entity.Custom.YOD.TaskEntity.DrpVaultCreateTask task)
        {
            JobResponse result = new JobResponse();
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext work = new EFContext())
                {
                    var returnOrder = work.ReturnOrders.FirstOrDefault(x => x.ID == task.TargetID);
                    var drpOrderReturns = work.DrpOrderReturn.Where(x => !x.IsDelete && x.RefReturnID == returnOrder.ID).ToList();
                    if (drpOrderReturns.Count == 0)
                    {
                        drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "未查到退单信息");
                        return result;
                    }
                    var orderItemIds = drpOrderReturns.Select(x => x.OrderItemID).ToList();
                    var drpOrderReturnIds = drpOrderReturns.Select(x => x.ID).ToList();
                    List<DrpCharge> drpCharges = work.DrpCharge.Where(x => orderItemIds.Contains(x.OrderItemID) && drpOrderReturnIds.Contains(x.ReturnID)).ToList();
                    // 钱包 
                    List<DrpVault> drpVaults = (from a in drpCharges
                                                group a by new { a.UID, a.PayID, a.ShopID } into gp
                                                select new DrpVault
                                                {
                                                    UserID = gp.Key.UID,
                                                    ShopID = gp.Key.ShopID,
                                                    PayID = gp.Key.PayID,
                                                    Amount = gp.Sum(x => x.Amount),
                                                    CreateTime = DateTime.Now,
                                                    UpdateTime = DateTime.Now,
                                                }).ToList();
                    var userIDs = drpVaults.Select(x => x.UserID).ToList();
                    var ShopIDs = drpVaults.Select(x => x.ShopID).ToList();
                    var drpVaultList = work.DrpVault.Where(x => userIDs.Contains(x.UserID) && ShopIDs.Contains(x.ShopID)).ToList();
                    foreach (var drpVault in drpVaults)
                    {
                        var entity = drpVaultList.FirstOrDefault(x => x.UserID == drpVault.UserID && x.ShopID == drpVault.ShopID);
                        if (entity == null)
                        {
                            work.DrpVault.Add(drpVault);
                        }
                        else
                        {
                            entity.Amount -= drpVault.Amount;
                            entity.UpdateTime = DateTime.Now;
                            UpdateDrpVaultData(entity.ID, -drpVault.Amount, work);
                            work.SaveChanges();
                        }

                    }
                    //钱包记录
                    List<DrpVaultXact> drpVaultXacts = (from a in drpCharges
                                                        group a by new { a.UID, a.PayID, a.ShopID, a.OrderID, a.Type } into gp
                                                        select new DrpVaultXact
                                                        {
                                                            UserID = gp.Key.UID,
                                                            ShopID = gp.Key.ShopID,
                                                            PayID = gp.Key.PayID,
                                                            Amount = gp.Sum(x => x.Amount),
                                                            OrderID = gp.Key.OrderID,
                                                            Type = gp.Key.Type,
                                                            Side = gp.FirstOrDefault().Side,
                                                            CreateTime = DateTime.Now,
                                                            UpdateTime = DateTime.Now,
                                                        }).ToList();
                    foreach (var drpVaultXact in drpVaultXacts)
                    {
                        work.DrpVaultXact.Add(drpVaultXact);
                    }

                    work.SaveChanges();
                    scope.Complete();
                }
            }
            //更新任务状态
            drpVaultCreateTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "生成成功");
            return result;
        }
    }
}
