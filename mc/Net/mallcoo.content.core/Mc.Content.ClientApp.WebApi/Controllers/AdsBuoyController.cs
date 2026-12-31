using Mc.Content.ClientApp.Service.Ads;
using Mc.Content.ClientApp.Service.ContractModel.Ads;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 浮标广告
    /// </summary>
    public class AdsBuoyController : BaseApiController
    {
        private static AdsBuoyService adsBuoyService = new AdsBuoyService();
        /// <summary>
        /// 获取浮标广告配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AdsBuoyResponse> AdsBuoyShow(AdsBuoyRequest request)
        {
            return await adsBuoyService.GetBuoy(request);
        }
    }
}
