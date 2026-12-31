using ShoppingMall.Entity.Task;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.Task
{
    /// <summary>
    /// 第三方异步交互退单任务表 仓储
    /// </summary>
    public class ThirdPartyAfsOrderTaskRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyAfsOrderTask, string>
    {
        private List<TaskStatus> handleTaskStatusList = new List<TaskStatus>() { TaskStatus.Wait, TaskStatus.Fail };

        /// <summary>
        /// 获取一条待处理任务
        /// </summary>
        /// <param name="maxLimit">任务最大执行次数</param>
        /// <returns></returns>
        public ThirdPartyAfsOrderTask GetOneWait(int maxLimit)
        {
            var filter = Filter.Where(x => x.ExcuteCount < maxLimit && handleTaskStatusList.Contains(x.TaskStatus)
            && x.UpdateTime <= DateTime.Now.AddSeconds(-6) && x.CreateTime >= DateTime.Now.AddDays(-2));
            var update = Update.Set(x => x.TaskStatus, TaskStatus.Process).Inc(x => x.ExcuteCount, 1).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="taskStatus"></param>
        /// <param name="msg"></param>
        public void Finish(string taskID, TaskStatus taskStatus, string msg)
        {
            var filter = Filter.Where(x => x.ID == taskID);
            var update = Update.Set(x => x.TaskStatus, taskStatus).Set(x => x.Msg, msg).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
