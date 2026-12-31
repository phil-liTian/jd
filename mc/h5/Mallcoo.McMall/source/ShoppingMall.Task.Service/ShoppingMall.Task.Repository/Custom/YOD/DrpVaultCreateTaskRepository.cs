using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 钱包生成任务
    /// </summary>
    public class DrpVaultCreateTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpVaultCreateTask, long>
    {
        public DrpVaultCreateTask GetOne() {
            var filter = Filter.Where(x => x.ExecuteStatus ==ExecuteStatusEnum.WaitExecute && x.ExecuteTime<DateTime.Now);
            var update = Update.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return FindOneAndUpdate(filter: filter, update: update, sort: sort);
        }

        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatusEnum, string msg) {
            var filter = Filter.Where(x => x.ID == taskId);
            var upd = Update.Set(x => x.ExecuteStatus, executeStatusEnum).Set(x=>x.Msg,msg)
                .Inc(x=>x.ExecuteCount,1).Set(x=>x.ExecuteTime,DateTime.Now);
            UpdateOne(filter:filter, update: upd);
        }
    }
}
