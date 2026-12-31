using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class AliPayCardController : BaseApiController
    {
        /// <summary>
        /// 获取支付宝会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAliPayCRMConfigResponse> GetAliPayCRMConfig(GetAliPayCRMConfigRequest request)
        {
            return await AliPayCardService.GetAliPayCRMConfig(request);
        }

        /// <summary>
        /// 支付宝小程序登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LoginAliPayMiniResponse> LoginAliPayMini(LoginAliPayMiniRequest request)
        {
            return await AliPayCardService.LoginAliPayMini(request);
        }

        /// <summary>
        /// 集团商场支付宝登录-集团切换商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> GroupLoginAliPayMini(GroupLoginAliPayMiniRequest request)
        {
            return await AliPayCardService.GroupLoginAliPayMini(request);
        }

        /// <summary>
        /// 支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AutoIntegralAuth(AliPayAutoIntegralAuthRequest request)
        {
            return await AliPayCardService.AutoIntegralAuth(request);
        }

        /// <summary>
        /// 获取支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAliPayAutoIntegralAuthResponse> GetAutoIntegralAuth(GetAliPayAutoIntegralAuthRequest request)
        {
            return await AliPayCardService.GetAutoIntegralAuth(request);
        }

        /// <summary>
        /// 删除支付宝自动积分授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DelAutoIntegralAuth(DelAliPayAutoIntegralAuthRequest request)
        {
            return await AliPayCardService.DelAutoIntegralAuth(request);
        }
    }
}
