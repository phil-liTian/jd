using MongoDB.Driver;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 酒窖单过期提醒
    /// </summary>
    public class CellarNotifyTaskRepository : ShoppingMallCustomBaseRep_Mongo<WineCellarNotifyTask, long>
    {
        /// <summary>
        /// 获取待执行任务
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<WineCellarNotifyTask> GetList(int count)
        {
            var now = DateTime.Now;
            var startTime = now.AddDays(-2);
            var filter = Filter.Where(x => x.ExecuteTime < now && x.ExecuteTime> startTime && x.ExecuteStatus==Enum.Custom.ExecuteStatusEnum.WaitExecute);
            var project = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.CellarID).Include(x => x.NotifyNode);
            var sort = Sort.Ascending(t => t.ExecuteTime);
            return GetList(filter: filter, sort: sort, projection: project, limit: count);
        }
    }
}
