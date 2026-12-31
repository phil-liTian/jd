using Mc.HF.ContractModels;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 移库单状态变更任务
    /// </summary>
    public class TransferStatusTaskService
    {
        #region GetInstance
        private static Lazy<TransferStatusTaskService> _instance = new Lazy<TransferStatusTaskService>(() => new TransferStatusTaskService());
        public static TransferStatusTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private static TransferStatusTaskRepository transferStatusTaskRep => RepositoryContainer.Resolve<TransferStatusTaskRepository>();

        private static CustomOrderTransferRepository customOrderTransferRep => RepositoryContainer.Resolve<CustomOrderTransferRepository>();

        private static ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        private static CustomOrderRepository customOrderRep=> RepositoryContainer.Resolve<CustomOrderRepository>();

        #endregion

        /// <summary>
        /// 移库单状态变更任务
        /// </summary>
        /// <returns></returns>
        public JobResponse TransferStatusJob()
        {
            var res = new JobResponse();
            var tasks = transferStatusTaskRep.GetList(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteCount < 1, sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: 10);
            if (tasks.Count == 0) { return res; }
            var transferIds = tasks.Select(x => x.OrderTransferID).ToList();
            var transOrderList = customOrderTransferRep.GetList(x => transferIds.Contains(x.ID));
            foreach (var task in tasks)
            {
                if (task.TransferStatus != TransferStatusEnum.Complete)
                {
                    UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "不需要执行");
                    continue;
                }
                try
                {
                    SaveClientMessage(task, transOrderList);
                    UpdateTask(task, ExecuteStatusEnum.ExecuteSuccess, "成功");
                }
                catch (Exception ex)
                {

                    UpdateTask(task, ExecuteStatusEnum.ExecuteFail, ex.ToString());
                }

            }
            return res;
        }

        private void SaveClientMessage(CustomTransferStatusTask task, List<CustomOrderTransfer> transOrderList)
        {
            var transOrder = transOrderList.FirstOrDefault(x => x.ID == task.OrderTransferID);
            if (transOrder == null) { return; }
            var customOrder= customOrderRep.Get(x => x.ID == transOrder.COrderID);
            var message = new ClientMessageTask();

            var json = new TransferSuccessMessageMv
            {
                OrderNo = task.OrderNo,
                TransferOrderID = task.OrderTransferID,
                TransferDate = task.CreateTime,
                DepositName = transOrder.DepositName,
                MallID = task.MallID,
                ProductName = transOrder.ProductName,
                UID = customOrder?.UID??0,
            };
            message.ClientMessageType = Enum.ClientMessageType.TransferSuccess;
            message.MallID = transOrder.MallID;
            message.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(message);
        }

        private void UpdateTask(CustomTransferStatusTask task, ExecuteStatusEnum executeStatus = ExecuteStatusEnum.ExecuteSuccess, string msg = "")
        {
            transferStatusTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ExecuteTime, DateTime.Now)
                           .Set(t => t.ExecuteStatus, executeStatus).Inc(t => t.ExecuteCount, 1).Set(t => t.Msg, msg));
        }
    }
}
