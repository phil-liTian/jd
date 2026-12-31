using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppPagePathMappingService
    {
        
        private WxMiniAppPagePathMappingRepository appPagePathMappingRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppPagePathMappingRepository>();


        public async Task<Pager<WxMiniAppPagePathMapping>> GetWxMiniAppPagePathMappings( string businessName, int pageSize, int pageIndex)
        {
            return await appPagePathMappingRep.GetWxMiniAppPagePathMappings(businessName, pageSize, pageIndex);
        }

        public async Task AddWxMiniAppPagePathMapping(WxMiniAppPagePathMapping pathMapping)
        {
            await appPagePathMappingRep.InsertAsync(pathMapping);
        }
     
        public async Task UpdateMiniAppPagePathMapping(WxMiniAppPagePathMapping pathMapping)
        {
            await appPagePathMappingRep.UpdateOne(pathMapping);
        }

        public async Task<WxMiniAppPagePathMapping> GetWxMiniAppPagePathing(long pathMappingId)
        {
            return await appPagePathMappingRep.GetWxMiniAppPagePathMapping(pathMappingId);
        }

        public async Task DeletePathMapping(long mappingId)
        {
            await appPagePathMappingRep.DeleteMiniAppPagePathMapping(mappingId);
        }

    }
}
