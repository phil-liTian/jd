using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户授权码
    /// </summary>
    public class UserAuthCodeController : BaseApiController
    {
        /// <summary>
        /// 生成用户授权码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<UserAuthCodeCreateResult>> Create(UserAuthCodeCreateRequest request)
            => await UserAuthCodeService.CreateAsync(request);

        /// <summary>
        /// 使用用户授权码（并校验）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> Use(UserAuthCodeUsedRequest request)
            => await UserAuthCodeService.UseAsync(request);
    }
}