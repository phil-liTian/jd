using MongoDB.Driver;
using ShoppingMall.Entity.HaiGuan;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.HaiGuan
{
    /// <summary>
    /// 海关上报任务
    /// </summary>
    public class ReportCustomsTaskRepository : ShoppingMallBaseRepository_Mongo<ReportCustomsTask, string>
    {
        /// <summary>
        /// 获取任务数据
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ReportCustomsTask> GetTasks(int count)
        {
            var endTime = DateTime.Now;
            var startTime = DateTime.Now.AddMinutes(-5);
            var filter = Filter.Where(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ServiceTime >= startTime
            && x.ExecuteCount<3
            && x.ServiceTime <= endTime);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.ExecuteTime).Exclude(x => x.ExecuteCount);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, projection: project, sort: sort, limit: count);
        }


        /// <summary>
        /// 更新任务状态
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeStatus"></param>
        public void UpdateStatus(string taskId, ExecuteStatusEnum executeStatus,string msg) {
            UpdateOne(x => x.ID == taskId, x => x.Set(t => t.ExecuteStatus, executeStatus)
                  .Set(t => t.ExecuteTime, DateTime.Now)
                  .Inc(t => t.ExecuteCount, 1)
                  .Set(t=>t.Msg, msg)
                  .Set(t => t.UpdateTime, DateTime.Now)) ;
        }
    }
}
