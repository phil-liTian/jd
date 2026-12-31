using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 微信会员卡
    /// </summary>
    public class WxMemberCardController : BaseApiController
    {
        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWxMemberCardConfigResponse> GetWxMemberCardConfig(GetWxMemberCardConfigRequest request)
        {
            return await WxMemberCardService.GetWxMemberCardConfig(request);
        }

        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> WxMemberConfigNotify(WxMemberConfigNotifyRequest request)
        {
            return await WxMemberCardService.WxMemberConfigNotify(request);
        }

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWxMemberBusConfigResponse> GetWxMemberBusConfig(GetWxMemberBusConfigRequest request)
        {
            return await WxMemberCardService.GetWxMemberBusConfig(request);
        }
    }
}
