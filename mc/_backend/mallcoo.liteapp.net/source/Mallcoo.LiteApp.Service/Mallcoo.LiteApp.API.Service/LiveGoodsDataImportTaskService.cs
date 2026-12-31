using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(LiveGoodsDataImportTaskService))]
    public class LiveGoodsDataImportTaskService : BaseService
    {
        private LiveGoodsDataImportTaskRepository liveGoodsDataImportTaskRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsDataImportTaskRepository>();

        public async Task AddTaskList(List<LiveGoodsDataImportTask> taskList)
        {
            await liveGoodsDataImportTaskRepo.AddTaskList(taskList);
        }
    }

}
