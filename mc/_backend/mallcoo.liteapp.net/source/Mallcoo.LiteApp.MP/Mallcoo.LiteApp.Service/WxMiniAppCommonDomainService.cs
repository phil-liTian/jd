using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppCommonDomainService
    {
        private WxMiniAppCommonDomainRepository commonDomainRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppCommonDomainRepository>();

        /// <summary>
        /// 添加通用域名
        /// </summary>
        /// <param name="domainName"></param>
        /// <param name="domainType"></param>
        /// <returns></returns>
        public async Task<WxMiniAppCommonDomain> AddCommonDomain(string domainName, DomainType domainType)
        {
            var commonDomain = new WxMiniAppCommonDomain()
            {
                DomainName = domainName,
                DomainType = domainType,
                Creator = "",
                Updator = ""
            };
            await commonDomainRepo.InsertAsync(commonDomain);
            return commonDomain;
        }

        /// <summary>
        /// 获取所有通用域名
        /// </summary>
        /// <returns></returns>
        public async Task<List<WxMiniAppCommonDomain>> GetAllCommonDomaines()
        {
            var allDomaines = await commonDomainRepo.GetAllDomaines();
            return allDomaines;
        }

        public async Task DeleteCommonDomain(long id)
        {
            await commonDomainRepo.DeleteById(id);
        }
      
    }
}
