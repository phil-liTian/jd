using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 阿里
    /// </summary>
    public class AliController : BaseApiController
    {
        #region 阿里商圈授权
        /// <summary>
        /// 阿里商圈授权
        /// </summary>
        /// <param name="request"></param> 
        /// <returns></returns>
        [HttpPost]
        public AliResponseModel<string> AuthAppToISV(AuthAppRequest request)
        {
            var result = Mc.OPService.Client.APIClient.GetInstance.AuthAppToISV(request);
            return result;
        }
        #endregion

        #region 获取支付宝会员卡配置
        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.ClientUser.Service.ContractModel.GetAliPayCRMConfigResponse> GetAliPayCRMConfig(Mc.ClientUser.Service.ContractModel.GetAliPayCRMConfigRequest request)
        {
            var res =await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetAliPayCRMConfigAsync(request);
            return res;
        }
        #endregion
    }
}
