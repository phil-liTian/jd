using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(AliMiniAppService))]
    /// <summary>
    /// 支付宝小程序的service
    /// </summary>
    public class AliMiniAppService
    {
        AliMiniAppRepository aliMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<AliMiniAppRepository>();

        /// <summary>
        /// 查询已经发布的小程序项目列表(后期将废弃根据Version判断是否发布)
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<WxMiniAppModel>>> GetAliMiniAppList(long mallid, bool isPublish = false, List<long> mallIds = null)
        {
            APIResponse<List<WxMiniAppModel>> response = new APIResponse<List<WxMiniAppModel>>();
            response.Data = new List<WxMiniAppModel>();
            var result = await aliMiniAppRepository.GetAliMiniAppList(mallid, isPublish, mallIds);
            if (isPublish)
            {
                result = result.Where(it => it.Version != "系统中暂无此版本").ToList();
            }
            if (result != null && result.Count > 0)
            {
                result.ForEach(x =>
                {
                    WxMiniAppModel appInfo = new WxMiniAppModel();
                    appInfo.MiniId = x.ID;
                    appInfo.Name = x.Name;
                    appInfo.AppID = x.AppID;
                    appInfo.Version = string.IsNullOrEmpty(x.Version) ? "" : x.Version;
                    appInfo.IsCanJump = x.IsCanJump == true ? true : false;
                    appInfo.LiteAppType = 2;
                    response.Data.Add(appInfo);
                });
            }
            return response;
        }
    }
}
