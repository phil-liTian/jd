using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(WxMiniAppAccessTokenRepository))]
    public class WxMiniAppAccessTokenRepository : LiteAppBaseRepository_Mongo<WxMiniAppAccessToken, long>
    {
        public async Task<WxMiniAppAccessToken> GetByAppId(string appId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAccessToken.IsDel), false) & Filter.Eq(nameof(WxMiniAppAccessToken.AppId), appId);
            var result = await this.GetAsync(filter);
            return result;
        }
    }
}
