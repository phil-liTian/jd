using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MallConfigController : BaseApiController
    {
        private readonly MallConfigService mcService;

        public MallConfigController(MallConfigService mcService)
        {
            this.mcService = mcService;
        }

        [HttpPost]
        public Task<GetMallConfigResponse> GetByMallID(GetMallConfigRequest request)
        {
            return mcService.GetByMallID(request);
        }
    }
}
