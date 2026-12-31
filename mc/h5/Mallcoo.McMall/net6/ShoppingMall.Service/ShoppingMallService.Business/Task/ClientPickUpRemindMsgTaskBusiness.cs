using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class ClientPickUpRemindMsgTaskBusiness
    {
        #region GetInstance
        private static Lazy<ClientPickUpRemindMsgTaskBusiness> _instance = new Lazy<ClientPickUpRemindMsgTaskBusiness>(() => new ClientPickUpRemindMsgTaskBusiness());

        public static ClientPickUpRemindMsgTaskBusiness GetInstance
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
        ClientPickUpRemindMsgTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();

        #endregion

        /// <summary>
        /// 添加任务数据
        /// </summary>
        /// <param name="order"></param>
        public void AddTask(Order order)
        {
            if (order == null)
            {
                return;
            }
            ClientPickUpRemindMsgTask task = new ClientPickUpRemindMsgTask();
            task.MallID = order.MallID;
            task.OrderID = order.ID;
            task.OrderNO = order.OrderNo;
            task.UserID = order.UID;
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 修改提货提醒任务状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderDetailId"></param>
        public void UpdateTask(long mallID, long orderID, long orderDetailId, Mc.Mall.Enum.Status status = Mc.Mall.Enum.Status.Deleted)
        {

            var filter = ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.MallID, mallID);
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.OrderID, orderID));
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Ne(x => x.Status, Mc.Mall.Enum.Status.Deleted));
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Ne(x => x.Items, null));
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.ElemMatch(x => x.Items, t => t.OrderDetailID == orderDetailId && t.Status != Mc.Mall.Enum.Status.Deleted));

            var task = clientMessageTaskRep.Get(filter);
            if (task != null && task.Items != null)
            {
                bool needUpdateTask = false;
                task.Items.ForEach(x =>
                {
                    if (x.OrderDetailID == orderDetailId)
                    {
                        needUpdateTask = true;
                        x.Status = status;
                    }
                });
                if (needUpdateTask)
                {
                    clientMessageTaskRep.UpdateOne(o => o.ID == task.ID, x => x.Set(t => t.Items, task.Items).Set(t => t.UpdateTime, DateTime.Now));
                }

            }

        }

        /// <summary>
        /// 商品核销 更新任务状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderDetailIds"></param>
        public void UpdateTask(long mallID, long orderID, List<long> orderDetailIds)
        {
            var filter = ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.MallID, mallID);
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.OrderID, orderID));
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.Status, Mc.Mall.Enum.Status.Normal));
            var task = clientMessageTaskRep.Get(filter);
            if (task != null && task.Items != null)
            {
                bool neddUpdateTask = false;
                task.Items.ForEach(t =>
                {
                    if (orderDetailIds.Contains(t.OrderDetailID))
                    {
                        neddUpdateTask = true;
                        t.Status = Mc.Mall.Enum.Status.Deleted;
                    }
                });
                if (neddUpdateTask)
                {
                    clientMessageTaskRep.UpdateOne(o => o.ID == task.ID, t => t.Set(x => x.Items, task.Items).Set(x => x.UpdateTime, DateTime.Now));
                }
            }

        }
    }
}
