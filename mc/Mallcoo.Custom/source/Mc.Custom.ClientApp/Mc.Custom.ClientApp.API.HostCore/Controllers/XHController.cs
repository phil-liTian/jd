using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.XH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class XHController : BaseApiController
    {
        [HttpPost]
        public async Task<GetVipSalesTotalBonusResponse> GetVipSalesTotalBonus(GetVipSalesTotalBonusRequest request)
        {
            return await XHService.GetVipSalesTotalBonus(request);
        }

        [HttpPost]
        public async Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request)
        {
            return await XHService.GetUserInfo(request);
        }
    }
}
