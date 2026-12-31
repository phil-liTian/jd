using Mc.CatCoupon.API.Business;
using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.HostCore.Controllers;
using Mc.CatCoupon.API.Service;
using Mc.CatCoupon.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.API.HostCore.Controller
{
    /// <summary>
    /// 页面配置相关controller
    /// </summary>
    public class PageConfigController : BaseController
    {
        private static PageConfigService pageConfigService = GlobalAppContext.ServiceProvider.GetRequiredService<PageConfigService>();

        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContractModel.APIResponse> Init()
        {
            await pageConfigService.Init();
            return ContractModel.APIResponse.Success();
        }

        /// <summary>
        /// 设置全局配置排除的mallId
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.APIResponse<SetExceptMallResponse>> SetExceptionMall(SetExceptMallRequest request)
        {
            return await pageConfigService.SetExceptionMall(request);
        }


        /// <summary>
        /// 获取banner的配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse<BannerConfigResponse>> GetBannerConfig(GetBannerConfigRequest request)
        {
            try
            {
                return await pageConfigService.GetBannerConfig(request);
            }
            catch (McException mcException)
            {
                return ContractModel.APIResponse<BannerConfigResponse>.Error(mcException.Code, mcException.Message);
            }
            catch (Exception ex)
            {
                return  ContractModel.APIResponse<BannerConfigResponse>.Error(ClientCode.APIClientCode.Unknown, ex.Message);
            }
        }


    }
}
