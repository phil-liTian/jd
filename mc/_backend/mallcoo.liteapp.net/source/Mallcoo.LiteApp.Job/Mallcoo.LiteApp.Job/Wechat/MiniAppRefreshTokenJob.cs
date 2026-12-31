using Quartz;
using System;
using Mallcoo.LiteApp.Job.Service;
using Mallcoo.LiteApp.Business;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 小程序AccessToken刷新Job
    /// </summary>
    public class MiniAppRefreshTokenJob : JobBase
    {
        static WxMiniAppAccessTokenService refreshTokenService = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAccessTokenService>();
        static Log _log = new Log("MiniAppRefreshTokenJob");
        static bool _running;
        static int pageSize = 10;

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var wxMiniAppConfigs = await refreshTokenService.GetAllWxMiniAppConfig();
                if(wxMiniAppConfigs != null && wxMiniAppConfigs.Count > 0)
                {
                    foreach(var wxMiniAppConfig in wxMiniAppConfigs)
                    {
                        try
                        {
                            await refreshTokenService.Refresh(wxMiniAppConfig);
                        }
                        catch(Exception ex)
                        {
                            _log.Info(ex, "MiniAppRefreshTokenJob");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Info(ex, "MiniAppRefreshTokenJob");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
