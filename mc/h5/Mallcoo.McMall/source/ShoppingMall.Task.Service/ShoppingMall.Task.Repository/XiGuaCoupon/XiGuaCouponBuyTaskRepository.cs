using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System.Collections.Generic;
using System;
using ShoppingMall.Enum.Custom;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 西瓜券团券任务
    /// </summary>
    public class XiGuaCouponBuyTaskRepository : ShoppingMallBaseRepository_Mongo<XiGuaCouponBuyTask, long>
    {
        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<XiGuaCouponBuyTask> GetList(int type, int limit, int maxExecuteCount)
        {
            var startTime = DateTime.Now.AddDays(-1);
            var filter = Filter.Where(x => (x.ExecuteStatus == ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.Type == type && x.ExecuteCount < maxExecuteCount && x.ExecuteTime > startTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort, limit: limit);
        }


        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeStatus"></param>
        /// <param name="time"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long id, ExecuteStatusEnum executeStatus, DateTime time, string msg, string putInCode)
        {
            UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.ExecuteTime, time).Set(t => t.PostRefId, putInCode).Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1));
        }
    }
}
