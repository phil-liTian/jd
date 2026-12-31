using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 通用域名
    /// </summary>
    [DependencyIoc(typeof(WxMiniAppCommonDomainRepository))]
    public class WxMiniAppCommonDomainRepository : LiteAppBaseRepository_Mongo<WxMiniAppCommonDomain, long>
    {
        /// <summary>
        /// 添加通用域名
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task AddOne(WxMiniAppCommonDomain domain)
        {
            await this.InsertAsync(domain);
        }

        /// <summary>
        /// 获取所有通用域名
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniAppCommonDomain>> GetAllDomaines()
        { 
            var filter = Filter.Eq(nameof(WxMiniAppCommonDomain.IsDel), false);
            return await base.GetListAsync(filter: filter);
        }

        public async Task DeleteById(long id)
        {
            var filter = Filter.Eq(nameof(WxMiniAppCommonDomain.ID), id);
            var update = Update.Set(nameof(WxMiniAppCommonDomain.IsDel), true).Set(nameof(WxMiniAppCommonDomain.LastUpdateTime), DateTime.Now);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        
    }
}
