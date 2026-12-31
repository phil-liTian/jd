using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{

    [DependencyIoc(typeof(WxMiniAppAccessTokenRepository))]
    public class WxMiniAppAccessTokenRepository : LiteAppBaseRepository_Mongo<WxMiniAppAccessToken, long>
    {
        public async Task AddAsync(WxMiniAppAccessToken token)
        {
            await InsertAsync(token);
        }

        public async Task UpdateAsync(WxMiniAppAccessToken token)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAccessToken.ID), token.ID);
            var update = Update.Set(nameof(WxMiniAppAccessToken.AccessToken), token.AccessToken)
                 .Set(nameof(WxMiniAppAccessToken.LastUpdateTime), token.LastUpdateTime);
            await this.UpdateOneAsync(filter, update);
        }

        public async Task<WxMiniAppAccessToken> GetByAppId(string appId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAccessToken.IsDel), false) & Filter.Eq(nameof(WxMiniAppAccessToken.AppId), appId);
            var result = await this.GetAsync(filter);
            return result;
        }
    }
}
