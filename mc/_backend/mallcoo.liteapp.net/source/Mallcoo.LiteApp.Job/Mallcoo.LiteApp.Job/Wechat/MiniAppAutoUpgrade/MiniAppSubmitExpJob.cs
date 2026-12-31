using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动升级批量提交体验版任务
    /// </summary>
    public class MiniAppSubmitExpJob : JobBase
    {
        static WxMiniAppAutoUpgradeService autoUpgradeAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeService>();
        static Log _log = new Log("MiniAppSubmitExpJob");
        static bool _running;
        static int _pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                List<WxMiniAppAutoUpgradeTask> tasks = null;
                var pageIndex = 1;
                do
                {
                    tasks = await autoUpgradeAppService.GetPageNotSubmitExpSuccessBatchTask(pageIndex, _pageSize);
                    if (tasks == null || tasks.Count <= 0) continue;
                    foreach (var task in tasks)
                    {
                        try
                        {
                            await autoUpgradeAppService.SubmitExpTask(task);
                        }
                        catch (Exception ex)
                        {
                            _log.Info(ex, "MiniAppSubmitExpJob");
                        }
                    }
                    pageIndex++;
                } while (tasks != null && tasks.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppSubmitExpJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
