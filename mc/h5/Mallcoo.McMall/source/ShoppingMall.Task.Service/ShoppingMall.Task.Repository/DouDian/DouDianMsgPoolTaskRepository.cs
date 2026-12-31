using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;
using ShoppingMall.Enum.DouDian;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖音消息池任务表 仓储
    /// </summary>
    public class DouDianMsgPoolTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianMsgPoolTask, string>
    {
        /// <summary>
        /// 待处理任务状态集合
        /// </summary>
        private readonly List<TaskStatus> waitTaskStatusList = new List<TaskStatus>() { TaskStatus.Wait, TaskStatus.Fail };

        /// <summary>
        /// 重试间隔（秒）
        /// </summary>
        private readonly int RetrySeconds = 20;

        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<DouDianMsgPoolTask> GetBatchWait(int limit, int maxCount)
        {
            var filter = Filter.Where(x => waitTaskStatusList.Contains(x.TaskStatus) && x.Count < maxCount && x.PlannedTime <= DateTime.Now
            && x.CreateTime >= DateTime.Now.AddDays(-1));
            //按照消息推送顺序进行处理
            var sort = Sort.Ascending(x => x.CreateTime);

            return GetList(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isSuccess">是否成功（true：成功，false：失败）</param>
        /// <param name="desc"></param>
        public void Finish(string id, bool isSuccess, string desc)
        {
            TaskStatus taskStatus = isSuccess ? TaskStatus.Success : TaskStatus.Fail;

            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.TaskStatus, taskStatus).Inc(x => x.Count, 1).Set(x => x.Desc, desc)
                .Set(x => x.UpdateTime, DateTime.Now);
            //如果任务执行失败，那么固定计划在达到指定间隔后再重试一次（前提是还有重试机会）
            if (taskStatus != TaskStatus.Success)
            {
                update = update.Set(x => x.PlannedTime, DateTime.Now.AddSeconds(RetrySeconds));
            }

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
