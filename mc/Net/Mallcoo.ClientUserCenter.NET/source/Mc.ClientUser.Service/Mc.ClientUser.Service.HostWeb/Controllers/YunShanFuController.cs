using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class YunShanFuController : BaseApiController
    {
        /// <summary>
        /// 云闪付小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LoginYunShanFuMiniResponse> LoginYunShanFuMini(LoginYunShanFuMiniRequest request)
        {
            return await YunShanFuCardService.LoginYunShanFuMini(request);
        }


    }
}