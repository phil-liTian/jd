using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;
using Mc.Incentive.ClientApp.Service.SP_UserCenter;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 用户相关信息处理
    /// </summary>
    public class UserController : BaseApiController
    {
        /// <summary>
        /// 获取用户当前的真实积分（实际积分）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<double>> GetRealBonus(GetBonusParam request)
        {
            request.UserID = UID;
            request.IsReal = true;
            var response = await UserService.GetInstance.GetBonus(request);
            return response;
        }

        /// <summary>
        /// 获取用户当前的缓存积分（本地积分，每小时更新一次，可能不准确）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<double>> GetLocalBonus(GetBonusParam request)
        {
            request.UserID = UID;
            request.IsReal = false;
            var response = await UserService.GetInstance.GetBonus(request);
            return response;
        }
    }
}