using Newtonsoft.Json;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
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
        ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        #endregion

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="orders"></param>
        public void AddTask(IEnumerable<Order> orders)
        {
            if (orders == null || orders.Count() == 0)
            {
                return;
            }
            List<ClientMessageTask> taskList = new List<ClientMessageTask>();
            foreach (var order in orders)
            {
                taskList.Add(GeModel(order));
            }
            if (taskList.Count > 0)
            {
                clientMessageTaskRep.InsertBatch(taskList);
            }
        }
        /// <summary>
        /// 单个添加
        /// </summary>
        /// <param name="order"></param>
        public void AddTask(Order order)
        {
            if (order == null)
            {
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
        private ClientMessageTask GeModel(Order order)
        {
            var task = new ClientMessageTask();
            var json = new PickUpOrderMessageMv { OrderNo = order.OrderNo };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.PickUpOrder;
            task.JsonStr = JsonConvert.SerializeObject(json);
            return task;
        }

        /// <summary>
        /// 添加订单受理消息推送任务
        /// </summary>
        /// <param name="order"></param>
        public void AddTaskForOrderAccept(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new OrderAcceptMessageMv { OrderID = order.ID, Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.OrderAccept;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }
        /// <summary>
        /// 添加订单发货消息推送任务（不含京东发货）
        /// </summary>
        /// <param name="order"></param>
        public void AddTaskForOrderDelivery(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new OrderDeliveryMessageMv { OrderID = order.ID, Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            task.MallID = order.MallID;
            task.ClientMessageType = Enum.ClientMessageType.OrderDelivery;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 添加售后审核订单消息推送任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnOrder"></param>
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
            task.ClientMessageType = Enum.ClientMessageType.AfterSaleApprove;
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
            task.ClientMessageType = Enum.ClientMessageType.RefundApprove;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }
    }
}
