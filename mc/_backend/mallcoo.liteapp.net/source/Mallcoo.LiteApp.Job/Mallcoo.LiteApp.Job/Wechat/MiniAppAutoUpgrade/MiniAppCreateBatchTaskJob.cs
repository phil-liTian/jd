using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动升级创建批次任务，自动升级首先创建升级任务
    /// </summary>
    public class MiniAppCreateBatchTaskJob : JobBase
    {
        static WxMiniAppAutoUpgradeService autoUpgradeAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeService>();
        static Log _log = new Log("MiniAppCreateBatchTaskJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                await autoUpgradeAppService.CreateAutoUpgradeBatchTask();
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppCreateBatchTaskJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
