using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(LiveGoodsStatusUpdateTaskService))]
    public class LiveGoodsStatusUpdateTaskService
    {
        private LiveGoodsStatusUpdateTaskRepository liveGoodsStatusUpdateTaskRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsStatusUpdateTaskRepository>();

        private LiveGoodsService LiveGoodsService
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsService>();
            }
        }
        
        public async Task CreateBatchTask()
        {
            var appIdList = await LiveGoodsService.GetAppIdList();
            if (appIdList.IsEmptyList()) return;
            var taskList = new List<LiveGoodsStatusUpdateTask>();
            foreach(var appId in appIdList)
            {
                var newTask = new LiveGoodsStatusUpdateTask()
                {
                    AppId = appId,
                    ExecuteTime = DateTime.Now
                };
                taskList.Add(newTask);
            }
            await liveGoodsStatusUpdateTaskRepo.AddTaskList(taskList);
        }

        /// <summary>
        /// 获取一个要执行任务
        /// </summary>
        /// <returns></returns>
        public async Task<LiveGoodsStatusUpdateTask> GetNextTask()
        {
            var nextTask = await liveGoodsStatusUpdateTaskRepo.GetNextExecuteTask();
            return nextTask;
        }

        /// <summary>
        /// 删除执行完的任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task DeleteTask(LiveGoodsStatusUpdateTask task)
        {
            await liveGoodsStatusUpdateTaskRepo.DeleteTask(task.ID);
        }

    }
}
