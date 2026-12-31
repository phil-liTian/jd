using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MemberPlusController : BaseApiController
    {
        //MemberPlusService memberPlusService = new MemberPlusService();

        [HttpPost]
        public async Task<MemberPlusChangeStatusResponse> MemberPlusChangeStatus(MemberPlusChangeStatusRequest request)
        {
            return await MemberPlusService.MemberPlusChangeStatus(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberPlusInfoResponse> GetMemberPlusInfo(GetMemberPlusInfoRequest request)
        {
            request.UID = UID;
            return await MemberPlusService.GetMemberPlusInfo(request);
        }
    }
}
