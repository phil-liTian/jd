using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Enum;

namespace ShoppingMallService.Business.Task
{
    public class ClientMessageTaskBusiness
    {
        #region GetInstance
        private static Lazy<ClientMessageTaskBusiness> _instance = new Lazy<ClientMessageTaskBusiness>(() => new ClientMessageTaskBusiness());

        public static ClientMessageTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 发送消息任务
        /// </summary>
        ClientMessageTaskRepository  clientMessageTaskRep=> RepositoryContainer.Resolve<ClientMessageTaskRepository>();
     
        #endregion

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="orders"></param>
        public void AddTask(IEnumerable<Order> orders) {
            if (orders == null || orders.Count()==0)
            {
                return;
            }
            List<ClientMessageTask> taskList = new List<ClientMessageTask>();
            foreach (var order in orders)
            {
                taskList.Add(GeModel(order));
            }
            if (taskList.Count > 0) {
                clientMessageTaskRep.InsertBatch(taskList);
            }
        }
        /// <summary>
        /// 单个添加
        /// </summary>
        /// <param name="order"></param>
        public void AddTask(Order order) {
            if (order == null) {
                return;
            }
            var task = GeModel(order);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 拼接task数据
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private ClientMessageTask GeModel(Order order) {
            var task = new ClientMessageTask();
            var json = new PickUpOrderMessageMv { OrderNo = order.OrderNo };
            task.MallID = order.MallID;
            task.ClientMessageType = ShoppingMall.Enum.ClientMessageType.PickUpOrder;
            task.JsonStr = JsonConvert.SerializeObject(json);
            return task;
        }

        public void AddTaskForAfterSaleApprove(Order order, ReturnOrder returnOrder, List<OrderDetail> returnOrerDetail)
        {
            if (order == null || returnOrder == null || returnOrerDetail == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new AfterSaleApproveMessageMv
            {
                ReturnOrderID = returnOrder.ID,
                OrderNo = order.OrderNo,
                Time = returnOrder.ApplyReturnTime.ToString("yyyy-MM-dd HH:mm:ss"),
                OrderID = order.ID,
                ProductName = returnOrerDetail?.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")").FirstOrDefault() ?? "",
                Price = returnOrder.ReturnAmount,
                Point = returnOrder.ReturnBonus,
                MallID = order.MallID,
                UID = order.UID
            };
            task.MallID = order.MallID;
            task.ClientMessageType = ClientMessageType.AfterSaleApprove;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 添加确认退款消息推送任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
        /// <param name="returnOrerDetail"></param>
        public void AddTaskForRefundApprove(Order order, ReturnOrder returnOrder, List<OrderDetail> returnOrerDetail)
        {
            if (order == null || returnOrder == null || returnOrerDetail == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new RefundApproveMessageMv
            {
                ReturnOrderID = returnOrder.ID,
                OrderNo = order.OrderNo,
                Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ApplyTime = returnOrder.ApplyReturnTime.ToString("yyyy-MM-dd HH:mm:ss"),
                OrderID = order.ID,
                ProductName = returnOrerDetail?.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")").FirstOrDefault() ?? "",
                Price = returnOrder.ReturnAmount,
                Point = returnOrder.ReturnBonus,
                MallID = order.MallID,
                UID = order.UID
            };
            task.MallID = order.MallID;
            task.ClientMessageType = ClientMessageType.RefundApprove;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }
    }
}
