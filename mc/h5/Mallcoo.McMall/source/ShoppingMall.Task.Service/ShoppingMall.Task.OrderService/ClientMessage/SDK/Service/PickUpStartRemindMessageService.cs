using EntityFramework.Repository;
using ShoppingMall.Entity;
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
    /// 提货开始提醒
    /// </summary>
    public class PickUpStartRemindMessageService
    {
        #region 仓储
        /// <summary>
        /// 客户端消息任务
        /// </summary>
        private static ClientPickUpStartRemindMsgRepository rep => MongoDB.Repository.RepositoryContainer.Resolve<ClientPickUpStartRemindMsgRepository>();


        #endregion

        private ClientPickUpStartRemindMsgTask _task = null;
        private PickUpStartRemindMessageRequest request = null;
        //是否全部推送
        private bool isAllPush = false;
        //是否需要推送
        private bool needPush = true;

        /// <summary>
        /// 获取接口参数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public void GetParam(ClientPickUpStartRemindMsgTask task)
        {
            isAllPush = false;
            needPush = true;
            _task = task;
            request = new PickUpStartRemindMessageRequest();
            request.MallId = task.MallID;
            request.UserId = task.UserID;
            //订单数据验证你是否需要提醒
            ToCheckOrderData(task);
            var items = task.Items.Where(o => o.Status != Mallcoo.Lib.Enum.Status.Deleted).OrderBy(o => o.ExecutTime).ToList();
            if (items.Count == 0)
            {
                isAllPush = true;
                TaskFinish("无可待提货商品");
                needPush = false;
                return;
            }
            //获取需要推送的订单商品数据
            var executItems = items.Where(o => o.ExecutTime <= DateTime.Now && o.Status == Mallcoo.Lib.Enum.Status.Normal).OrderBy(o => o.ExecutTime).ToList();
            isAllPush = items.Count == executItems.Count;
            if (executItems.Count == 0 && isAllPush)
            {
                TaskFinish("无可待提货商品");
                needPush = false;
                return;
            }
            else if (executItems.Count == 0)
            {
                needPush = false;
                return;
            }
            var productName = string.Join(";", executItems.Select(t => t.ProductName));
            var pickupAddress = string.Join(";", executItems.Select(t => t.PickUpAddress).Distinct());
            executItems.ForEach(x =>
            {
                x.Status = Mallcoo.Lib.Enum.Status.Deleted;
            });
            request.orderid = task.OrderID;
            request.orderno = task.OrderNO;
            request.productname = productName;
            request.pickuptime = executItems.FirstOrDefault().PickUpStartTime.ToString("yyyy-MM-dd HH:mm:ss") + "-" + executItems.FirstOrDefault().PickUpExpire.ToString("yyyy-MM-dd HH:mm:ss");
            request.pickupaddress = pickupAddress;
            request.mallid = task.MallID;
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public void SendClientMessage()
        {
            if (!needPush)
            {
                return;
            }
            try
            {
                var res = SendMessageHelper<PickUpStartRemindMessageRequest>.Send(request);
                TaskFinish(res);
            }
            catch (Exception ex)
            {
                TaskFinish(ex.Message);
            }
        }


        /// <summary>
        /// 任务结束
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="msg"></param>
        public void TaskFinish(string msg)
        {
            if (isAllPush)
            {
                rep.TaskAllFinish(_task, msg);
            }
            else
            {
                rep.TaskPartFinish(_task, msg);
            }
        }

        public void ToCheckOrderData(ClientPickUpStartRemindMsgTask task)
        {
            Order order = new Order();
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            var orderDetailIds = task.Items?.Select(x => x.OrderDetailID).ToList() ?? new List<long>();
            using (var context = new UnitOfWork())
            {
                order = context.OrderRep.Get(x => x.ID == task.OrderID, readPreference: ReadPreference.Secondary);
                orderDetails = context.OrderDetailRep.GetList(x => x.OrderID == task.OrderID && orderDetailIds.Contains(x.ID) && x.OrderMode == Enum.OrderMode.Order, readPreference: ReadPreference.Secondary).ToList();
            }
            //不需要推送消息
            if (order.IsAllRefund || order.Status == Mallcoo.Lib.Enum.Status.Deleted || order.OrderStatus == Enum.OrderStatus.Accomplished)
            {
                task.Items.ForEach(x => {
                    x.Status = Mallcoo.Lib.Enum.Status.Deleted;
                });
            }
            foreach (var item in orderDetails)
            {
                var taskItem = task.Items.FirstOrDefault(x => x.OrderDetailID == item.ID);
                if (item.IsAllRefund || item.Quantity - item.BackQuantity == 0) {
                    taskItem.Status = Mallcoo.Lib.Enum.Status.Deleted;
                }
            }
        }
    }
}
