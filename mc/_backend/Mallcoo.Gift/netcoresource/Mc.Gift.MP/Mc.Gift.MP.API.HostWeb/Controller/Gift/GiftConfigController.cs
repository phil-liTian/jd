using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Config;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller
{
    public class GiftConfigController : BaseController
    {
        GiftConfigService giftConfigService;
        /// <summary>
        /// 依赖注入
        /// </summary>
        /// <param name="giftConfigService"></param>
        public GiftConfigController(GiftConfigService _giftConfigService) 
        {
            giftConfigService = _giftConfigService;
        }
        /// <summary>
        /// 获取商场礼品配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftConfig, PermissionList.GiftList,PermissionList.GiftEdit)]
        public async Task<BaseResponse<GiftConfigModel>> GetConfig(BaseMallIDRequest request) {

            return await giftConfigService.GetConfig(request);
        }
        /// <summary>
        /// 更新配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftConfig)]
        public async Task<BaseResponse> UpdateConfig(UpdateConfigRequest request) 
        {
           //自定义图片尺寸的权限
            var hasCustomPageSize = CheckLoginUtil.IsHasPermission(PermissionList.CustomPageSize);
            //AIGC的开关权限
            var hasAIHelpWrite = CheckLoginUtil.IsHasPermission(PermissionList.AIHelpWrite);
            return await giftConfigService.UpdateConfig(request, hasCustomPageSize, hasAIHelpWrite);
        }
    }
}
