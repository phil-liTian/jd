using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;


namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 通用域名
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppCommonDomainRepository))]
    public class WxMiniAppCommonDomainRepository : LiteAppBaseRepository_Mongo<WxMiniAppCommonDomain, long>
    {
        /// <summary>
        /// 获取所有通用域名
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniAppCommonDomain>> GetAllDomaines()
        { 
            var filter = Filter.Eq(nameof(WxMiniAppCommonDomain.IsDel), false);
            return await base.GetListAsync(filter: filter);
        }

    }
}
