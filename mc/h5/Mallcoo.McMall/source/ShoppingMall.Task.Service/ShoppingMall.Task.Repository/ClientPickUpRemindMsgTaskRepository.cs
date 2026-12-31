using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ClientPickUpRemindMsgTaskRepository : ShoppingMallBaseRepository_Mongo<ClientPickUpRemindMsgTask, string>
    {
        /// <summary>
        /// 任务全部成功
        /// </summary>
        /// <param name="task"></param>
        /// <param name="msg"></param>
        public void TaskAllFinish(ClientPickUpRemindMsgTask task, string msg)
        {
            var update = Update.Inc(x => x.Count, 1).Set(t=>t.Items,task.Items).Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted);
            UpdateOne(x => x.ID == task.ID, update);
        }
        /// <summary>
        /// 任务部分成功
        /// </summary>
        /// <param name="task"></param>
        /// <param name="msg"></param>
        public void TaskPartFinish(ClientPickUpRemindMsgTask task, string msg) {
            var update = Update.Inc(x => x.Count, 1).Set(t => t.Items, task.Items).Set(t => t.Msg, msg).Set(t => t.UpdateTime, DateTime.Now);
            UpdateOne(x => x.ID == task.ID, update);
        }
    }
}
