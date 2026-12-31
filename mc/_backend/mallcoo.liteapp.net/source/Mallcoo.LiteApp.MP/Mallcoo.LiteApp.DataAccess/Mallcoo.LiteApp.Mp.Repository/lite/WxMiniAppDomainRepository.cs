using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 小程序通用域名
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppDomainRepository))]
    public class WxMiniAppDomainRepository : LiteAppBaseRepository_Mongo<WxMiniAppDomain, long>
    {
        /// <summary>
        /// 获取小程序的已经设置的通用域名
        /// </summary>
        /// <returns></returns>
        public async Task<WxMiniAppDomain> GetWxMiniAppDomain(long wxMiniAppID)
        {
            var filter = Filter.Eq(nameof(WxMiniAppDomain.WxMiniAppID), wxMiniAppID);
            return await base.GetAsync(filter: filter);
        }
    }
}
