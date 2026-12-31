using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.ChangShaIFS;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class ChangShaIFSController : BaseController<ChangShaIFSService>
    {

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<ChangShaIFSResponse>> GetConfig(ChangShaIFSRequest request)
        {
            return await GetResult(baseBusiness.GetConfig, request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<ChangShaIFSConigCardLevel>>> GetConfigCardLevel(ChangShaIFSRequest request)
        {
            return await GetResult(baseBusiness.GetConfigCardLevel, request);
        }
    }
}
