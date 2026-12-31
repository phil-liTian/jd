using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppDomainService
    {
        private WxMiniAppDomainRepository domainRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppDomainRepository>();

        public async Task<WxMiniAppDomain> GetWxMiniAppDomain(long wxMiniAppID)
        {
            var domaines =  await domainRepo.GetWxMiniAppDomain(wxMiniAppID);
            return domaines;
        }
    }
}
