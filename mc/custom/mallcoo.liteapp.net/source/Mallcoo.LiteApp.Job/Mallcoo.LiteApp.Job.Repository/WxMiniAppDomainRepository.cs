using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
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

        /// <summary>
        /// 添加小程序通用域名数据
        /// </summary>
        /// <returns></returns>
        public async Task AddWxMiniAppDomain(WxMiniAppDomain wxMiniAppDomain)
        {
             await base.InsertAsync(wxMiniAppDomain);
        }

        /// <summary>
        /// 修改小程序通用域名数据
        /// </summary>
        /// <returns></returns>
        public async Task UpdateWxMiniAppDomain(WxMiniAppDomain wxMiniAppDomain)
        {
            var filter = Filter.Eq(nameof(WxMiniAppDomain.ID), wxMiniAppDomain.ID);
            var update = Update.Set(nameof(WxMiniAppDomain.RequestDomaines), wxMiniAppDomain.RequestDomaines)
                 .Set(nameof(WxMiniAppDomain.WsRequestDomaines), wxMiniAppDomain.WsRequestDomaines)
                .Set(nameof(WxMiniAppDomain.UploadDomaines), wxMiniAppDomain.UploadDomaines)
                .Set(nameof(WxMiniAppDomain.DownloadDomains), wxMiniAppDomain.DownloadDomains)
                .Set(nameof(WxMiniAppDomain.WebviewDomaines), wxMiniAppDomain.WebviewDomaines);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
