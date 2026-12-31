using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    /// <summary>
    /// 订单未支付提醒消息通知
    /// </summary>
    public class OrderUnPayRemindMessageService : IServiceBase
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientMessageTaskRepository clientMessageTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        #endregion

        private ClientMessageTask _task = null;
        private OrderUnPayRemindMessageRequest request = null;
        
        public void GetParam(ClientMessageTask task)
        {
            _task = task;
            request = new OrderUnPayRemindMessageRequest();

            if (task != null && !string.IsNullOrEmpty(task.JsonStr))
            {
                var m = JsonConvert.DeserializeObject<OrderUnPayRemindMessageMv>(task.JsonStr);
                if (m == null || m.OrderID==0)
                {
                    throw new Exception("任务数据有问题");
                }
                var order = new Order();
                IEnumerable<OrderDetail> orderDetails = new List<OrderDetail>();
                using (EFContext context = new EFContext())
                {
                    order = context.Orders.FirstOrDefault(o => o.ID == m.OrderID);
                    orderDetails = context.OrderDetails.Where(o => o.OrderID == order.ID && o.OrderMode == Enum.OrderMode.Order).ToList();
                }
             
                request.MallId = request.mallid = order.MallID;
                request.orderid = order.ID;
                request.orderno = order.OrderNo;
                request.ordertime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                request.UserId = order.UID;
                //超过3个省略加'等'字
                request.productname = orderDetails.Count() > 3 ? string.Join(";", orderDetails.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")").Take(3)) + "等" : string.Join(";", orderDetails.Select(o => o.ProductName + "(" + o.PropertyValueNames + ")"));
              
            }
        }

        public void SendClientMessage()
        {
            try
            {
                var res = SendMessageHelper<OrderUnPayRemindMessageRequest>.Send(request);
                TaskFinish(res);
            }
            catch (Exception ex)
            {
                TaskFinish(ex.Message);
            }
        }

        public void TaskFinish(string msg)
        {
            clientMessageTaskRep.TaskFinish( _task.ID, msg); 
        }
    }
}
