using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 分销单生成任务
    /// </summary>
    public class DrpOrderCreateTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpOrderCreateTask, long>
    {

        /// <summary>
        /// 获取一条可执行的任务
        /// </summary>
        /// <returns></returns>
        public DrpOrderCreateTask GetOne() {
            var filter = Filter.Where(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            var update = Update.Set(x => x.ExecuteStatus, ExecuteStatusEnum.Executing);
            return FindOneAndUpdate(filter: filter, update: update, sort: sort);
        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="executeStatusEnum"></param>
        /// <param name="msg"></param>
        public void UpdateTask(long taskId, ExecuteStatusEnum executeStatusEnum, string msg,DateTime? executeTime=null) {
            DateTime time = executeTime.HasValue ? executeTime.Value : DateTime.Now;
            var filter = Filter.Where(x => x.ID == taskId);
            var upd = Update.Set(x => x.ExecuteStatus, executeStatusEnum).Set(x => x.Msg, msg)
                  .Inc(x => x.ExecuteCount, 1).Set(x => x.ExecuteTime, time);
            UpdateOne(filter: filter, update: upd);
        }
    }
}
