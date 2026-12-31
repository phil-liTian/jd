using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppBehavierService
    {
        
        private WxMiniAppBehavierRepository appBehavierRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBehavierRepository>();


        public async Task<Pager<WxMiniAppBehavier>> GetWxMiniAppBehaviers(string uuid, int pageSize, int pageIndex)
        {
            return await appBehavierRep.GetWxMiniAppBehaviers(uuid, pageSize, pageIndex);
        }

    }
}
