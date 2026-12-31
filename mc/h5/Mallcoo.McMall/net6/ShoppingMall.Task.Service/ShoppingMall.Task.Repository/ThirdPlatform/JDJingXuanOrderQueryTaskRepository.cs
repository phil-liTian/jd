using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.ThirdPlatform
{
    /// <summary>
    /// 京东菁选 订单查询任务
    /// </summary>
    public class JDJingXuanOrderQueryTaskRepository : ShoppingMallBaseRepository_Mongo<JDJingXuanOrderQueryTask, long>
    {
        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="syncType"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<JDJingXuanOrderQueryTask> GetList(int type, int limit)
        {
            var startTime = DateTime.Now.AddDays(-3);
            return GetList(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail)&& x.ExecuteTime> startTime && x.Type == type, sortExp: x => x.ExecuteTime, sortType: SortType.Ascending, limit: limit);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="time"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, DateTime time, string msg, int incCount)
        {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, incCount));
        }

    }
}
