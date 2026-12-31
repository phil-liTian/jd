using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class AgreementController : BaseApiController
    {
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAgreementConfigResponse> GetUserAgreementConfig(GetUserAgreementConfigRequest request)
        {
            return await AgreementService.GetUserAgreementConfig(request);
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckUserAgreementConfirmResponse> CheckUserAgreementConfirm(CheckUserAgreementConfirmRequest request)
        {
            return await AgreementService.CheckUserAgreementConfirm(request);
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserAgreementConfirm(UserAgreementConfirmRequest request)
        {
            return await AgreementService.UserAgreementConfirm(request);
        }
    }
}
