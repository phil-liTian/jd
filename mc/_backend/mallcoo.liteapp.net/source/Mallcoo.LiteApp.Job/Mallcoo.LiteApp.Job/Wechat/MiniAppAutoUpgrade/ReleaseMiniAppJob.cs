using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动发布任务，获取需要自动发布的小程序，然后发布
    /// </summary>
    public class ReleaseMiniAppJob : JobBase
    {
        static WxMiniAppAutoUpgradeService autoUpgradeAppService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAutoUpgradeService>();
        static Log _log = new Log("RefreshMiniAppStateJob");
        static bool _running;
        static int _pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                List<WxMiniApp> apps = null;
                var pageIndex = 1;
                do
                {
                    try
                    {
                        apps = await autoUpgradeAppService.GetPageAuditSuccessWxMiniApp(pageIndex, _pageSize);
                        if (apps == null || apps.Count <= 0) continue;
                        foreach (var app in apps)
                        {
                            try
                            {
                                await autoUpgradeAppService.ReleaseMiniApp(app);
                            }
                            catch (Exception ex)
                            {
                                _log.Info(ex, "ReleaseMiniAppJob");
                            }
                        }
                        pageIndex++;
                    }
                    catch (Exception ex)
                    {
                        _log.Info(ex, "ReleaseMiniAppJob");
                    }
                } while (apps != null && apps.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info(ex, "ReleaseMiniAppJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
