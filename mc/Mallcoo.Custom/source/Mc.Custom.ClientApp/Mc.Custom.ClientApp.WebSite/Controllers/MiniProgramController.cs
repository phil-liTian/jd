using Mc.Custom.ClientApp.Service.ContractModel.MiniProgram;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class MiniProgramController : Controller
    {
        // GET: MiniProgram
        public async Task<ActionResult> OpenUserMallCard(MiniProgramOpenUserMallCardRequest request)
        {
            var result = await Custom.Client.APIClient.GetInstance.MiniProgramOpenUserMallCard(request);
            return Json(result);
        }
    }
}