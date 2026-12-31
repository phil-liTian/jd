using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 协议2.0
    /// </summary>
    public class AgreementV3Controller : BaseApiController
    {
        /// <summary>
        /// 获取用户协议配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetNewUserAgreementConfigResponse> GetNewUserAgreementConfig(GetNewUserAgreementConfigRequest request)
        {
            return await AgreementV3Service.GetNewUserAgreementConfig(request);
        }
        /// <summary>
        /// 检查用户是否需要确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NewCheckUserAgreementConfirmResponse> NewCheckUserAgreementConfirm(NewCheckUserAgreementConfirmRequest request)
        {
            return await AgreementV3Service.NewCheckUserAgreementConfirm(request);
        }
        /// <summary>
        /// 用户确认用户协议
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> NewUserAgreementConfirm(NewUserAgreementConfirmRequest request)
        {
            return await AgreementV3Service.NewUserAgreementConfirm(request);
        }
        /// <summary>
        /// 获取用户协议内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserAgreementContentResponse> GetUserAgreementContent(GetUserAgreementContentRequest request)
        {
            return await AgreementV3Service.GetUserAgreementContent(request);
        }
    }
}
