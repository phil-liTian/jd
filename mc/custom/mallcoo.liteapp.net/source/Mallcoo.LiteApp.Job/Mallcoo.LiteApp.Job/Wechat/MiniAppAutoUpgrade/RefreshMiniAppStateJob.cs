using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Service;
using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 自动刷新审核结果，包括自动升级和非自动升级小程序
    /// </summary>
    public class RefreshMiniAppStateJob : JobBase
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
                    apps = await autoUpgradeAppService.GetSubmitAuditWxMiniApps(pageIndex, _pageSize);
                    if (apps == null || apps.Count <= 0) continue;
                    foreach (var app in apps)
                    {
                        try
                        {
                            await autoUpgradeAppService.RefreshMiniAppState(app);
                        }
                        catch (Exception ex)
                        {
                            _log.Info("RefreshMiniAppStateJob:"+ex, "RefreshMiniAppStateJob");
                        }
                    }
                    pageIndex++;
                } while (apps != null && apps.Count == _pageSize);
            }
            catch (Exception ex)
            {
                _log.Info("RefreshMiniAppStateJob:" + ex, "RefreshMiniAppStateJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
