using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CMBC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CMBCController : BaseApiController
    {
        [HttpPost]
        public async Task<CMBCSignSuccessResponse> SignRewardBonus(CMBCSignSuccessRequest request)
        {
            return await CMBCService.SignRewardBonus(request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<int>> CheckSign(CMBCSignRequest request)
        {
            request.UID = UID;
            return await CMBCService.CheckSign(request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<CMBCSignResponse> GetSignData(CMBCSignRequest request)
        {
            request.UID = UID;
            return await CMBCService.GetSignData(request);
        }
    }
}
