using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Inner;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class CommonController : BaseController
    {
        private CommonService commonService;
        public CommonController(CommonService _commonService)
        {
            commonService = _commonService;
        }

        /// <summary>
        /// 获取会员卡配置（包含付费会员）
        /// </summary>
        [HttpPost]
        public async Task<BaseResponse<MemberCardConfigModel>> GetMemberCardConfig(BaseMallIDRequest request)
        {
            return await commonService.GetMemberCardConfig(request);
        }
    }
}
