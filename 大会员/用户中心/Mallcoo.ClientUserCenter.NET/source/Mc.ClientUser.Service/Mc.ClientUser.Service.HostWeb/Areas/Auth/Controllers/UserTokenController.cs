using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.Areas.UserAuth;
using Mc.ClientUser.Service.HostWeb.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.Auth.Controllers
{
    public class UserTokenController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel<long>> GetUID()
        {
            var res = await UserAuthService.GetUIDByToken(UserToken, ProjectType);
            return res;
        }

        [HttpPost]
        public async Task<UserInfoResponse> GetUserInfo()
        {
            var res = await UserAuthService.GetUserInfoByToken(UserToken, ProjectType);
            return res;
        }

        [HttpPost]
        public async Task<CheckTokenResponse> CheckToken(CheckTokenRequest request)
        {
            var res = await UserAuthService.CheckToken(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckTokenResponse> CheckTokenV2(CheckTokenV2Request request)
        {
            var res = await UserAuthService.CheckTokenV2(request);
            return res;
        }
    }
}
