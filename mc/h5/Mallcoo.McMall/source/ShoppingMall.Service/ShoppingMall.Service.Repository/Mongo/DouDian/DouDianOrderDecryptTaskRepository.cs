using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;

namespace ShoppingMall.Service.Repository.Mongo.DouDian
{
    /// <summary>
    /// 抖店订单解密任务表 仓储
    /// </summary>
    public class DouDianOrderDecryptTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianOrderDecryptTask, string>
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
        /// 获取一条待处理任务
        /// </summary>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public DouDianOrderDecryptTask GetByWait(int maxCount)
        {
            var filter = Filter.Where(x => waitTaskStatusList.Contains(x.TaskStatus) && x.Count < maxCount && x.PlannedTime <= DateTime.Now
            && x.CreateTime >= DateTime.Now.AddDays(-1));
            var update = Update.Set(x => x.TaskStatus, TaskStatus.Process).Inc(x => x.Count, 1).Set(x => x.UpdateTime, DateTime.Now);
            //按照消息推送顺序进行处理
            var sort = Sort.Ascending(x => x.CreateTime);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 获取指定ID对应的数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DouDianOrderDecryptTask GetByID(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            return Get(filter);
        }


        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isSuccess">是否成功（true：成功，false：失败）</param>
        /// <param name="responseJson"></param>
        /// <param name="desc"></param>
        public void Finish(string id, bool isSuccess, string responseJson, string desc)
        {
            TaskStatus taskStatus = isSuccess ? TaskStatus.Success : TaskStatus.Fail;

            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.TaskStatus, taskStatus).Set(x => x.ResponseJson, responseJson).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);
            //如果任务执行失败，那么固定计划在达到指定间隔后再重试一次（前提是还有重试机会）
            if (taskStatus != TaskStatus.Success)
            {
                update = Update.Set(x => x.PlannedTime, DateTime.Now.AddSeconds(RetrySeconds));
            }

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
