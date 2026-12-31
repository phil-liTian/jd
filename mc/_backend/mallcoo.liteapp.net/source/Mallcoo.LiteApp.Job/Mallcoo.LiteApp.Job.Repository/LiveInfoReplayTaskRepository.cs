using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 回放视频任务
    /// </summary>
    [DependencyIoc(typeof(LiveInfoReplayTaskRepository))]
    public class LiveInfoReplayTaskRepository : LiteAppBaseRepository_Mongo<LiveInfoReplayTask, long>
    {
        /// <summary>
        /// 插入回放视频任务
        /// </summary>
        /// <returns></returns>
        public async Task AddTask(LiveInfoReplayTask entity)
        {
            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 删除回放视频任务
        /// </summary>
        /// <returns></returns>
        public async Task DeleteTask(long id)
        {
            await base.DeleteOneAsync(id);
        }

        /// <summary>
        /// 获取下个直播回放视频拉取任务
        /// </summary>
        /// <returns></returns>
        public async Task<LiveInfoReplayTask> GetNextExecuteTask()
        {
            var filter = Filter.Eq(nameof(LiveInfoReplayTask.IsDel), false) & Filter.Lt(nameof(LiveInfoReplayTask.NextExecuteTime), DateTime.Now);
            var sort = Sort.Ascending(nameof(LiveInfoReplayTask.NextExecuteTime));
            var taskList = await this.GetListAsync(filter, null, sort, limit: 1);
            if (taskList == null || taskList.Count <= 0) return null;
            return taskList.First();
        }

        public async Task UpdateNextExecuteTime(LiveInfoReplayTask entity)
        {
            var filter = Filter.Eq(nameof(LiveInfoReplayTask.ID), entity.ID);
            var update = Update.Set(nameof(LiveInfoReplayTask.NextExecuteTime), entity.NextExecuteTime)
                .Set(nameof(LiveInfoReplayTask.RetryCount), entity.RetryCount)
                .Set(nameof(LiveInfoReplayTask.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

    }
}
