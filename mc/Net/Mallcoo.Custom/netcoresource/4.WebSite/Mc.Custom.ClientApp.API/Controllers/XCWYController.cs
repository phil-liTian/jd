using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using Mc.Custom.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using Mc.Custom.ClientApp.Service.ContractModel.NoCarNotify;
using Mc.Custom.API.Service;

namespace Mc.Custom.ClientApp.API.Controllers
{
    public class XCWYController : BaseApiController
    {
        /// <summary>
        /// 无牌进出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> NoCarNotify(NoCarNotifyRequest request)
        {
            return  await NoCarNotifyService.NoCarNotify(request);
        }

        /// <summary>
        /// 无牌车入场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> UnlicensedCarIn(NoCarNotifyRequest request)
        {
            return await NoCarNotifyService.UnlicensedCarInOrOut(request);
        }

        /// <summary>
        /// 无牌车出场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NoCarNotifyResponse> UnlicensedCarOut(NoCarNotifyRequest request)
        {
            return await NoCarNotifyService.UnlicensedCarInOrOut(request);
        }

    }
}
