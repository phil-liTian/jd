using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.Business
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

        #region init
        /// <summary>
        /// 商户微信模板消息推送任务
        /// </summary>
        ClientPickUpRemindMsgTaskRepository taskRep => RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();
        #endregion

        /// <summary>
        /// 退款申请驳回 更新任务状态为冻结
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void UpdateTask(long mallID, long orderID, long orderDetailID)
        {
            var task = taskRep.Get(o => o.MallID == mallID && o.OrderID == orderID && o.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (task != null && task.Items != null)
            {
                bool needUpdateTask = false;
                task.Items.ForEach(x =>
                {

                    if (x.OrderDetailID == orderDetailID && x.Status == Mallcoo.Lib.Enum.Status.Freezed)
                    {
                        needUpdateTask = true;
                        //驳回时过了推送时间 就不推送了
                        x.Status = x.ExecutTime <= DateTime.Now ? Mallcoo.Lib.Enum.Status.Deleted : Mallcoo.Lib.Enum.Status.Normal;
                    }
                });
                if (needUpdateTask)
                {
                    taskRep.UpdateOne(o => o.ID == task.ID, t => t.Set(x => x.Items, task.Items).Set(x => x.UpdateTime, DateTime.Now));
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
            filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filter, ClientPickUpRemindMsgTaskRepository.Filter.Eq(x => x.Status, Mallcoo.Lib.Enum.Status.Normal));
            var task = taskRep.Get(filter);
            if (task != null && task.Items!=null)
            {
                bool neddUpdateTask = false;
                task.Items.ForEach(t =>
                {
                    if (orderDetailIds.Contains(t.OrderDetailID))
                    {
                        neddUpdateTask = true;
                        t.Status = Mallcoo.Lib.Enum.Status.Deleted;
                    }
                });
                if (neddUpdateTask)
                {
                    taskRep.UpdateOne(o => o.ID == task.ID, t => t.Set(x => x.Items, task.Items).Set(x => x.UpdateTime, DateTime.Now));
                }
            }

        }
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
            taskRep.Insert(task);
        }
    }
}
