using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ParkMall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class ParkMallController : BaseController<ParkMallBusiness>
    {
        [HttpPost]
        public async Task<ResponseModel<ShareItConfigResponse>> GetShareItConfig(BaseMallIdRequest request)
        {
           return await GetResult2(baseBusiness.GetShareItConfig, request);
        }
    }
}
