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
    /// 分销解冻任务
    /// </summary>
    public class DrpThawTaskRepository: ShoppingMallCustomBaseRep_Mongo<DrpThawTask, long>
    {
        public DrpThawTask GetOne()
        {
            var startTime = DateTime.Now.AddDays(-10);
            var filter = Filter.Where(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteTime<DateTime.Now && x.ExecuteTime>= startTime);
            var update = Update.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return FindOneAndUpdate(filter: filter, update: update, sort: sort);
        }

        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatusEnum, string msg, DateTime? executeTime = null, string request = "", string response = "")
        {
            var time = executeTime.HasValue ? executeTime.Value : DateTime.Now;
            var filter = Filter.Where(x => x.ID == taskId);
            var upd = Update.Set(x => x.ExecuteStatus, executeStatusEnum).Set(x => x.Msg, msg)
                .Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteTime, time);
            if (!string.IsNullOrWhiteSpace(request))
            {
                upd = upd.Set(t => t.Request, request).Set(t => t.Response, response);
            }
            UpdateOne(filter: filter, update: upd);
        }
    }
}
