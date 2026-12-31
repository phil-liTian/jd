using MongoDB.Driver;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Entity.JDCPT;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Task.Repository.JDCPT
{
    /// <summary>
    /// 抖店订单发货任务表仓储
    /// </summary>
    public class JDCPTReturnAddressTaskRepository : ShoppingMallBaseRepository_Mongo<JDCPTReturnAddressTask, string>
    {
        /// <summary>
        /// 待处理任务状态集合
        /// </summary>
        private List<TaskStatus> waitTaskStatusList = new List<TaskStatus>() { TaskStatus.Wait, TaskStatus.Fail };

        /// <summary>
        /// 重试间隔（秒）
        /// </summary>
        private readonly int RetrySeconds = 20;

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(JDCPTReturnAddressTask entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="returnOrderID"></param>
        public void Add(long orderID, long returnOrderID)
        {
            DateTime nowTime = DateTime.Now;
            JDCPTReturnAddressTask entity = new JDCPTReturnAddressTask()
            {
                OrderID = orderID,
                ReturnOrderID = returnOrderID,
                TaskStatus = TaskStatus.Wait,
                PlannedTime = nowTime,
                CreateTime = nowTime,
                UpdateTime = nowTime
            };
            Add(entity);
        }

        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public List<JDCPTReturnAddressTask> GetBatchWait(int limit, int maxCount)
        {
            var filter = Filter.Where(x => x.Count < maxCount && x.CreateTime >= DateTime.Now.AddDays(-1) && waitTaskStatusList.Contains(x.TaskStatus) && x.PlannedTime <= DateTime.Now);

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
            //如果任务执行失败，那么固定计划在达到指定间隔后再重试一次（前提是还有重试机会）
            if (taskStatus != TaskStatus.Success)
            {
                update = update.Set(x => x.PlannedTime, DateTime.Now.AddSeconds(RetrySeconds));
            }

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
