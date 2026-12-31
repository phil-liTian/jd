using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// UserSNSToken
    /// </summary>
    public class UserSNSTokenController : BaseApiController
    {
        /// <summary>
        /// 用户SNSToken变更
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel> UserSNSTokenNotify(UserSNSTokenNotifyRequest request)
        {
            return await UserSNSTokenService.UserSNSTokenNotify(request);
        }

        /// <summary>
        /// 获取用户SNSToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserSNSTokenResponse> GetUserSNSToken(GetUserSNSTokenRequest request)
        {
            return await UserSNSTokenService.GetUserSNSToken(request);
        }
    }
}
