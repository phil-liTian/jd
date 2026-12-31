using MongoDB.Driver;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Tiktok
{
    /// <summary>
    /// 抖音查询任务
    /// </summary>
    public class TiktokAppletQueryTaskRepository : ShoppingMallBaseRepository_Mongo<TiktokAppletQueryTask, string>
    {
        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="syncType"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<TiktokAppletQueryTask> GetList(int type, int limit)
        {
            return GetList(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.Type == type , sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: limit);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="time"></param>
        /// <param name="msg"></param>
        public void UpdateTask(string id, ExecuteStatusEnum executeStatus, DateTime time, string msg, int incCount)
        {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, incCount));
        }
    }
}
