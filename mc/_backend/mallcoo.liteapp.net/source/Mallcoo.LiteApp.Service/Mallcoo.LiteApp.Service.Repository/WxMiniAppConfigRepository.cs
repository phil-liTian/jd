using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(WxMiniAppConfigRepository))]
    public class WxMiniAppConfigRepository : OPServiceRepository_Mongo<WxMiniAppConfig, long>
    {
        /// <summary>
        /// 获取微信小程序配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public Task<WxMiniAppConfig> GetWxMiniAppConfig(long mallId, string appId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppConfig.AppID), appId)
            & Filter.Eq(nameof(WxMiniAppConfig.MallID), mallId)
            & Filter.Eq(nameof(WxMiniAppConfig.Status), Status.Normal);
            return this.GetAsync(filter);
        }
    }
}
