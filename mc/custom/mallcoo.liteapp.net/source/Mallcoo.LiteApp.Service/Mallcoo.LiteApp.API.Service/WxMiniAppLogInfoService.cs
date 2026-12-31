using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(WxMiniAppLogInfoService))]
    public class WxMiniAppLogInfoService
    {
        /// <summary>
        /// 
        /// </summary>
        private WxMiniAppLogInfoRepository appLogInfoRep = null;
        public WxMiniAppLogInfoService()
        {
            appLogInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppLogInfoRepository>();
        }

        public async Task AddList(List<LogData> list)
        {
            if (list.IsEmptyList())
                throw new McException(ApiReponseCode.ParameterError, "参数为空");
            var entityList = new List<WxMiniAppLogInfo>();
            foreach(var dataItem in list)
            {
                entityList.Add(new WxMiniAppLogInfo()
                {
                    Version = dataItem.Version,
                    MallId = dataItem.MallId,
                    UserId = dataItem.UserId,
                    UUID = dataItem.UUID,
                    PagePath = dataItem.PagePath,
                    LogInfo = dataItem.LogInfo,
                    SystemInfo = dataItem.SystemInfo,
                    OccurrenceTime = dataItem.OccurrenceTime
                });
            }
            await appLogInfoRep.InsertBatchAsync(entityList);
        }
    }
}
