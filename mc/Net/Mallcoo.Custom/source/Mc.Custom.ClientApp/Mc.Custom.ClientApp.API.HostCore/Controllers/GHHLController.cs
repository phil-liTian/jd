using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.GHHL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class GHHLController : BaseApiController
    {
        [HttpPost]
        public async Task<MemberTypeUpCreateResponse> CreateMemberTypeUp(MemberTypeUpCreateRequest request)
        {
            var result = await GHHLService.CreateMemberTypeUp(request);
            if (result)
            {
                return new MemberTypeUpCreateResponse() { Code = 1 };
            }
            return new MemberTypeUpCreateResponse() { Code = 0 };
        }
        [HttpPost]
        public async Task<MemberTypeUpResponse> GetMemberTypeUp(MemberTypeUpRequest request)
        {
            return await GHHLService.GetMemberTypeUpAsync(request);
        }
        [HttpPost]
        public async Task<bool> ApprovedMemberTypeUp(MemberTypeUpApprovedRequest request)
        {
            return await GHHLService.ApprovedMemberTypeUp(request);
        }
        [HttpPost]
        public async Task<MemberTypeUpListResponse> GetMemberTypeUpList(MemberTypeUpListRequest request)
        {
            return await GHHLService.GetMemberTypeUpListAsync(request);
        }
    }
}
