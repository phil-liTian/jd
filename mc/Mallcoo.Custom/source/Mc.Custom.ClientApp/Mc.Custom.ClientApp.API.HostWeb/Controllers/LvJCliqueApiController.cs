using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.LvJClique;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class LvJCliqueApiController : BaseApiController
    {
        [HttpPost]
        public async Task<GetVipSalesTotalBonusResponse> GetVipSalesTotalBonus(GetVipSalesTotalBonusRequest request)
        {
            return await LvJCliqueService.GetVipSalesTotalBonus(request);
        }

        [HttpPost]
        public async Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request)
        {
            return await LvJCliqueService.GetUserInfo(request);
        }
    }
}
