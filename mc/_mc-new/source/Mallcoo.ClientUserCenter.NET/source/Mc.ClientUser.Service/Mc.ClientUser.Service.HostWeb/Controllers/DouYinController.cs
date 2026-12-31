using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class DouYinController : BaseApiController
    {
        /// <summary>
        /// 抖音小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LoginDouYinMiniResponse> LoginDouYinMini(LoginDouYinMiniRequest request)
        {
            return await DouYinService.LoginDouYinMini(request);
        }
    }
}
