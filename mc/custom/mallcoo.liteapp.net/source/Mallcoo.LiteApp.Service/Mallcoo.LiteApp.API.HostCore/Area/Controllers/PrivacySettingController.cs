using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Privacy.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.Privacy.Request;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    /// <summary>
    /// 隐私协议 
    /// </summary>
    [Route("[controller]/[action]")]
    public class PrivacySettingController : ApiControllerBase
    {
        private PrivacySettingService privacySettingService = new PrivacySettingService();

        /// <summary>
        /// 重新设置隐私协议
        /// </summary>
        /// <param name="resetPrivacyDataRequest"></param>
        /// <returns></returns>
        public Task<APIResponse<ResetPrivacyDataResponse>> ResetPrivacyData(ResetPrivacyDataRequest resetPrivacyDataRequest)
        {
            return privacySettingService.ResetPrivacyData(resetPrivacyDataRequest);
        }
    }
}
