using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动升级批量提交审核任务
    /// </summary>
    public class MiniAppSubmitAuditJob : JobBase
    {
        static WxMiniAppAutoUpgradeService autoUpgradeAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeService>();
        static Log _log = new Log("MiniAppSubmitAuditJob");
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
                    tasks = await autoUpgradeAppService.GetPageSubmitExpSuccessBatchTask(pageIndex, _pageSize);
                    if (tasks == null || tasks.Count <= 0) continue;
                    foreach (var task in tasks)
                    {
                        try
                        {
                            await autoUpgradeAppService.SubmitAuditTask(task);
                        }
                        catch (Exception ex)
                        {
                            _log.Info(ex, "MiniAppSubmitAuditJob");
                        }
                    }
                    pageIndex++;
                } while (tasks != null && tasks.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppSubmitAuditJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
