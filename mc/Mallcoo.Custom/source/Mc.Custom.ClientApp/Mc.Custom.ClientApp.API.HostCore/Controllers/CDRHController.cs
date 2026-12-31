using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CDRH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CDRHController : BaseApiController
    {
        [HttpPost]
        [CheckUserToken]
        public async Task<QueryVoucherInfoResponse> QueryVoucherInfo(QueryVoucherInfoRequest request)
        {
            request.UID = UID;
            return await CDRHService.QueryVoucherInfo(request);
        }
    }
}
