using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 隐私协议
    /// </summary>
    public class PrivacyAgreementV2Controller : BaseApiController
    {
        /// <summary>
        /// 获取用户隐私
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetNewPrivacyAgreementResponse> GetNewPrivacyAgreement(GetNewPrivacyAgreementRequest request)
        {
            return await PrivacyAgreementV2Service.GetNewPrivacyAgreement(request);
        }
        /// <summary>
        /// 获取隐私协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPrivacyAgreementContentResponse> GetPrivacyAgreementContent(GetPrivacyAgreementContentRequest request)
        {
            return await PrivacyAgreementV2Service.GetPrivacyAgreementContent(request);
        }
    }
}
