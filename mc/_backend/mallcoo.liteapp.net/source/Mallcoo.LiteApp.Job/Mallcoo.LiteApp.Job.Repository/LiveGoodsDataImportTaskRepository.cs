using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 直播商品更新状态任务
    /// </summary>
    [DependencyIoc(typeof(LiveGoodsDataImportTaskRepository))]
    public class LiveGoodsDataImportTaskRepository : LiteAppBaseRepository_Mongo<LiveGoodsDataImportTask, long>
    {
        /// <summary>
        /// 批量插入任务
        /// </summary>
        /// <returns></returns>
        public async Task AddTaskList(List<LiveGoodsDataImportTask> entityList)
        {
            await base.InsertBatchAsync(entityList);
        }

        public async Task<LiveGoodsDataImportTask> GetNextExecuteTask()
        {
            var filter = Filter.Lt(nameof(LiveGoodsDataImportTask.ExecuteTime), DateTime.Now) & Filter.Eq(nameof(LiveGoodsDataImportTask.IsFinished), false);
            var sort = Sort.Ascending(nameof(LiveGoodsDataImportTask.ExecuteTime));
            var task = await this.GetAsync(filter, null, sort);
            return task;
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <returns></returns>
        public async Task FinishTask(long id, long dataCount)
        {
            var filter = Filter.Eq(nameof(LiveGoodsDataImportTask.ID), id);
            var update = Update.Set(nameof(LiveGoodsDataImportTask.IsFinished), true)
                .Set(nameof(LiveGoodsDataImportTask.DataCount), dataCount)
                .Set(nameof(LiveGoodsDataImportTask.FinishedTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
