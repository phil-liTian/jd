using MongoDB.Driver;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Task.Repository.Tiktok
{
    /// <summary>
    /// 抖音订单核销状态同步任务
    /// </summary>
    public class TTVerifyStatusSyncTaskRepository : ShoppingMallBaseRepository_Mongo<TiktokVerifyStatusSyncTask, string>
    {

        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="syncType"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<TiktokVerifyStatusSyncTask> GetList(int syncType, int limit, int maxExecuteCount = 5)
        {
            return GetList(x => (x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute || x.ExecuteStatus == ExecuteStatusEnum.ExecuteFail) && x.SyncType == syncType && x.ExecuteCount < maxExecuteCount, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: limit);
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
