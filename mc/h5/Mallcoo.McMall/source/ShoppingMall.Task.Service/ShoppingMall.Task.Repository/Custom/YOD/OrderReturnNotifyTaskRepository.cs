using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 订单退款通知分销侧
    /// </summary>
    public class OrderReturnNotifyTaskRepository : ShoppingMallCustomBaseRep_Mongo<OrderReturnNotifyTask, long>
    {
        public List<OrderReturnNotifyTask> GetList(int count)
        {
            return GetList(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute ||x.ExecuteStatus==ExecuteStatusEnum.ExecuteFail, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, skip: count);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="time"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, DateTime time, string msg) {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount,1));
        
        }
    }
}
