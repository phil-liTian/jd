using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YouFang;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class YouFangController : BaseApiController
    {
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<GrowthInfoModel>> QueryMemberGrowthInfo(QueryMemberGrowthRequest request)
        {
            request.UserID = UID;
            return await GetResult(YouFangService.QueryMemberGrowthInfo, request);
        }

        [HttpPost]
        public async Task<ResponseModel<YFConsumeBonusModel>> CustomConsumeBonusCheck(ConsumeBonusRequest request)
        {
            return await YouFangService.CustomConsumeBonusCheck(request);
        }

        [HttpPost]
        public async Task<ResponseModel> CustomConsumeBonus(ConsumeBonusRequest request)
        {
            return await YouFangService.CustomConsumeBonus(request);
        }
    }
}
