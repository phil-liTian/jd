using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using OpEntity = Mallcoo.OPService.Entity;


namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(WxMiniAppAccessTokenService))]
    public class WxMiniAppAccessTokenService
    {
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private WxMiniAppAccessTokenRepository accessTokenRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppAccessTokenRepository>();
        private WxMiniAppConfigRepository wxMiniAppConfigRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppConfigRepository>();

        /// <summary>
        /// 获取所有WxMiniApp
        /// </summary>
        /// <returns></returns>
        public async Task<List<OpEntity.WxMiniAppConfig>> GetAllWxMiniAppConfig()
        {
            var wxMiniApps = await wxMiniAppConfigRepo.GetAllWxMiniAppConfig();
            return wxMiniApps;
        }

        public async Task Refresh(OpEntity.WxMiniAppConfig wxMiniAppConfig)
        {
            var token = await GetAccessToken(wxMiniAppConfig.AppID,  wxMiniAppConfig.AppSecrect);
            if(string.IsNullOrEmpty(token))
            {
                throw new Exception("AppId:" + wxMiniAppConfig.AppID + "的AccessToken为空");
            }
            var appToken = await accessTokenRepo.GetByAppId(wxMiniAppConfig.AppID);
            if(appToken == null)//新增
            {
                var newAppToken = new WxMiniAppAccessToken()
                {
                    AppId = wxMiniAppConfig.AppID,
                    AccessToken = token
                };
                await accessTokenRepo.AddAsync(newAppToken);
            }
            else//修改
            {
                appToken.AccessToken = token;
                appToken.LastUpdateTime = DateTime.Now;
                await accessTokenRepo.UpdateAsync(appToken);
            }
        }

        private async Task<string> GetAccessToken(string appId, string appSecret)
        {
            var request = new GetAppAccessTokenRequest()
            {
                AppId = appId,
                AppSecret = appSecret
            };
            var response = await sourceUtil.GetAppAccessToken(request, "JOB", appId);
            if(response != null)
            {
                return response.access_token;
            }
            return "";
        }

    }
}
