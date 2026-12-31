using MongoDB.Driver;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制主题与模板使用次数统计任务
    /// </summary>
    public class CustomTitleUsedStatsTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomTitleUsedStatsTask, long>
    {
        /// <summary>
        /// 获取任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<CustomTitleUsedStatsTask> GetList(int limit, int maxExecuteCount)
        {
            var startDate = DateTime.Now.AddDays(-2);
            var filter = Filter.Where(x => x.ExecuteTime < DateTime.Now && x.ExecuteCount < maxExecuteCount && x.ExecuteTime >= startDate && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute);
            var project = Projection.Include(x => x.TargetID).Include(x => x.ID);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, projection: project, sort: sort, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
