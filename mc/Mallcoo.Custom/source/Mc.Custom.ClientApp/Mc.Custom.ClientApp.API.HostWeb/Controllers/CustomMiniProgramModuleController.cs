using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CustomMiniProgramModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class CustomMiniProgramModuleController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel<object>> GetModule(CustomMiniProgramModuleRequest request)
        {
            return await CustomMiniProgramModuleService<object>.GetAsync(request);
        }

    }
}