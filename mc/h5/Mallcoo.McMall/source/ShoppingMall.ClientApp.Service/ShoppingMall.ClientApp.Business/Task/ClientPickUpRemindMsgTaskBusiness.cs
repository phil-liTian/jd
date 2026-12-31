using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Entity;

namespace ShoppingMall.ClientApp.Business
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
        /// 更新任务状态为冻结
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void UpdateTask(long mallID, long orderID, long orderDetailID)
        {
            var task = taskRep.Get(o => o.MallID == mallID && o.OrderID == orderID && o.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (task != null && task.Items != null)
            {
                bool needUpdateTask = false;
                task.Items.ForEach(tp =>
                {
                    //还未推送的数据 冻结，已经推送或冻结不做处理
                    if (tp.OrderDetailID == orderDetailID && tp.Status==Mallcoo.Lib.Enum.Status.Normal)
                    {
                        tp.Status = Mallcoo.Lib.Enum.Status.Freezed;
                        needUpdateTask = true;
                    }
                });
                if (needUpdateTask)
                {
                    taskRep.UpdateOne(o => o.ID == task.ID, t => t.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Items, task.Items));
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
