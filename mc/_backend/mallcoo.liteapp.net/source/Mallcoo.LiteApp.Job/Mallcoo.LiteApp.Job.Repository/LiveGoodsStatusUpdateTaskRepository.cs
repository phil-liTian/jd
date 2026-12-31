using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 直播商品更新状态任务
    /// </summary>
    [DependencyIoc(typeof(LiveGoodsStatusUpdateTaskRepository))]
    public class LiveGoodsStatusUpdateTaskRepository : LiteAppBaseRepository_Mongo<LiveGoodsStatusUpdateTask, long>
    {
        /// <summary>
        /// 批量插入任务
        /// </summary>
        /// <returns></returns>
        public async Task AddTaskList(List<LiveGoodsStatusUpdateTask> entityList)
        {
            await base.InsertBatchAsync(entityList);
        }

        public async Task<LiveGoodsStatusUpdateTask> GetNextExecuteTask()
        {
            var filter = Filter.Lt(nameof(LiveGoodsStatusUpdateTask.ExecuteTime), DateTime.Now);
            var sort = Sort.Ascending(nameof(LiveGoodsStatusUpdateTask.ExecuteTime));
            var task = await this.GetAsync(filter, null, sort);
            return task;
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        /// <returns></returns>
        public async Task DeleteTask(long id)
        {
            await base.DeleteOneAsync(id);
        }
    }
}
