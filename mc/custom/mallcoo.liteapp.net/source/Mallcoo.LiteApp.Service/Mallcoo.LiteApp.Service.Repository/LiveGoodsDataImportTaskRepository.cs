using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(LiveGoodsDataImportTaskRepository))]
    /// <summary>
    /// 获取小程序商品列表任务
    /// </summary>
    public class LiveGoodsDataImportTaskRepository : LiteAppBaseRepository_Mongo<LiveGoodsDataImportTask, long>
    {
        public async Task AddTaskList(List<LiveGoodsDataImportTask> taskList)
        {
            await InsertBatchAsync(taskList);
        }

      

    }
}
