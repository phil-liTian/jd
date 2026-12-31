using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(YunshanfuMiniAppService))]
    /// <summary>
    /// 云闪付小程序的方法
    /// </summary>
    public class YunshanfuMiniAppService
    {
        YunshanfuMiniAppRepository yunshanfuMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<YunshanfuMiniAppRepository>();

        /// <summary>
        /// 查询已经发布的小程序项目列表(后期将废弃根据Version判断是否发布)
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<WxMiniAppModel>>> GetYunshanfuMiniAppList(long mallid, bool isPublish = false, List<long> mallIds = null)
        {
            APIResponse<List<WxMiniAppModel>> response = new APIResponse<List<WxMiniAppModel>>();
            response.Data = new List<WxMiniAppModel>();
            var result = await yunshanfuMiniAppRepository.GetYunshanfuMiniAppList(mallid, isPublish, mallIds);
            if (isPublish)
            {
                result = result.Where(it => it.CurrentState == Enum.ReleaseState.Online).ToList();
            }
            if (result != null && result.Count > 0)
            {
                result.ForEach(x =>
                {
                    WxMiniAppModel appInfo = new WxMiniAppModel();
                    appInfo.MiniId = x.ID;
                    appInfo.Name = x.Name;
                    appInfo.AppID = x.AppID;
                    appInfo.LiteAppType = 3;
                    response.Data.Add(appInfo);
                });
            }
            return response;
        }
    }
}
