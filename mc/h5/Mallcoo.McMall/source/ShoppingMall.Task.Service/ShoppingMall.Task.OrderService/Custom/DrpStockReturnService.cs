using Mc.HF.ContractModels;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 分销相关库存退还
    /// </summary>
    public class DrpStockReturnService
    {
        #region GetInstance
        private static Lazy<DrpStockReturnService> _instance = new Lazy<DrpStockReturnService>(() => new DrpStockReturnService());
        public static DrpStockReturnService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private static DrpReturnStockTaskRepository drpReturnStockTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        private static BatchCustomDrpRepository batchCustomDrpRep => MongoDB.Repository.RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        

        /// <summary>
        /// 分销订单退库存任务 
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DrpStockReturnJob()
        {
            List<DrpReturnStockTask> tasks = drpReturnStockTaskRep.GetTasks(10);
            if (tasks.Count == 0) { return new JobResponse(); }
            var taskIds = tasks.Select(x => x.ID).ToList();
            drpReturnStockTaskRep.UpdateMany(x => taskIds.Contains(x.ID), t => t.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing));
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    if (task.ReturnType > 0)
                    {
                        SaveDrpReturnStockTask(work, task);
                        continue;
                    }
                    if (task.StockType == 1)
                    {
                        MallStockReturn(work, task);
                        continue;
                    }
                    else
                    {
                        await DrpStockReturn(work, task);
                        continue;
                    }
                }
            }

            return new JobResponse();
        }

        private JobResponse SaveDrpReturnStockTask(UnitOfWork work, DrpReturnStockTask task)
        {
            if (task.ReturnType == 1)
            {
                return OrderCancel(work, task);
            }
            else if (task.ReturnType == 2)
            {
                return OrderReturn(work, task);
            }
            else if (task.ReturnType == 3)
            {
                return BatchCustomOrderCancel(work, task);
            }
            return new JobResponse()
            {
                Code = -1,
                Message = "类型错误"
            };
        }

        private JobResponse OrderReturn(UnitOfWork work, DrpReturnStockTask task)
        {
            var result = new JobResponse();
            var drpReturnOrders = work.DrpOrderReturnRep.GetList(x => x.RefReturnID == task.ReturnItemID).ToList();
            if (drpReturnOrders.Count == 0)
            {
                //订单还未生成需要再次执行
                drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "分销单退单还未生成", DateTime.Now.AddSeconds(10));
                result.Message = "分销单退单还未生成";
                return result;
            }
            var orderItemIds = drpReturnOrders.Select(x => x.OrderItemID).Distinct().ToList();
            var drpOrderItems = work.DrpOrderItemRep.GetList(x => orderItemIds.Contains(x.ID)).ToList();
            var orderDetails = work.OrderDetailRep.GetList(x => x.OrderTradeID == task.OrderTradeID).Select(x => new
            {
                id = x.ID,
                skuId = x.PropertyValueIds,
                productId = x.ProductID,
            }).Distinct().ToList();
            List<DrpReturnStockTask> tasks = new List<DrpReturnStockTask>();
            foreach (var item in drpReturnOrders)
            {
                var drpOrderItem = drpOrderItems.FirstOrDefault(x => x.ID == item.OrderItemID);
                var orderDetail = orderDetails.FirstOrDefault(x => x.id == drpOrderItem.RefOrderItemID);
                tasks.Add(new DrpReturnStockTask(task.MallID, task.OrderTradeID, task.UID, drpOrderItem.StockItemID > 0 ? 2 : 1
                    , orderDetail.productId, drpOrderItem.SkuID, drpOrderItem.StockItemID
                    , item.ID, orderDetail.skuId, item.Quantity));
            }
            drpReturnStockTaskRep.InsertBatch(tasks);
            drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已创建任务", DateTime.Now);
            return result;
        }

        private JobResponse OrderCancel(UnitOfWork work, DrpReturnStockTask task)
        {
            var result = new JobResponse();
            var drpOrders = work.DrpOrderRep.GetList(x => x.TradeID == task.OrderTradeID && !x.IsDelete).ToList();
            if (drpOrders.Count == 0)
            {
                //订单还未生成需要再次执行
                drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "分销单还未生成", DateTime.Now.AddSeconds(10));
                result.Message = "分销单还未生成";
                return result;
            }
            var orderIds = drpOrders.Select(x => x.ID).ToList();
            var orderItems = work.DrpOrderItemRep.GetList(x => orderIds.Contains(x.OrderID)).ToList();
            var orderDetails = work.OrderDetailRep.GetList(x => x.OrderTradeID == task.OrderTradeID).Select(x => new
            {
                id = x.ID,
                skuId = x.PropertyValueIds,
                productId = x.ProductID,
            }).Distinct().ToList();
            List<DrpReturnStockTask> tasks = new List<DrpReturnStockTask>();
            orderItems = (from a in orderItems
                          group a by a.StockItemID into gp
                          select new DrpOrderItem
                          {
                              MallID = gp.FirstOrDefault().MallID,
                              RefOrderItemID = gp.FirstOrDefault().RefOrderItemID,
                              StockItemID = gp.Key,
                              SkuID = gp.FirstOrDefault().SkuID,
                              Quantity = gp.Sum(x => x.Quantity)
                          }).ToList();
            foreach (var drpOrderItem in orderItems)
            {
                var orderDetail = orderDetails.FirstOrDefault(x => x.id == drpOrderItem.RefOrderItemID);
                tasks.Add(new DrpReturnStockTask(drpOrderItem.MallID, task.OrderTradeID, task.UID, drpOrderItem.StockItemID > 0 ? 2 : 1
                , orderDetail.productId, drpOrderItem.SkuID, drpOrderItem.StockItemID
                , 0, orderDetail.skuId, drpOrderItem.Quantity));
            }
            drpReturnStockTaskRep.InsertBatch(tasks);
            drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已创建任务", DateTime.Now);
            return result;
        }


        private JobResponse BatchCustomOrderCancel(UnitOfWork work, DrpReturnStockTask task)
        {
            var result = new JobResponse();

            var bcDrps = batchCustomDrpRep.GetList(x => x.OrderTradeID == task.OrderTradeID);

            if (bcDrps.Count == 0)
            {
                //订单还未生成需要再次执行
                drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "未找到批量定制-分佣表", DateTime.Now.AddSeconds(10));
                result.Message = "未找到批量定制-分佣表";
                return result;
            }

            List<DrpOrderCreateTaskItem> items = new List<DrpOrderCreateTaskItem>();
            foreach (var bcDrp in bcDrps)
            {
                items.AddRange(bcDrp.Items);
            }
            List<string> refSkuIds = items.Select(x => x.RefSkuID).Distinct().ToList();
            var productSpecs = work.ProductSpec.GetList(x => x.MallID == task.MallID && refSkuIds.Contains(x.PropertyValueIds));

            List<DrpReturnStockTask> tasks = new List<DrpReturnStockTask>();
            var orderItems = (from a in items
                              group a by a.StockItemID into gp
                          select new 
                          {
                              MallID = bcDrps.FirstOrDefault().MallID,
                              //RefOrderItemID = gp.FirstOrDefault().RefOrderItemID,
                              StockItemID = gp.Key,
                              SkuID = gp.FirstOrDefault().SkuID,
                              Quantity = gp.Sum(x => x.Quantity),
                              RefSkuID=gp.FirstOrDefault().RefSkuID
                          }).ToList();
            foreach (var drpOrderItem in orderItems)
            {
                var spec = productSpecs.Where(x => x.PropertyValueIds.Equals(drpOrderItem.RefSkuID)).FirstOrDefault();

                tasks.Add(new DrpReturnStockTask(drpOrderItem.MallID, task.OrderTradeID, task.UID, drpOrderItem.StockItemID > 0 ? 2 : 1
                , spec.ProductID, drpOrderItem.SkuID, drpOrderItem.StockItemID
                , 0, drpOrderItem.RefSkuID, drpOrderItem.Quantity,true));
            }
            drpReturnStockTaskRep.InsertBatch(tasks);
            drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已创建任务", DateTime.Now);
            return result;
        }

        /// <summary>
        /// 分销还库存
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task<JobResponse> DrpStockReturn(UnitOfWork work, DrpReturnStockTask task)
        {
            var result = new JobResponse();
            var request = new InventoryRecoveryRequest(task.OrderTradeID, task.MallID);
            request.Products.Add(new InventoryProductMv
            {
                Quantity = task.Quantity,
                ReturnItemID = task.ReturnItemID,
                StockItemID = task.StockItemID
            });
            var res = await InventoryRecoveryService.GetInstance.Execute(request, task.MallID, task.SkuID.ToString());
            if (res.BizCode != 1)
            {
                result.Code = -1;
                result.Message = "还库存失败";
                drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "还库存失败", DateTime.Now.AddHours(1));
                return result;
            }
            //分销退还，不需要调整销量(后面再处理)
            bool returnSaleCount = work.OrderRep.Count(x => x.OrderTradeID == task.OrderTradeID &&
           (x.OrderStatus == Enum.OrderStatus.Unpay || x.OrderStatus == Enum.OrderStatus.SystemClose
           || x.OrderStatus == Enum.OrderStatus.AuditClose)) == 0;
            if (returnSaleCount)
            {
                work.ProductRep.UpdateSalecount(task.ProductID, task.Quantity, work);
                work.Save();
            }
            drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "还库存成功", DateTime.Now);
            return result;
        }

        /// <summary>
        /// 猫酷还库存
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private JobResponse MallStockReturn(UnitOfWork work, DrpReturnStockTask task)
        {
            var result = new JobResponse();
            var sepc = work.ProductSpec.Get(x => x.PropertyValueIds == task.RefSkuID);
            bool returnSaleCount = false;
            if (task.IsBatchCustomOrder)
            {
                returnSaleCount = work.BatchCustomOrderRep.Count(x => x.OrderTradeID == task.OrderTradeID &&
                (x.BCOrderStatus == BCOrderStatus.UnPay || x.BCOrderStatus == BCOrderStatus.CancelBySystem
                || x.BCOrderStatus == BCOrderStatus.CancelByUser)) == 0;
            }
            else
            {
                returnSaleCount = work.OrderRep.Count(x => x.OrderTradeID == task.OrderTradeID &&
                (x.OrderStatus == Enum.OrderStatus.Unpay || x.OrderStatus == Enum.OrderStatus.SystemClose
                || x.OrderStatus == Enum.OrderStatus.AuditClose)) == 0;
            }

            var count = work.ProductSpec.StockReturn(task.MallID, task.ProductID, sepc.ID, task.Quantity, returnSaleCount, work);
            if (count < 1)
            {
                result.Code = -1;
                result.Message = "还库存失败";
                drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, "还库存失败", DateTime.Now.AddHours(1));
                return result;
            }
            work.Save();
            drpReturnStockTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "还库存成功", DateTime.Now);
            return result;
        }
    }
}
