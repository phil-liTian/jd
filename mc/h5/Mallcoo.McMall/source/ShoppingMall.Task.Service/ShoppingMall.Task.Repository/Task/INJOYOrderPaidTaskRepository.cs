using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 卓悦 订单支付成功 消息推送（腾讯广告）
    /// </summary>
    public class INJOYOrderPaidTaskRepository : ShoppingMallBaseRepository_Mongo<INJOYOrderPaidTask, long>
    {

        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxExecute"></param>
        /// <returns></returns>
        public List<INJOYOrderPaidTask>GetList(int limit,int maxExecute)
        {
            var startTime = DateTime.Now.AddDays(-5);
            return GetList(x => x.ExecuteTime >= startTime && x.ExecuteCount < maxExecute && (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail), sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: limit);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeStatusEnum"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatusEnum, string msg, DateTime? executeTime = null)
        {
            DateTime time = executeTime.HasValue ? executeTime.Value : DateTime.Now;
            var filter = Filter.Where(x => x.ID == taskId);
            var upd = Update.Set(x => x.ExecuteStatus, executeStatusEnum).Set(x => x.Msg, msg)
                  .Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteTime, time);
            UpdateOne(filter: filter, update: upd);
        }
    }
}
