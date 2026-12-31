using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 隐私协议
    /// </summary>
    public class PrivacyAgreementController : BaseApiController
    {
        /// <summary>
        /// 获取用户隐私
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPrivacyAgreementResponse> GetPrivacyAgreement(GetPrivacyAgreementRequest request)
        {
            return await PrivacyAgreementService.GetPrivacyAgreement(request);
        }
        /// <summary>
        /// 用户隐私协议授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PrivacyAgreementAuth(PrivacyAgreementAuthRequest request)
        {
            return await PrivacyAgreementService.PrivacyAgreementAuth(request);
        }
    }
}
