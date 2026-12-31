using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Enum;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppAutoUpgradeService
    {
        private WxMiniAppAutoUpgradeRecordRepository autoUpgradeRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeRecordRepository>();
        private WxMiniAppAutoUpgradeTaskRepository autoUpgradeTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeTaskRepository>();

        public async Task CancelAutoUpgradeTask(long miniAppID)
        {
            var newestRecord = await autoUpgradeRecordRep.GetNewestRecord();
            if (newestRecord == null) //没有最新版本数据，直接结束，返回，数据异常
            {
                return;
            }
            var taskList = await autoUpgradeTaskRep.GetTaskIncludeWxMinApp(newestRecord.ID, miniAppID);
            if (taskList.IsEmptyList()) return;
            foreach (var task in taskList)
            {
                if (task.AppIdDataList.IsEmptyList()) continue;
                var app = task.AppIdDataList.FirstOrDefault(x => x.Id == miniAppID);
                if (app == null) continue;
                app.State = AutoUpgradeTaskState.Cancel;//修改状态为取消
                await autoUpgradeTaskRep.UpdateOneAsync(x => x.ID == task.ID, task);//修改数据
            }
        }

        /// <summary>
        /// 设置特定的任务回到重新执行的状态
        /// </summary>
        /// <returns></returns>
        [ProcessData]
        public async Task SetUpdateTaskToBegining(long taskId)
        {
            var task = await autoUpgradeTaskRep.GetAsync(taskId);
            task.State = AutoUpgradeTaskState.NotSubmitExp;
            foreach (var item in task.AppIdDataList)
            {
                item.State = AutoUpgradeTaskState.NotSubmitExp;
            }
            await autoUpgradeTaskRep.UpdateOneAsync(l => l.ID == taskId, task);
        }

    }
}
