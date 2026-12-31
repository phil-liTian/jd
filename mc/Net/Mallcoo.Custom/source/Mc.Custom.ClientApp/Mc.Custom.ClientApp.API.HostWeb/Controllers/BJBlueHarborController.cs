using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BeiJingBlueHarbor;
using Mc.Custom.ClientApp.Service.BeiJingBlueHarbor;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{

    public class BJBlueHarborController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel<string>> GetTradeIdByQrCodeUrl(GetTradeIDRequest request)
        {
            return await GetResult(BJBlueHarborService.getTradeIdByQrCodeUrl, request);
        }
    }
}