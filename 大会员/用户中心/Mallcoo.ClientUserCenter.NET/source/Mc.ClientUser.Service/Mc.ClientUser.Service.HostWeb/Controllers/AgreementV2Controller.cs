using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 协议2.0
    /// </summary>
    public class AgreementV2Controller : BaseApiController
    {
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAgreementConfigV2Response> GetUserAgreementConfigV2(GetUserAgreementConfigV2Request request)
        {
            return await AgreementV2Service.GetUserAgreementConfigV2(request);
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckUserAgreementConfirmV2Response> CheckUserAgreementConfirmV2(CheckUserAgreementConfirmV2Request request)
        {
            return await AgreementV2Service.CheckUserAgreementConfirmV2(request);
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserAgreementConfirmV2(UserAgreementConfirmV2Request request)
        {
            return await AgreementV2Service.UserAgreementConfirmV2(request);
        }
    }
}
