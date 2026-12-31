using EntityFramework.Repository;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 分销还库存任务
    /// </summary>
    public class DrpReturnStockTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpReturnStockTask, long>
    {
        public List<DrpReturnStockTask> GetTasks(int limit)
        {
            var filter = Filter.Where(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute);
            //var update = Update.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter,  sort: sort,limit: limit);
        }

        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatusEnum, string msg, DateTime? executeTime = null)
        {
            var time = executeTime.HasValue ? executeTime.Value : DateTime.Now;
            var filter = Filter.Where(x => x.ID == taskId);
            var upd = Update.Set(x => x.ExecuteStatus, executeStatusEnum).Set(x => x.Msg, msg)
                .Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteTime, time);
            
            UpdateOne(filter: filter, update: upd);
        }
    }
}
