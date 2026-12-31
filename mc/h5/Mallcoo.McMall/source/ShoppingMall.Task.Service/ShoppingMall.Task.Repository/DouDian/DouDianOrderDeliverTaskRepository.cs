using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖店订单发货任务表 仓储
    /// </summary>
    public class DouDianOrderDeliverTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianOrderDeliverTask, string>
    {
        /// <summary>
        /// 待处理任务状态集合
        /// </summary>
        private List<TaskStatus> waitTaskStatusList = new List<TaskStatus>() { TaskStatus.Wait, TaskStatus.Fail };

        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<DouDianOrderDeliverTask> GetBatchWait(int limit, int maxCount)
        {
            var filter = Filter.Where(x => x.Count < maxCount && x.CreateTime >= DateTime.Now.AddDays(-1) && waitTaskStatusList.Contains(x.TaskStatus));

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
            var update = Update.Set(x => x.TaskStatus, taskStatus).Inc(x => x.Count, 1).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
