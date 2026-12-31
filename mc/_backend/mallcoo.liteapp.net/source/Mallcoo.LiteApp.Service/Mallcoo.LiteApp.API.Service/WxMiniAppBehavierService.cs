using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(WxMiniAppBehavierService))]
    public class WxMiniAppBehavierService
    {
        
        private WxMiniAppBehavierRepository appBehavierRep = null;
        public WxMiniAppBehavierService()
        {
            appBehavierRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppBehavierRepository>();
        }

        public async Task AddList(List<BehavierData> list)
        {
            if (list.IsEmptyList())
                throw new McException(ApiReponseCode.ParameterError, "参数为空");

            var entityList = new List<WxMiniAppBehavier>();
            foreach(var dataItem in list)
            {
                entityList.Add(new WxMiniAppBehavier()
                {
                    AppPath = dataItem.AppPath,
                    MallId = dataItem.MallId,
                    UserId = dataItem.UserId,
                    UUID = dataItem.UUID,
                     OccurrenceTime = dataItem.OccurrenceTime
                });
            }
           
            await appBehavierRep.InsertBatchAsync(entityList);
        }
    }
}
