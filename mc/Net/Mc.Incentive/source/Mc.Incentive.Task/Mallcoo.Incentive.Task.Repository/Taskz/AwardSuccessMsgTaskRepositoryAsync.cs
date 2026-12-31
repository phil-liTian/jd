using Mallcoo.Incentive.Entity.Taskz;
using Mc.Incentive.Enum.Taskz;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mallcoo.Incentive.Task.Repository.Taskz
{
    /// <summary>
    /// 奖励全部发放成功发消息通知用户任务表 异步仓储
    /// </summary>
    public class AwardSuccessMsgTaskRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<AwardSuccessMsgTask, string>
    {
        /// <summary>
        /// 需要处理的任务状态
        /// </summary>
        private List<TaskStatusEnum> needHandleTaskStatusList = new List<TaskStatusEnum>() { TaskStatusEnum.Wait, TaskStatusEnum.Fail };

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(AwardSuccessMsgTask entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="limit">每批最大条数</param>
        /// <param name="maxCount">任务最大执行次数</param>
        /// <returns></returns>
        public async Task<List<AwardSuccessMsgTask>> GetWaitList(int limit, int maxCount)
        {
            //只获取最近2天的需要处理的任务
            var filter = Filter.Where(x => needHandleTaskStatusList.Contains(x.TaskStatus) && x.Count < maxCount && x.ExecTime <= DateTime.Now
            && x.CreateTime >= DateTime.Now.AddDays(-2));

            return await GetListAsync(filter: filter, limit: limit);
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <param name="desc"></param>
        /// <param name="taskStatus"></param>
        /// <param name="execTime"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Finish(string id, string request, string response, string desc, TaskStatusEnum taskStatus, DateTime? execTime)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.TaskStatus, taskStatus).Inc(x => x.Count, 1)
                .Set(x => x.Request, request).Set(x => x.Response, response)
                .Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);
            if (execTime.HasValue)
            {
                update = update.Set(x => x.ExecTime, execTime);
            }

            await UpdateOneAsync(filter, update);
        }
    }
}
