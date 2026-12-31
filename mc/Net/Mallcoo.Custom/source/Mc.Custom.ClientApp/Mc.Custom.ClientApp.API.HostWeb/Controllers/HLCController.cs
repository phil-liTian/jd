using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 合乐城
    /// </summary>
    public class HLCController : BaseApiController
    {
        private HLCService hlcService => new HLCService();

        [HttpPost]
        [CheckUserToken]
        public async Task<HLCResponse> UpdateMember(HLCUpdateMemberRequest request)
        {
            request.UID = UID;
            return await hlcService.UpdateMember(request);
        }
    }
}
